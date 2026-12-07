namespace SimpleBalanceView.Models;

public sealed class AppConfig
{
    public int Version { get; set; } = 1;

    public bool AutoUpdateEnabled { get; set; } = true;

    public int UpdateIntervalMinutes { get; set; } = 5;

    public List<ProviderConfig> Providers { get; set; } = new();

    public AppConfig Normalized()
    {
        var providers = (Providers ?? new List<ProviderConfig>())
            .Where(p => p is not null)
            .Select(p => string.IsNullOrWhiteSpace(p.Id)
                ? p with { Id = Guid.NewGuid().ToString("N") }
                : p)
            .Select(p => p.Trimmed())
            .ToList();

        return new AppConfig
        {
            Version = 1,
            AutoUpdateEnabled = AutoUpdateEnabled,
            UpdateIntervalMinutes = Math.Clamp(UpdateIntervalMinutes, 1, 60),
            Providers = providers,
        };
    }
}
