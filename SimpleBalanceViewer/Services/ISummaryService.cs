namespace SimpleBalanceView.Services;

public sealed record BalanceLine(
    string ProviderId,
    string ProviderName,
    string Currency,
    decimal Amount,
    decimal? Delta,
    bool IsFailed);

public sealed record UsagePoint(DateTimeOffset Timestamp, decimal Amount);

public sealed record BalanceSnapshot(DateTimeOffset Timestamp, decimal Amount);

public interface ISummaryService
{
    event EventHandler? Updated;

    DateTimeOffset? LastUpdatedAt { get; }

    Task PollNowAsync(CancellationToken ct = default);

    IReadOnlyList<BalanceLine> GetLatestBalances();

    IReadOnlyList<UsagePoint> GetUsageSeries(string? providerId, DateTimeOffset from, DateTimeOffset to);

    IReadOnlyList<BalanceSnapshot> GetBalanceSnapshots(string providerId, DateTimeOffset from, DateTimeOffset to);
}
