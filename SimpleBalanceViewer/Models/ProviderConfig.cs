using System.Text.Json.Serialization;

namespace SimpleBalanceView.Models;

public sealed record ProviderConfig
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public string Name { get; init; } = "";
    public ApiType ApiType { get; init; } = ApiType.DeepSeek;
    public string? ApiUrl { get; init; }
    public string? KeyId { get; init; }
    public string? CouponNo { get; init; }
    public string? Currency { get; init; }

    [JsonIgnore]
    public string? ApiKey { get; set; }

    public string? ApiKeyEnc { get; set; }

    [JsonIgnore]
    public string? KeySecret { get; set; }

    public string? KeySecretEnc { get; set; }

    [JsonIgnore]
    public bool NeedsReinput { get; set; }

    public bool IsCompletelyBlank() =>
        string.IsNullOrWhiteSpace(Name)
        && string.IsNullOrWhiteSpace(ApiKey)
        && string.IsNullOrWhiteSpace(ApiKeyEnc)
        && string.IsNullOrWhiteSpace(KeyId)
        && string.IsNullOrWhiteSpace(KeySecret)
        && string.IsNullOrWhiteSpace(KeySecretEnc)
        && string.IsNullOrWhiteSpace(CouponNo)
        && string.IsNullOrWhiteSpace(ApiUrl);

    public IReadOnlyList<string> MissingFields()
    {
        var missing = new List<string>();

        if (string.IsNullOrWhiteSpace(Name))
        {
            missing.Add("名称");
        }

        switch (ApiType)
        {
            case ApiType.DeepSeek:
            case ApiType.Kimi:
                if (string.IsNullOrWhiteSpace(ApiKey)) missing.Add("API 密钥");
                break;

            case ApiType.AliyunBailian:
            case ApiType.AliyunCoupon:
                if (string.IsNullOrWhiteSpace(KeyId)) missing.Add("KEY ID");
                if (string.IsNullOrWhiteSpace(KeySecret)) missing.Add("KEY SECRET");
                break;

            case ApiType.NewApi:
                if (string.IsNullOrWhiteSpace(ApiUrl)) missing.Add("API 地址");
                if (string.IsNullOrWhiteSpace(ApiKey)) missing.Add("API 密钥");
                break;
        }

        return missing;
    }

    public ProviderConfig Trimmed() => this with
    {
        Name = (Name ?? "").Trim(),
        ApiUrl = Normalize(ApiUrl),
        ApiKey = Normalize(ApiKey),
        KeyId = Normalize(KeyId),
        KeySecret = Normalize(KeySecret),
        CouponNo = Normalize(CouponNo),
        Currency = Normalize(Currency),
    };

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
