using Serilog;
using SimpleBalanceView.Config;
using SimpleBalanceView.Data;
using SimpleBalanceView.Models;
using SimpleBalanceView.Services;
using Log = Serilog.Log;

namespace SimpleBalanceView;

public sealed class SummaryService : ISummaryService, IDisposable
{
    private readonly ConfigStore _configStore;
    private readonly SqliteStore _store;

    private readonly SemaphoreSlim _pollLock = new(1, 1);
    private readonly CancellationTokenSource _cts = new();
    private readonly object _latestLock = new();
    private readonly List<BalanceLine> _latest = new();

    private Task? _loopTask;
    private bool _disposed;

    public event EventHandler? Updated;

    public DateTimeOffset? LastUpdatedAt { get; private set; }

    public SummaryService(ConfigStore configStore, SqliteStore store)
    {
        _configStore = configStore ?? throw new ArgumentNullException(nameof(configStore));
        _store = store ?? throw new ArgumentNullException(nameof(store));

        SeedFromStore();
    }

    public void Start()
    {
        if (_loopTask is not null)
        {
            return;
        }

        _loopTask = Task.Run(() => LoopAsync(_cts.Token));
    }

    public async Task PollNowAsync(CancellationToken ct = default)
    {
        await _pollLock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            AppConfig config;
            try
            {
                config = _configStore.Load();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "读取配置失败");
                return;
            }

            if (config.Providers.Count == 0)
            {
                lock (_latestLock)
                {
                    _latest.Clear();
                }
                Updated?.Invoke(this, EventArgs.Empty);
                return;
            }

            var results = await Task.WhenAll(
                config.Providers.Select(p => FetchSafeAsync(p, ct))).ConfigureAwait(false);

            var now = DateTimeOffset.Now;
            var lines = new List<BalanceLine>(results.Length);

            foreach (var result in results)
            {
                var provider = result.Provider;
                var id = provider.Id.ToString();

                if (result.Data is null)
                {
                    Log.Warning("查询 {Name} 余额失败：{Error}", provider.Name, result.Error);
                    lines.Add(new BalanceLine(id, provider.Name, LastKnownCurrency(id), 0m, 0m, true));
                    continue;
                }

                var amount = result.Data.Amount;
                var currency = string.IsNullOrWhiteSpace(provider.Currency)
                    ? result.Data.Currency
                    : provider.Currency!;
                var last = _store.GetLastSnapshot(id);
                var delta = 0m;

                if (last is not null && string.Equals(last.Currency, currency, StringComparison.OrdinalIgnoreCase))
                {
                    delta = amount - last.Amount;

                    if (delta < 0m)
                    {
                        _store.AddUsage(id, -delta, now);
                    }
                }

                _store.AddSnapshot(id, provider.Name, currency, amount, now);
                lines.Add(new BalanceLine(id, provider.Name, currency, amount, delta, false));
            }

            lock (_latestLock)
            {
                _latest.Clear();
                _latest.AddRange(lines);
            }

            LastUpdatedAt = now;
            Updated?.Invoke(this, EventArgs.Empty);
        }
        finally
        {
            _pollLock.Release();
        }
    }

    public IReadOnlyList<BalanceLine> GetLatestBalances()
    {
        lock (_latestLock)
        {
            return _latest.ToList();
        }
    }

    public IReadOnlyList<UsagePoint> GetUsageSeries(string? providerId, DateTimeOffset from, DateTimeOffset to)
    {
        var rows = _store.QueryUsage(providerId, from, to);
        return rows.Select(r => new UsagePoint(r.Timestamp, r.Amount)).ToList();
    }

    public IReadOnlyList<BalanceSnapshot> GetBalanceSnapshots(string providerId, DateTimeOffset from, DateTimeOffset to)
    {
        var rows = _store.QuerySnapshots(providerId, from, to);
        return rows.Select(r => new BalanceSnapshot(r.Timestamp, r.Amount)).ToList();
    }

    private async Task LoopAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            AppConfig config;
            try
            {
                config = _configStore.Load();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "读取配置失败");
                config = new AppConfig();
            }

            if (config.AutoUpdateEnabled && config.Providers.Count > 0)
            {
                try
                {
                    await PollNowAsync(ct).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "轮询出错");
                }
            }

            var minutes = Math.Clamp(config.UpdateIntervalMinutes, 1, 60);
            try
            {
                await Task.Delay(TimeSpan.FromMinutes(minutes), ct).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task<FetchResult> FetchSafeAsync(ProviderConfig provider, CancellationToken ct)
    {
        try
        {
            var balance = provider.ApiType switch
            {
                ApiType.DeepSeek => await DeepSeekBalance
                    .FetchAsync(provider.ApiKey ?? string.Empty, ct).ConfigureAwait(false),

                ApiType.Kimi => await KimiBalance
                    .FetchAsync(provider.ApiKey ?? string.Empty, ct).ConfigureAwait(false),

                ApiType.AliyunBailian => await AliyunBalance
                    .FetchAccountBalanceAsync(provider.KeyId ?? string.Empty, provider.KeySecret ?? string.Empty, ct)
                    .ConfigureAwait(false),

                ApiType.AliyunCoupon => await AliyunBalance
                    .FetchCouponBalanceAsync(provider.KeyId ?? string.Empty, provider.KeySecret ?? string.Empty, provider.CouponNo, ct)
                    .ConfigureAwait(false),

                ApiType.NewApi => await NewApiBalance
                    .FetchAsync(provider.ApiUrl ?? string.Empty, provider.ApiKey ?? string.Empty, ct)
                    .ConfigureAwait(false),

                _ => throw new NotSupportedException($"不支持的 API 类型：{provider.ApiType}"),
            };

            return new FetchResult(provider, balance, null);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            return new FetchResult(provider, null, ex.Message);
        }
    }

    private void SeedFromStore()
    {
        try
        {
            foreach (var row in _store.GetLatestSnapshots())
            {
                _latest.Add(new BalanceLine(row.ProviderId, row.ProviderName, row.Currency, row.Amount, 0m, false));
            }
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "读取历史快照失败");
        }
    }

    private string LastKnownCurrency(string providerId)
    {
        try
        {
            return _store.GetLastSnapshot(providerId)?.Currency ?? "CNY";
        }
        catch (Exception)
        {
            return "CNY";
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;

        try
        {
            _cts.Cancel();
            _loopTask?.Wait(TimeSpan.FromSeconds(3));
        }
        catch (Exception)
        {
        }

        _cts.Dispose();
        _pollLock.Dispose();
    }

    private sealed record FetchResult(ProviderConfig Provider, FetchedBalance? Data, string? Error);
}
