using System.Globalization;
using Microsoft.Data.Sqlite;

namespace SimpleBalanceView.Data;

public sealed record SnapshotRow(string ProviderId, string ProviderName, string Currency, decimal Amount, DateTimeOffset Timestamp);

public sealed record UsageRow(DateTimeOffset Timestamp, decimal Amount);

public sealed class SqliteStore
{
    public string FilePath { get; }

    private readonly string _connectionString;

    public SqliteStore(string? filePath = null)
    {
        FilePath = filePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SimpleBalanceView",
            "balances.db");

        var dir = Path.GetDirectoryName(FilePath);
        if (!string.IsNullOrEmpty(dir))
        {
            Directory.CreateDirectory(dir);
        }

        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = FilePath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Pooling = true,
        }.ToString();

        Initialize();
    }

    private SqliteConnection Open()
    {
        var conn = new SqliteConnection(_connectionString);
        conn.Open();
        using var pragma = conn.CreateCommand();
        pragma.CommandText = "PRAGMA journal_mode=WAL; PRAGMA synchronous=NORMAL; PRAGMA busy_timeout=5000;";
        pragma.ExecuteNonQuery();
        return conn;
    }

    private void Initialize()
    {
        using var conn = Open();

        RetireLegacyTable(conn, "balance_snapshot");
        RetireLegacyTable(conn, "usage_log");

        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS balance_snapshot (
                id            INTEGER PRIMARY KEY AUTOINCREMENT,
                provider_id   TEXT    NOT NULL,
                provider_name TEXT    NOT NULL,
                currency      TEXT    NOT NULL,
                amount        TEXT    NOT NULL,
                ts            INTEGER NOT NULL
            );
            CREATE INDEX IF NOT EXISTS ix_snapshot_provider_ts ON balance_snapshot (provider_id, ts);

            CREATE TABLE IF NOT EXISTS usage_log (
                id          INTEGER PRIMARY KEY AUTOINCREMENT,
                provider_id TEXT    NOT NULL,
                amount      TEXT    NOT NULL,
                ts          INTEGER NOT NULL
            );
            CREATE INDEX IF NOT EXISTS ix_usage_ts ON usage_log (ts);
            CREATE INDEX IF NOT EXISTS ix_usage_provider_ts ON usage_log (provider_id, ts);
            """;
        cmd.ExecuteNonQuery();
    }

    private static void RetireLegacyTable(SqliteConnection conn, string table)
    {
        using var exists = conn.CreateCommand();
        exists.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = $name;";
        exists.Parameters.AddWithValue("$name", table);
        if (Convert.ToInt64(exists.ExecuteScalar() ?? 0L) == 0)
        {
            return;
        }

        using var hasColumn = conn.CreateCommand();
        hasColumn.CommandText = $"SELECT COUNT(*) FROM pragma_table_info('{table}') WHERE name = 'provider_id';";
        if (Convert.ToInt64(hasColumn.ExecuteScalar() ?? 0L) > 0)
        {
            return;
        }

        var legacyName = $"{table}_legacy_{DateTime.Now:yyyyMMddHHmmss}";
        using var rename = conn.CreateCommand();
        rename.CommandText = $"ALTER TABLE {table} RENAME TO {legacyName};";
        rename.ExecuteNonQuery();
    }

    public void AddSnapshot(string providerId, string providerName, string currency, decimal amount, DateTimeOffset timestamp)
    {
        using var conn = Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO balance_snapshot (provider_id, provider_name, currency, amount, ts)
            VALUES ($pid, $name, $currency, $amount, $ts);
            """;
        cmd.Parameters.AddWithValue("$pid", providerId);
        cmd.Parameters.AddWithValue("$name", providerName);
        cmd.Parameters.AddWithValue("$currency", currency);
        cmd.Parameters.AddWithValue("$amount", amount.ToString(CultureInfo.InvariantCulture));
        cmd.Parameters.AddWithValue("$ts", timestamp.ToUnixTimeMilliseconds());
        cmd.ExecuteNonQuery();
    }

    public void AddUsage(string providerId, decimal amount, DateTimeOffset timestamp)
    {
        using var conn = Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO usage_log (provider_id, amount, ts) VALUES ($pid, $amount, $ts);";
        cmd.Parameters.AddWithValue("$pid", providerId);
        cmd.Parameters.AddWithValue("$amount", amount.ToString(CultureInfo.InvariantCulture));
        cmd.Parameters.AddWithValue("$ts", timestamp.ToUnixTimeMilliseconds());
        cmd.ExecuteNonQuery();
    }

    public SnapshotRow? GetLastSnapshot(string providerId)
    {
        using var conn = Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT provider_id, provider_name, currency, amount, ts
            FROM balance_snapshot
            WHERE provider_id = $pid
            ORDER BY ts DESC, id DESC
            LIMIT 1;
            """;
        cmd.Parameters.AddWithValue("$pid", providerId);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? ReadSnapshot(reader) : null;
    }

    public IReadOnlyList<SnapshotRow> GetLatestSnapshots()
    {
        using var conn = Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT provider_id, provider_name, currency, amount, ts
            FROM balance_snapshot
            WHERE id IN (SELECT MAX(id) FROM balance_snapshot GROUP BY provider_id)
            ORDER BY id ASC;
            """;
        using var reader = cmd.ExecuteReader();

        var list = new List<SnapshotRow>();
        while (reader.Read())
        {
            list.Add(ReadSnapshot(reader));
        }
        return list;
    }

    public IReadOnlyList<UsageRow> QueryUsage(string? providerId, DateTimeOffset from, DateTimeOffset to)
    {
        using var conn = Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = providerId is null
            ? "SELECT ts, amount FROM usage_log WHERE ts >= $from AND ts <= $to ORDER BY ts ASC;"
            : "SELECT ts, amount FROM usage_log WHERE provider_id = $pid AND ts >= $from AND ts <= $to ORDER BY ts ASC;";

        if (providerId is not null)
        {
            cmd.Parameters.AddWithValue("$pid", providerId);
        }
        cmd.Parameters.AddWithValue("$from", from.ToUnixTimeMilliseconds());
        cmd.Parameters.AddWithValue("$to", to.ToUnixTimeMilliseconds());

        using var reader = cmd.ExecuteReader();
        var list = new List<UsageRow>();
        while (reader.Read())
        {
            list.Add(new UsageRow(
                DateTimeOffset.FromUnixTimeMilliseconds(reader.GetInt64(0)).ToLocalTime(),
                decimal.Parse(reader.GetString(1), CultureInfo.InvariantCulture)));
        }
        return list;
    }

    private static SnapshotRow ReadSnapshot(SqliteDataReader reader) => new(
        reader.GetString(0),
        reader.GetString(1),
        reader.GetString(2),
        decimal.Parse(reader.GetString(3), CultureInfo.InvariantCulture),
        DateTimeOffset.FromUnixTimeMilliseconds(reader.GetInt64(4)).ToLocalTime());

    public IReadOnlyList<SnapshotRow> QuerySnapshots(string providerId, DateTimeOffset from, DateTimeOffset to)
    {
        using var conn = Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
        SELECT provider_id, provider_name, currency, amount, ts
        FROM balance_snapshot
        WHERE provider_id = $pid AND ts >= $from AND ts <= $to
        ORDER BY ts ASC, id ASC;
        """;
        cmd.Parameters.AddWithValue("$pid", providerId);
        cmd.Parameters.AddWithValue("$from", from.ToUnixTimeMilliseconds());
        cmd.Parameters.AddWithValue("$to", to.ToUnixTimeMilliseconds());

        using var reader = cmd.ExecuteReader();
        var list = new List<SnapshotRow>();
        while (reader.Read())
        {
            list.Add(ReadSnapshot(reader));
        }
        return list;
    }

}
