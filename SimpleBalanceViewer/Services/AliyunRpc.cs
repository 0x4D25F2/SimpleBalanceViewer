using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SimpleBalanceView;

internal static class AliyunRpc
{
    private const string Endpoint = "https://business.aliyuncs.com/";
    private const string ApiVersion = "2017-12-14";

    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(15) };
    public static async Task<JsonElement> CallAsync(
        string keyId,
        string keySecret,
        string action,
        IReadOnlyDictionary<string, string>? extra,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(keyId) || string.IsNullOrWhiteSpace(keySecret))
        {
            throw new InvalidOperationException("未填写 AccessKey ID / SECRET");
        }

        var parameters = new SortedDictionary<string, string>(StringComparer.Ordinal)
        {
            ["Action"] = action,
            ["Format"] = "JSON",
            ["Version"] = ApiVersion,
            ["AccessKeyId"] = keyId.Trim(),
            ["SignatureMethod"] = "HMAC-SHA1",
            ["SignatureVersion"] = "1.0",
            ["SignatureNonce"] = Guid.NewGuid().ToString("N"),
            ["Timestamp"] = DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture),
        };

        if (extra is not null)
        {
            foreach (var pair in extra)
            {
                parameters[pair.Key] = pair.Value;
            }
        }

        var canonicalQuery = string.Join("&", parameters.Select(
            p => $"{PercentEncode(p.Key)}={PercentEncode(p.Value)}"));

        var stringToSign = $"GET&{PercentEncode("/")}&{PercentEncode(canonicalQuery)}";
        var signature = Sign(keySecret.Trim(), stringToSign);

        var url = $"{Endpoint}?{canonicalQuery}&Signature={PercentEncode(signature)}";

        using var response = await Http.GetAsync(url, ct).ConfigureAwait(false);
        var body = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);

        JsonElement root;
        try
        {
            using var doc = JsonDocument.Parse(body);
            root = doc.RootElement.Clone();
        }
        catch (JsonException)
        {
            throw new InvalidOperationException($"阿里云返回非 JSON（HTTP {(int)response.StatusCode}）：{Shorten(body)}");
        }

        if (root.TryGetProperty("Success", out var success) && success.ValueKind == JsonValueKind.False)
        {
            throw new InvalidOperationException($"阿里云返回失败：{ReadString(root, "Code")} {ReadString(root, "Message")}");
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                $"阿里云返回 HTTP {(int)response.StatusCode}：{ReadString(root, "Code")} {ReadString(root, "Message")}");
        }

        return root;
    }

    private static string Sign(string keySecret, string stringToSign)
    {
        using var hmac = new HMACSHA1(Encoding.UTF8.GetBytes(keySecret + "&"));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(stringToSign));
        return Convert.ToBase64String(hash);
    }

    private static string PercentEncode(string value) =>
        Uri.EscapeDataString(value)
            .Replace("+", "%20", StringComparison.Ordinal)
            .Replace("*", "%2A", StringComparison.Ordinal)
            .Replace("%7E", "~", StringComparison.Ordinal);

    public static string? ReadString(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    public static decimal? ReadDecimal(JsonElement element, string name)
    {
        if (!element.TryGetProperty(name, out var value))
        {
            return null;
        }

        return value.ValueKind switch
        {
            JsonValueKind.Number when value.TryGetDecimal(out var d) => d,
            JsonValueKind.String when decimal.TryParse(value.GetString(), NumberStyles.Number,
                CultureInfo.InvariantCulture, out var d) => d,
            _ => null,
        };
    }

    private static string Shorten(string text) => text.Length <= 200 ? text : text[..200];
}
