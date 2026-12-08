using SimpleBalanceView.Config;
using SimpleBalanceView.Models;
using SimpleBalanceView.Services;

using Log = Serilog.Log;

namespace SimpleBalanceView;

public partial class MainForm : Form
{
    private static readonly TimeSpan EstimateMaxGap = TimeSpan.FromHours(24);
    private static readonly TimeSpan HistoryLookback = TimeSpan.FromDays(365);

    private readonly ConfigStore _configStore;
    private readonly ISummaryService _summary;

    private ScottPlot.WinForms.FormsPlot? _plot;
    private NotifyIcon? _trayIcon;
    private ContextMenuStrip? _trayMenu;
    private SettingForm? _settingForm;
    private Label? _hoverLabel;

    private Icon? _appIcon;

    private IReadOnlyList<UsageBucket>? _lastBuckets;
    private string _lastBucketFormat = "MM-dd";
    private TimeSpan _lastBucketSize = TimeSpan.FromHours(1);
    private int _hoverIndex = -1;

    private readonly System.Windows.Forms.Timer _agoTimer = new() { Interval = 10_000 };

    private bool _isRefreshing;
    private bool _exitRequested;
    private bool _trayTipShown;
    private bool _syncingPickers;
    private bool _launchedAtStartup;

    private DateTimeOffset? _lastSuccessAt;

    public MainForm(ConfigStore configStore, ISummaryService summary)
    {
        _configStore = configStore ?? throw new ArgumentNullException(nameof(configStore));
        _summary = summary ?? throw new ArgumentNullException(nameof(summary));

        _launchedAtStartup = Environment.GetCommandLineArgs()
            .Skip(1)
            .Any(a => string.Equals(a, "--startup", StringComparison.OrdinalIgnoreCase));

        InitializeComponent();

        if (_launchedAtStartup)
        {
            WindowState = FormWindowState.Minimized;
            ShowInTaskbar = false;
        }

        _summary.Updated += OnSummaryUpdated;
        FormClosing += MainForm_FormClosing;
        FormClosed += MainForm_FormClosed;
    }

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        BindEvents();

        _appIcon = LoadAppIcon();
        if (_appIcon is not null)
        {
            Icon = _appIcon;
        }

        InitializeTray();

        _plot = new ScottPlot.WinForms.FormsPlot { Dock = DockStyle.Fill };
        UsagePlotPanel.Controls.Add(_plot);
        _plot.Plot.Font.Set("Microsoft YaHei");
        _plot.UserInputProcessor.IsEnabled = false;

        InitializeHoverLabel();

        _agoTimer.Tick += (_, _) => UpdateLastUpdate();
        _agoTimer.Start();

        if (TimeRangeComboBox.SelectedIndex < 0)
        {
            TimeRangeComboBox.SelectedIndex = 0;
        }
        OnRangeChanged();

        ReloadProviderChoices();
        RefreshAll();
        await PollAndRefreshAsync(_launchedAtStartup);
    }

    private void BindEvents()
    {
        SettingButton.Click += SettingButton_Click;

        TotalUsageRadioButton.CheckedChanged += UsageScope_CheckedChanged;
        ProviderUsageRadioButton.CheckedChanged += UsageScope_CheckedChanged;
        ProviderUsageComboBox.SelectedIndexChanged += (_, _) => UpdateUsageChart();
        TimeRangeComboBox.SelectedIndexChanged += (_, _) => OnRangeChanged();
        TimeFromDateTimePicker.ValueChanged += TimeFromDateTimePicker_ValueChanged;
        TimeToDateTimePicker.ValueChanged += TimeToDateTimePicker_ValueChanged;
    }

    private static Icon? LoadAppIcon()
    {
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "app.ico");
            if (File.Exists(path))
            {
                return new Icon(path);
            }
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "读取 app.ico 失败");
        }

        try
        {
            return Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "从 exe 提取图标失败");
        }

        return null;
    }

    private void InitializeTray()
    {
        if (_trayIcon is not null)
        {
            return;
        }

        _trayMenu = new ContextMenuStrip();
        _trayMenu.Items.Add("打开主界面", null, (_, _) => RestoreFromTray());
        _trayMenu.Items.Add("设置", null, (_, _) => OpenSettingForm());
        _trayMenu.Items.Add(new ToolStripSeparator());
        _trayMenu.Items.Add("退出", null, (_, _) => ExitApplication());

        _trayIcon = new NotifyIcon
        {
            Icon = _appIcon ?? SystemIcons.Application,
            Text = "Simple Balance Viewer",
            Visible = true,
            ContextMenuStrip = _trayMenu,
        };

        _trayIcon.DoubleClick += (_, _) => RestoreFromTray();
    }

    private void InitializeHoverLabel()
    {
        if (_plot is null)
        {
            return;
        }

        _hoverLabel = new Label
        {
            AutoSize = true,
            Visible = false,
            BackColor = Color.FromArgb(255, 252, 225),
            ForeColor = Color.Black,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Microsoft YaHei", 9F),
            Padding = new Padding(6, 3, 6, 3),
        };

        _plot.Controls.Add(_hoverLabel);
        AttachHoverEvents(_plot);
        _hoverLabel.BringToFront();
    }

    private void AttachHoverEvents(Control control)
    {
        control.MouseMove += Plot_MouseMove;
        control.MouseLeave += Plot_MouseLeave;

        foreach (Control child in control.Controls)
        {
            AttachHoverEvents(child);
        }
    }

    private void Plot_MouseMove(object? sender, MouseEventArgs e)
    {
        if (_plot is null || _hoverLabel is null)
        {
            return;
        }

        var point = _plot.PointToClient(Control.MousePosition);

        if (_hoverLabel.Visible && _hoverLabel.Bounds.Contains(point))
        {
            return;
        }

        var buckets = _lastBuckets;
        if (buckets is null || buckets.Count == 0)
        {
            HideHover();
            return;
        }

        if (point.X < 0 || point.Y < 0
            || point.X >= _plot.ClientSize.Width || point.Y >= _plot.ClientSize.Height)
        {
            HideHover();
            return;
        }

        var coords = _plot.Plot.GetCoordinates(new ScottPlot.Pixel(point.X, point.Y));
        var index = (int)Math.Round(coords.X, MidpointRounding.AwayFromZero);

        if (index < 0 || index >= buckets.Count || Math.Abs(coords.X - index) > 0.5)
        {
            HideHover();
            return;
        }

        if (index != _hoverIndex || !_hoverLabel.Visible)
        {
            _hoverLabel.Text = BuildHoverText(buckets[index]);
            _hoverIndex = index;
        }

        var x = point.X + 16;
        var y = point.Y + 16;

        if (x + _hoverLabel.Width > _plot.ClientSize.Width - 2)
        {
            x = Math.Max(2, point.X - _hoverLabel.Width - 16);
        }

        if (y + _hoverLabel.Height > _plot.ClientSize.Height - 2)
        {
            y = Math.Max(2, point.Y - _hoverLabel.Height - 16);
        }

        _hoverLabel.Location = new Point(x, y);
        _hoverLabel.Visible = true;
        _hoverLabel.BringToFront();
    }

    private void Plot_MouseLeave(object? sender, EventArgs e)
    {
        if (_plot is null || _hoverLabel is null)
        {
            return;
        }

        var point = _plot.PointToClient(Control.MousePosition);

        if (_hoverLabel.Visible && _hoverLabel.Bounds.Contains(point))
        {
            return;
        }

        if (point.X < 0 || point.Y < 0
            || point.X >= _plot.ClientSize.Width || point.Y >= _plot.ClientSize.Height)
        {
            HideHover();
            return;
        }

        Plot_MouseMove(sender, new MouseEventArgs(MouseButtons.None, 0, point.X, point.Y, 0));
    }

    private string BuildHoverText(UsageBucket bucket)
    {
        var end = bucket.Start.Add(_lastBucketSize);
        var amount = bucket.IsEstimated
            ? $"~{bucket.Amount:0.00} CNY"
            : $"{bucket.Amount:0.00} CNY";

        if (_lastBucketSize >= TimeSpan.FromDays(1))
        {
            return $"{bucket.Start.ToString(_lastBucketFormat)}   {amount}";
        }

        var range = bucket.Start.Date == end.Date
            ? $"{bucket.Start:MM-dd HH:mm} – {end:HH:mm}"
            : $"{bucket.Start:MM-dd HH:mm} – {end:MM-dd HH:mm}";

        return $"{range}   {amount}";
    }

    private void HideHover()
    {
        _hoverIndex = -1;

        if (_hoverLabel is not null)
        {
            _hoverLabel.Visible = false;
        }
    }

    private void HideToTray()
    {
        Hide();
        ShowInTaskbar = false;

        if (!_trayTipShown && _trayIcon is not null)
        {
            _trayTipShown = true;
            _trayIcon.ShowBalloonTip(2000, "Simple Balance Viewer",
                "程序已最小化到托盘，双击图标可重新打开。", ToolTipIcon.Info);
        }
    }

    private void RestoreFromTray()
    {
        if (IsDisposed)
        {
            return;
        }

        ShowInTaskbar = true;
        Show();

        if (WindowState == FormWindowState.Minimized)
        {
            WindowState = FormWindowState.Normal;
        }

        Activate();
        BringToFront();
        RefreshAll();
    }

    private void ExitApplication()
    {
        _exitRequested = true;

        if (_settingForm is not null && !_settingForm.IsDisposed)
        {
            _settingForm.Close();
        }

        Close();
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_exitRequested
            || e.CloseReason is CloseReason.WindowsShutDown or CloseReason.TaskManagerClosing)
        {
            return;
        }

        e.Cancel = true;
        HideToTray();
    }

    private void MainForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        _summary.Updated -= OnSummaryUpdated;

        _agoTimer.Stop();
        _agoTimer.Dispose();

        if (_settingForm is not null && !_settingForm.IsDisposed)
        {
            _settingForm.Close();
        }
        _settingForm = null;

        if (_trayIcon is not null)
        {
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
            _trayIcon = null;
        }

        _trayMenu?.Dispose();
        _trayMenu = null;

        _hoverLabel?.Dispose();
        _hoverLabel = null;
    }

    private async void RefreshButton_Click(object? sender, EventArgs e)
    {
        await PollAndRefreshAsync();
    }

    private void SettingButton_Click(object? sender, EventArgs e)
    {
        OpenSettingForm();
    }

    private void OpenSettingForm()
    {
        if (_settingForm is not null && !_settingForm.IsDisposed)
        {
            if (_settingForm.WindowState == FormWindowState.Minimized)
            {
                _settingForm.WindowState = FormWindowState.Normal;
            }

            _settingForm.Activate();
            _settingForm.BringToFront();
            return;
        }

        var form = new SettingForm(_configStore);
        if (Icon is not null)
        {
            form.Icon = Icon;
        }

        form.FormClosed += (_, _) =>
        {
            if (ReferenceEquals(_settingForm, form))
            {
                _settingForm = null;
            }

            if (IsDisposed || _exitRequested)
            {
                return;
            }

            ReloadProviderChoices();
            RefreshAll();
        };

        _settingForm = form;
        form.Show();
    }

    private void UsageScope_CheckedChanged(object? sender, EventArgs e)
    {
        ProviderUsageComboBox.Enabled = ProviderUsageRadioButton.Checked;
        UpdateUsageChart();
    }

    private void OnRangeChanged()
    {
        var isCustom = TimeRangeComboBox.SelectedIndex == 6;
        TimeFromDateTimePicker.Enabled = isCustom;
        TimeToDateTimePicker.Enabled = isCustom;
        UpdateUsageChart();
    }

    private void TimeFromDateTimePicker_ValueChanged(object? sender, EventArgs e)
    {
        if (_syncingPickers)
        {
            return;
        }

        if (TimeFromDateTimePicker.Value.Date > TimeToDateTimePicker.Value.Date)
        {
            _syncingPickers = true;
            try
            {
                TimeToDateTimePicker.Value = TimeFromDateTimePicker.Value;
            }
            finally
            {
                _syncingPickers = false;
            }
        }

        UpdateUsageChart();
    }

    private void TimeToDateTimePicker_ValueChanged(object? sender, EventArgs e)
    {
        if (_syncingPickers)
        {
            return;
        }

        if (TimeToDateTimePicker.Value.Date < TimeFromDateTimePicker.Value.Date)
        {
            _syncingPickers = true;
            try
            {
                TimeFromDateTimePicker.Value = TimeToDateTimePicker.Value;
            }
            finally
            {
                _syncingPickers = false;
            }
        }

        UpdateUsageChart();
    }

    private void OnSummaryUpdated(object? sender, EventArgs e)
    {
        if (IsDisposed)
        {
            return;
        }

        if (InvokeRequired)
        {
            BeginInvoke(new Action(RefreshAll));
            return;
        }

        RefreshAll();
    }

    private async Task PollAndRefreshAsync(bool silent = false)
    {
        if (_isRefreshing)
        {
            return;
        }

        _isRefreshing = true;
        RefreshButton.Enabled = false;
        LastUpdateTimeLabel.Text = "更新中……";

        try
        {
            await _summary.PollNowAsync();
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "刷新失败");

            if (!silent)
            {
                MessageBox.Show($"刷新失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        finally
        {
            _isRefreshing = false;
            RefreshButton.Enabled = true;
        }

        RefreshAll();
    }

    private void RefreshAll()
    {
        if (IsDisposed)
        {
            return;
        }

        if (_summary.GetLatestBalances().Any(l => !l.IsFailed))
        {
            _lastSuccessAt = _summary.LastUpdatedAt;
        }

        UpdateBalanceList();
        UpdateUsageLabels();
        UpdateUsageChart();
        UpdateLastUpdate();
    }

    private void ReloadProviderChoices()
    {
        var config = _configStore.Load();

        ProviderUsageComboBox.DisplayMember = nameof(ProviderConfig.Name);
        ProviderUsageComboBox.Items.Clear();
        foreach (var provider in config.Providers)
        {
            ProviderUsageComboBox.Items.Add(provider);
        }

        if (ProviderUsageComboBox.Items.Count > 0)
        {
            ProviderUsageComboBox.SelectedIndex = 0;
        }

        ProviderUsageComboBox.Enabled = ProviderUsageRadioButton.Checked;
    }

    private void UpdateBalanceList()
    {
        var config = _configStore.Load();
        var lines = _summary.GetLatestBalances().ToDictionary(l => l.ProviderId);

        var now = DateTimeOffset.Now;
        var todayStart = new DateTimeOffset(now.Date, now.Offset);
        var historyFrom = now.Subtract(HistoryLookback);

        BalanceListBox.BeginUpdate();
        try
        {
            BalanceListBox.Items.Clear();
            foreach (var provider in config.Providers)
            {
                var name = string.IsNullOrWhiteSpace(provider.Name) ? "(未命名)" : provider.Name;

                if (!lines.TryGetValue(provider.Id, out var line))
                {
                    BalanceListBox.Items.Add($"{name}: -.-- CNY");
                    continue;
                }

                if (line.IsFailed)
                {
                    var lastAmount = LastKnownAmount(line.ProviderId, historyFrom, now);
                    BalanceListBox.Items.Add(FormatLine(line, 0m, lastAmount));
                    continue;
                }

                var todayUsage = SumUsage(line.ProviderId, todayStart, now);
                BalanceListBox.Items.Add(FormatLine(line, todayUsage, null));
            }
        }
        finally
        {
            BalanceListBox.EndUpdate();
        }
    }

    private decimal? LastKnownAmount(string providerId, DateTimeOffset from, DateTimeOffset to)
    {
        try
        {
            var snapshots = _summary.GetBalanceSnapshots(providerId, from, to);
            return snapshots.Count == 0 ? null : snapshots[^1].Amount;
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "读取 {ProviderId} 历史余额失败", providerId);
            return null;
        }
    }

    private decimal SumUsage(string providerId, DateTimeOffset from, DateTimeOffset to)
    {
        try
        {
            return _summary.GetUsageSeries(providerId, from, to).Sum(p => p.Amount);
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "统计 {ProviderId} 的用量失败", providerId);
            return 0m;
        }
    }

    private static string FormatLine(BalanceLine line, decimal todayUsage, decimal? lastAmount)
    {
        var name = string.IsNullOrWhiteSpace(line.ProviderName) ? "(未命名)" : line.ProviderName;

        if (line.IsFailed)
        {
            return lastAmount is null
                ? $"{name}: 获取失败"
                : $"{name}: {lastAmount.Value:0.00} {line.Currency}";
        }

        var text = $"{name}: {line.Amount:0.00} {line.Currency}";

        if (Math.Round(todayUsage, 2) > 0m)
        {
            text += $" (-{todayUsage:0.00} {line.Currency})";
        }

        return text;
    }

    private void UpdateUsageLabels()
    {
        var lines = _summary.GetLatestBalances();

        var total = lines.Where(l => !l.IsFailed
                                     && string.Equals(l.Currency, "CNY", StringComparison.OrdinalIgnoreCase))
                         .Sum(l => l.Amount);
        TotalBalanceLabel.Text = $"总计余额：{total:0.00} CNY";

        var now = DateTimeOffset.Now;
        var todayStart = new DateTimeOffset(now.Date, now.Offset);

        var todayUsage = _summary.GetUsageSeries(null, todayStart, now).Sum(p => p.Amount);
        TodayBalanceUsageLabel.Text = $"今日用量：{todayUsage:0.00} CNY";

        var allUsage = _summary.GetUsageSeries(null, new DateTimeOffset(2000, 1, 1, 0, 0, 0, now.Offset), now)
            .Sum(p => p.Amount);
        TotalBalanceUsageLabel.Text = $"总计用量：{allUsage:0.00} CNY";
    }

    private void UpdateUsageChart()
    {
        if (_plot is null)
        {
            return;
        }

        var plt = _plot.Plot;

        plt.Clear();
        HideHover();

        var (from, to) = ResolveRange();
        var (size, format) = ChooseBucketSize(from, to);
        format = RefineTickFormat(size, format, from, to);

        var buckets = BuildBucketsForChart(GetSelectedProviderId(), from, to, size);

        if (buckets.Count == 0)
        {
            _lastBuckets = null;
            _plot.Refresh();
            return;
        }

        _lastBuckets = buckets;
        _lastBucketSize = size;
        _lastBucketFormat = format;

        var bars = buckets.Select((bucket, index) => new ScottPlot.Bar
        {
            Position = index,
            Value = (double)bucket.Amount,
            ValueBase = 0,
            FillColor = bucket.IsEstimated
                ? ScottPlot.Color.FromHex("#93B7DE")
                : ScottPlot.Color.FromHex("#2F6FBF"),
        }).ToArray();

        plt.Add.Bars(bars);

        plt.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.EmptyTickGenerator();

        var desiredTicks = format.Length > 5 ? 5 : 8;
        var step = Math.Max(1, (int)Math.Ceiling(buckets.Count / (double)desiredTicks));
        var tickPositions = new List<double>();
        var tickLabels = new List<string>();
        for (var i = 0; i < buckets.Count; i += step)
        {
            tickPositions.Add(i);
            tickLabels.Add(buckets[i].Start.ToString(format));
        }
        plt.Axes.Bottom.SetTicks(tickPositions.ToArray(), tickLabels.ToArray());

        var maxAmount = buckets.Max(b => (double)b.Amount);
        var top = maxAmount > 0 ? maxAmount * 1.2 : 1d;

        plt.Axes.SetLimits(-0.5, buckets.Count - 0.5, 0, top);

        _plot.Refresh();
    }

    private List<UsageBucket> BuildBucketsForChart(
        string? selectedProviderId, DateTimeOffset from, DateTimeOffset to, TimeSpan size)
    {
        AppConfig? config = null;
        try
        {
            config = _configStore.Load();
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "读取配置失败");
        }

        if (config is not null && config.EstimateUsageEnabled)
        {
            var providers = selectedProviderId is null
                ? config.Providers.AsEnumerable()
                : config.Providers.Where(p => p.Id == selectedProviderId);

            var fromSnapshot = BuildBucketsFromSnapshot(providers, from, to, size);
            if (fromSnapshot is not null)
            {
                return fromSnapshot;
            }
        }

        var points = _summary.GetUsageSeries(selectedProviderId, from, to);
        return BuildBuckets(points, from, to, size);
    }

    private List<UsageBucket>? BuildBucketsFromSnapshot(
        IEnumerable<ProviderConfig> providers, DateTimeOffset from, DateTimeOffset to, TimeSpan size)
    {
        var start = FloorTo(from.LocalDateTime, size);
        var end = to.LocalDateTime;

        var slots = new List<DateTime>();
        for (var cursor = start; cursor < end && slots.Count < 400; cursor = cursor.Add(size))
        {
            slots.Add(cursor);
        }

        if (slots.Count == 0)
        {
            return null;
        }

        var values = new decimal[slots.Count];
        var estimated = new bool[slots.Count];
        var pairs = 0;

        var queryFrom = from.Subtract(EstimateMaxGap);

        foreach (var provider in providers)
        {
            IReadOnlyList<BalanceSnapshot> snapshots;
            try
            {
                snapshots = _summary.GetBalanceSnapshots(provider.Id, queryFrom, to);
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "读取 {ProviderId} 余额快照失败", provider.Id);
                continue;
            }

            if (snapshots.Count < 2)
            {
                continue;
            }

            pairs += AccumulateSnapshotPairs(snapshots, values, estimated, start, size, slots.Count);
        }

        if (pairs == 0)
        {
            return null;
        }

        var result = new List<UsageBucket>(slots.Count);
        for (var i = 0; i < slots.Count; i++)
        {
            result.Add(new UsageBucket(slots[i], values[i], estimated[i]));
        }

        return result;
    }

    private static int AccumulateSnapshotPairs(
        IReadOnlyList<BalanceSnapshot> snapshots,
        decimal[] values, bool[] estimated,
        DateTime start, TimeSpan size, int count)
    {
        var counted = 0;

        for (var i = 0; i < snapshots.Count - 1; i++)
        {
            var first = snapshots[i];
            var second = snapshots[i + 1];

            var gap = second.Timestamp - first.Timestamp;
            if (gap <= TimeSpan.Zero)
            {
                continue;
            }

            var spent = first.Amount - second.Amount;
            if (spent <= 0m)
            {
                continue;
            }

            counted++;

            if (gap > EstimateMaxGap)
            {
                var index = BucketIndexOf(second.Timestamp.LocalDateTime, start, size, count);
                if (index >= 0)
                {
                    values[index] += spent;
                    estimated[index] = true;
                }
                continue;
            }

            var a = first.Timestamp.LocalDateTime;
            var b = second.Timestamp.LocalDateTime;
            var gapSeconds = (decimal)gap.TotalSeconds;
            var isEstimate = gap > size;

            for (var k = 0; k < count; k++)
            {
                var bucketStart = start.AddTicks(size.Ticks * k);
                var bucketEnd = bucketStart.Add(size);

                var lo = a > bucketStart ? a : bucketStart;
                var hi = b < bucketEnd ? b : bucketEnd;

                if (hi <= lo)
                {
                    continue;
                }

                values[k] += spent * (decimal)(hi - lo).TotalSeconds / gapSeconds;

                if (isEstimate)
                {
                    estimated[k] = true;
                }
            }
        }

        return counted;
    }

    private static int BucketIndexOf(DateTime time, DateTime start, TimeSpan size, int count)
    {
        var index = (int)((time - start).Ticks / size.Ticks);

        return index >= 0 && index < count ? index : -1;
    }

    private static (TimeSpan Size, string Format) ChooseBucketSize(DateTimeOffset from, DateTimeOffset to)
    {
        var span = to - from;

        if (span.TotalDays <= 3)
        {
            return (TimeSpan.FromHours(1), "HH:mm");
        }

        if (span.TotalDays <= 62)
        {
            return (TimeSpan.FromDays(1), "MM-dd");
        }

        return (TimeSpan.FromDays(1), "yyyy-MM-dd");
    }

    private static string RefineTickFormat(TimeSpan size, string format, DateTimeOffset from, DateTimeOffset to)
    {
        if (size >= TimeSpan.FromDays(1))
        {
            return format;
        }

        var lastDate = to.AddTicks(-1).LocalDateTime.Date;
        return from.LocalDateTime.Date == lastDate ? format : "MM-dd HH:mm";
    }

    private static List<UsageBucket> BuildBuckets(
        IReadOnlyList<UsagePoint> points, DateTimeOffset from, DateTimeOffset to, TimeSpan size)
    {
        var result = new List<UsageBucket>();

        var start = FloorTo(from.LocalDateTime, size);
        var end = to.LocalDateTime;

        if (start >= end)
        {
            return result;
        }

        var ordered = points.OrderBy(p => p.Timestamp).ToList();
        var index = 0;

        for (var cursor = start; cursor < end && result.Count < 400; cursor = cursor.Add(size))
        {
            var bucketEnd = cursor.Add(size);
            var sum = 0m;

            while (index < ordered.Count && ordered[index].Timestamp.LocalDateTime < bucketEnd)
            {
                var time = ordered[index].Timestamp.LocalDateTime;
                if (time >= cursor)
                {
                    sum += ordered[index].Amount;
                }
                index++;
            }

            result.Add(new UsageBucket(cursor, sum));
        }

        return result;
    }

    private static DateTime FloorTo(DateTime time, TimeSpan size)
    {
        if (size >= TimeSpan.FromDays(1))
        {
            return time.Date;
        }

        var ticks = time.Ticks - (time.Ticks % size.Ticks);
        return new DateTime(ticks, time.Kind);
    }

    private void UpdateLastUpdate()
    {
        if (_isRefreshing)
        {
            LastUpdateTimeLabel.Text = "更新中……";
            return;
        }

        var last = _lastSuccessAt ?? _summary.LastUpdatedAt;
        if (last is null)
        {
            LastUpdateTimeLabel.Text = "上一次更新：尚未更新";
            return;
        }

        var local = last.Value.ToLocalTime();
        LastUpdateTimeLabel.Text = $"上一次更新：{local:yyyy-MM-dd HH:mm:ss}（{DescribeAgo(DateTimeOffset.Now - local)}）";
    }

    private static string DescribeAgo(TimeSpan span)
    {
        if (span < TimeSpan.Zero)
        {
            span = TimeSpan.Zero;
        }

        if (span.TotalSeconds < 60)
        {
            return "刚刚";
        }

        if (span.TotalMinutes < 60)
        {
            return $"{(int)span.TotalMinutes}分钟前";
        }

        if (span.TotalHours < 24)
        {
            return $"{(int)span.TotalHours}小时前";
        }

        if (span.TotalDays < 7)
        {
            return $"{(int)span.TotalDays}天前";
        }

        return "很久以前";
    }

    private string? GetSelectedProviderId()
    {
        if (!ProviderUsageRadioButton.Checked)
        {
            return null;
        }

        return ProviderUsageComboBox.SelectedItem is ProviderConfig provider ? provider.Id : null;
    }

    private (DateTimeOffset From, DateTimeOffset To) ResolveRange()
    {
        var now = DateTimeOffset.Now;
        var offset = now.Offset;
        var today = now.Date;
        var firstOfMonth = new DateTime(today.Year, today.Month, 1);

        switch (TimeRangeComboBox.SelectedIndex)
        {
            case 0:
                return (new DateTimeOffset(today, offset), new DateTimeOffset(today.AddDays(1), offset));
            case 1:
                return (new DateTimeOffset(today.AddDays(-1), offset), new DateTimeOffset(today, offset));
            case 2:
                return (new DateTimeOffset(today.AddDays(-6), offset), now);
            case 3:
                return (new DateTimeOffset(today.AddDays(-29), offset), now);
            case 4:
                return (new DateTimeOffset(firstOfMonth, offset), now);
            case 5:
                return (new DateTimeOffset(firstOfMonth.AddMonths(-1), offset),
                        new DateTimeOffset(firstOfMonth, offset));
            default:
                {
                    var fromDay = TimeFromDateTimePicker.Value.Date;
                    var toDay = TimeToDateTimePicker.Value.Date;

                    if (toDay < fromDay)
                    {
                        toDay = fromDay;
                    }

                    return (new DateTimeOffset(fromDay, offset),
                            new DateTimeOffset(toDay.AddDays(1), offset));
                }
        }
    }

    private sealed record UsageBucket(DateTime Start, decimal Amount, bool IsEstimated = false);
}
