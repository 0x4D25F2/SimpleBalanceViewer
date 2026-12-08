using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;

namespace SimpleBalanceView;

public sealed record FetchedBalance(decimal Amount, string Currency);

internal static class DeepSeekBalance
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(15) };

    public static async Task<FetchedBalance> FetchAsync(string apiKey, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException("未填写 API 密钥");
        }

        using var request = new HttpRequestMessage(HttpMethod.Get, "https://api.deepseek.com/user/balance");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey.Trim());
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        using var response = await Http.SendAsync(request, ct).ConfigureAwait(false);
        var body = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"DeepSeek 返回 HTTP {(int)response.StatusCode}：{Shorten(body)}");
        }

        using var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;

        if (!root.TryGetProperty("balance_infos", out var infos) || infos.ValueKind != JsonValueKind.Array
            || infos.GetArrayLength() == 0)
        {
            throw new InvalidOperationException("DeepSeek 未返回 balance_infos");
        }

        var picked = infos[0];
        foreach (var info in infos.EnumerateArray())
        {
            if (info.TryGetProperty("currency", out var c) && c.GetString() == "CNY")
            {
                picked = info;
                break;
            }
        }

        var currency = picked.TryGetProperty("currency", out var cur) ? cur.GetString() ?? "CNY" : "CNY";
        var total = picked.TryGetProperty("total_balance", out var tb) ? tb.GetString() : null;

        if (!decimal.TryParse(total, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount))
        {
            throw new InvalidOperationException($"DeepSeek 余额无法解析：{total}");
        }

        return new FetchedBalance(amount, currency);
    }

    private static string Shorten(string text) => text.Length <= 200 ? text : text[..200];
}

internal static class KimiBalance
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(15) };

    public static async Task<FetchedBalance> FetchAsync(string apiKey, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException("未填写 API 密钥");
        }

        using var request = new HttpRequestMessage(HttpMethod.Get, "https://api.moonshot.cn/v1/users/me/balance");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey.Trim());
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        using var response = await Http.SendAsync(request, ct).ConfigureAwait(false);
        var body = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"Kimi 返回 HTTP {(int)response.StatusCode}：{Shorten(body)}");
        }

        using var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;

        if (!root.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Object)
        {
            throw new InvalidOperationException($"Kimi 未返回 data：{Shorten(body)}");
        }

        var amount = ReadAmount(data, "available_balance")
                     ?? ReadAmount(data, "cash_balance")
                     ?? throw new InvalidOperationException($"Kimi 未返回可用余额：{Shorten(body)}");

        return new FetchedBalance(amount, "CNY");
    }

    private static decimal? ReadAmount(JsonElement obj, string property)
    {
        if (!obj.TryGetProperty(property, out var element))
        {
            return null;
        }

        var text = element.ValueKind switch
        {
            JsonValueKind.Number => element.GetRawText(),
            JsonValueKind.String => element.GetString(),
            _ => null,
        };

        return decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var value)
            ? value
            : null;
    }

    private static string Shorten(string text) => text.Length <= 200 ? text : text[..200];
}

internal static class AliyunBalance
{
    public static async Task<FetchedBalance> FetchAccountBalanceAsync(
        string keyId, string keySecret, CancellationToken ct)
    {
        var root = await AliyunRpc.CallAsync(keyId, keySecret, "QueryAccountBalance", null, ct)
            .ConfigureAwait(false);

        if (!root.TryGetProperty("Data", out var data) || data.ValueKind != JsonValueKind.Object)
        {
            throw new InvalidOperationException("阿里云未返回 Data");
        }

        var amount = AliyunRpc.ReadDecimal(data, "AvailableAmount")
                     ?? AliyunRpc.ReadDecimal(data, "AvailableCashAmount")
                     ?? throw new InvalidOperationException("阿里云未返回可用余额");

        return new FetchedBalance(amount, "CNY");
    }

    public static async Task<FetchedBalance> FetchCouponBalanceAsync(
        string keyId, string keySecret, string? couponNo, CancellationToken ct)
    {
        var root = await AliyunRpc.CallAsync(keyId, keySecret, "QueryCashCoupons", null, ct)
            .ConfigureAwait(false);

        if (!root.TryGetProperty("Data", out var data) || data.ValueKind != JsonValueKind.Object
            || !data.TryGetProperty("CashCoupon", out var coupons) || coupons.ValueKind != JsonValueKind.Array)
        {
            return new FetchedBalance(0m, "CNY");
        }

        var wanted = string.IsNullOrWhiteSpace(couponNo) ? null : couponNo.Trim();
        var total = 0m;
        var matched = 0;

        foreach (var coupon in coupons.EnumerateArray())
        {
            if (wanted is not null
                && !string.Equals(AliyunRpc.ReadString(coupon, "CashCouponNo"), wanted, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (!string.Equals(AliyunRpc.ReadString(coupon, "Status"), "Available", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            total += AliyunRpc.ReadDecimal(coupon, "Balance") ?? 0m;
            matched++;
        }

        if (wanted is not null && matched == 0)
        {
            throw new InvalidOperationException($"未找到可用的卡券：{wanted}");
        }

        return new FetchedBalance(total, "CNY");
    }
}

internal static class NewApiBalance
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(15) };

    public static async Task<FetchedBalance> FetchAsync(string apiUrl, string apiKey, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException("未填写 API 密钥");
        }

        var baseUrl = NormalizeBaseUrl(apiUrl);

        var limit = await ReadScalarAsync(
            $"{baseUrl}/v1/dashboard/billing/subscription", apiKey, "soft_limit_usd", ct).ConfigureAwait(false);

        var used = await ReadScalarAsync(
            $"{baseUrl}/v1/dashboard/billing/usage", apiKey, "total_usage", ct).ConfigureAwait(false);

        return new FetchedBalance(limit - used / 100m, "CNY");
    }

    private static string NormalizeBaseUrl(string? apiUrl)
    {
        var trimmed = (apiUrl ?? string.Empty).Trim().TrimEnd('/');

        if (trimmed.Length == 0)
        {
            throw new InvalidOperationException("未填写 API 地址");
        }

        if (trimmed.EndsWith("/v1", StringComparison.OrdinalIgnoreCase))
        {
            trimmed = trimmed[..^3].TrimEnd('/');
        }

        if (!trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            && !trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            trimmed = "https://" + trimmed;
        }

        return trimmed;
    }

    private static async Task<decimal> ReadScalarAsync(
        string url, string apiKey, string property, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey.Trim());
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        using var response = await Http.SendAsync(request, ct).ConfigureAwait(false);
        var body = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"接口返回 HTTP {(int)response.StatusCode}：{Shorten(body)}");
        }

        using var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;

        if (!root.TryGetProperty(property, out var element))
        {
            throw new InvalidOperationException($"未返回 {property}：{Shorten(body)}");
        }

        var text = element.ValueKind switch
        {
            JsonValueKind.Number => element.GetRawText(),
            JsonValueKind.String => element.GetString(),
            _ => null,
        };

        if (!decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var value))
        {
            throw new InvalidOperationException($"{property} 无法解析：{text}");
        }

        return value;
    }

    private static string Shorten(string text) => text.Length <= 200 ? text : text[..200];
}
