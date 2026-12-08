using SimpleBalanceView.Config;
using SimpleBalanceView.Models;
using SimpleBalanceView.Services;

using Log = Serilog.Log;

namespace SimpleBalanceView;

public partial class SettingForm : Form
{
    private static readonly string[] CurrencyChoices = { "跟随接口", "CNY", "USD" };

    private readonly ConfigStore _configStore;
    private readonly List<ProviderConfig> _providers = new();

    private int _currentIndex = -1;
    private bool _suppress;

    public SettingForm(ConfigStore configStore)
    {
        _configStore = configStore ?? throw new ArgumentNullException(nameof(configStore));

        InitializeComponent();
        WireEvents();
        LoadConfig();
    }

    private void WireEvents()
    {
        NewProviderButton.Click += NewProviderButton_Click;
        DeleteButton.Click += DeleteButton_Click;
        MoveUpButton.Click += MoveUpButton_Click;
        MoveDownButton.Click += MoveDownButton_Click;
        ProviderListBox.SelectedIndexChanged += ProviderListBox_SelectedIndexChanged;
        NameTextBox.TextChanged += NameTextBox_TextChanged;
        AutoUpdateDataCheckBox.CheckedChanged += (_, _) => numericUpDown1.Enabled = AutoUpdateDataCheckBox.Checked;
        AutoBootCheckBox.CheckedChanged += AutoBootCheckBox_CheckedChanged;
        Load += (_, _) => SyncAutoBootCheckBox();
    }

    private void BalanceApiTypeComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        UpdateFieldAvailability();
    }

    private void SyncAutoBootCheckBox()
    {
        AutoBootCheckBox.CheckedChanged -= AutoBootCheckBox_CheckedChanged;
        try
        {
            AutoBootCheckBox.Checked = AutoStartManager.IsEnabled();
        }
        finally
        {
            AutoBootCheckBox.CheckedChanged += AutoBootCheckBox_CheckedChanged;
        }
    }

    private void AutoBootCheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        var enable = AutoBootCheckBox.Checked;

        try
        {
            if (enable)
            {
                AutoStartManager.Enable();
            }
            else
            {
                AutoStartManager.Disable();
            }
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "修改开机自启失败");
            MessageBox.Show($"修改开机自启失败：{ex.Message}", "错误",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        SyncAutoBootCheckBox();
    }

    private void LoadConfig()
    {
        var config = _configStore.Load();

        _providers.Clear();
        _providers.AddRange(config.Providers);

        BalanceApiTypeComboBox.Items.Clear();
        foreach (var type in Enum.GetValues<ApiType>())
        {
            BalanceApiTypeComboBox.Items.Add(DisplayName(type));
        }

        CurrencyComboBox.Items.Clear();
        foreach (var choice in CurrencyChoices)
        {
            CurrencyComboBox.Items.Add(choice);
        }

        AutoUpdateDataCheckBox.Checked = config.AutoUpdateEnabled;
        numericUpDown1.Value = Math.Clamp(config.UpdateIntervalMinutes, (int)numericUpDown1.Minimum, (int)numericUpDown1.Maximum);
        numericUpDown1.Enabled = AutoUpdateDataCheckBox.Checked;

        EstimateUsageCheckBox.Checked = config.EstimateUsageEnabled;

        VersionLabel.Text = $"v{GetVersionText()}";

        RefreshList(0);
    }

    private static string DisplayName(ApiType type) => type switch
    {
        ApiType.DeepSeek => "DeepSeek",
        ApiType.Kimi => "Kimi",
        ApiType.AliyunBailian => "阿里云百炼",
        ApiType.AliyunCoupon => "阿里云卡券",
        ApiType.NewApi => "New API",
        _ => type.ToString(),
    };

    private void RefreshList(int selectIndex)
    {
        _suppress = true;
        try
        {
            ProviderListBox.Items.Clear();
            foreach (var provider in _providers)
            {
                ProviderListBox.Items.Add(string.IsNullOrWhiteSpace(provider.Name) ? "(未命名)" : provider.Name);
            }

            if (_providers.Count == 0)
            {
                _currentIndex = -1;
                ClearEditor();
                return;
            }

            var index = Math.Clamp(selectIndex, 0, _providers.Count - 1);
            ProviderListBox.SelectedIndex = index;
            _currentIndex = index;
            FillEditor(_providers[index]);
        }
        finally
        {
            _suppress = false;
        }
    }

    private void ClearEditor()
    {
        NameTextBox.Text = string.Empty;
        BalanceApiTypeComboBox.SelectedIndex = 0;
        ApiUrlTextBox.Text = string.Empty;
        ApiKeyTextBox.Text = string.Empty;
        KeyIdTextBox.Text = string.Empty;
        KeySecretTextBox.Text = string.Empty;
        CouponIdTextBox.Text = string.Empty;
        CurrencyComboBox.SelectedIndex = 0;
        UpdateFieldAvailability();
    }

    private void FillEditor(ProviderConfig provider)
    {
        NameTextBox.Text = provider.Name ?? string.Empty;
        BalanceApiTypeComboBox.SelectedIndex = Math.Max(0, Array.IndexOf(Enum.GetValues<ApiType>(), provider.ApiType));
        ApiUrlTextBox.Text = provider.ApiUrl ?? string.Empty;
        ApiKeyTextBox.Text = provider.ApiKey ?? string.Empty;
        KeyIdTextBox.Text = provider.KeyId ?? string.Empty;
        KeySecretTextBox.Text = provider.KeySecret ?? string.Empty;
        CouponIdTextBox.Text = provider.CouponNo ?? string.Empty;

        CurrencyComboBox.SelectedIndex = provider.Currency switch
        {
            "CNY" => 1,
            "USD" => 2,
            _ => 0,
        };

        ApiKeyTextBox.PlaceholderText = provider.NeedsReinput ? Strings.TODO_COPY_KEY_UNREADABLE : string.Empty;
        KeySecretTextBox.PlaceholderText = provider.NeedsReinput ? Strings.TODO_COPY_KEY_UNREADABLE : string.Empty;

        UpdateFieldAvailability();
    }

    private ProviderConfig ReadEditor(ProviderConfig source)
    {
        var types = Enum.GetValues<ApiType>();
        var index = BalanceApiTypeComboBox.SelectedIndex;
        var apiType = index >= 0 && index < types.Length ? types[index] : source.ApiType;

        return source with
        {
            Name = NameTextBox.Text.Trim(),
            ApiType = apiType,
            ApiUrl = NullIfBlank(ApiUrlTextBox.Text),
            ApiKey = NullIfBlank(ApiKeyTextBox.Text),
            KeyId = NullIfBlank(KeyIdTextBox.Text),
            KeySecret = NullIfBlank(KeySecretTextBox.Text),
            CouponNo = NullIfBlank(CouponIdTextBox.Text),
            Currency = apiType != ApiType.NewApi
                ? null
                : CurrencyComboBox.SelectedIndex switch
                {
                    1 => "CNY",
                    2 => "USD",
                    _ => null,
                },
        };
    }

    private static string? NullIfBlank(string? text) =>
        string.IsNullOrWhiteSpace(text) ? null : text.Trim();

    private ApiType SelectedApiType()
    {
        var types = Enum.GetValues<ApiType>();
        var index = BalanceApiTypeComboBox.SelectedIndex;
        return index >= 0 && index < types.Length ? types[index] : ApiType.DeepSeek;
    }

    private void UpdateFieldAvailability()
    {
        var type = SelectedApiType();
        var isDeepSeek = type == ApiType.DeepSeek;
        var isKimi = type == ApiType.Kimi;
        var isAliyun = type is ApiType.AliyunBailian or ApiType.AliyunCoupon;
        var isCoupon = type == ApiType.AliyunCoupon;
        var isNewApi = type == ApiType.NewApi;

        ApiKeyTextBox.Enabled = ApiKeyLabel.Enabled = isDeepSeek || isKimi || isNewApi;
        KeyIdTextBox.Enabled = KeyIdLabel.Enabled = isAliyun;
        KeySecretTextBox.Enabled = KeySecretLabel.Enabled = isAliyun;
        CouponIdTextBox.Enabled = CouponIdLabel.Enabled = isCoupon;

        ApiUrlTextBox.Enabled = ApiUrlLabel.Enabled = isNewApi;
        CurrencyComboBox.Enabled = CurrencyLabel.Enabled = isNewApi;
    }

    private bool CommitCurrent()
    {
        if (_currentIndex < 0 || _currentIndex >= _providers.Count)
        {
            return true;
        }

        var editing = ReadEditor(_providers[_currentIndex]);

        if (editing.IsCompletelyBlank())
        {
            _providers.RemoveAt(_currentIndex);
            _currentIndex = Math.Min(_currentIndex, _providers.Count - 1);
            return true;
        }

        var missing = editing.MissingFields();
        if (missing.Count > 0)
        {
            var name = string.IsNullOrWhiteSpace(editing.Name) ? "(未命名)" : editing.Name;
            var answer = MessageBox.Show(
                $"{name} 缺少必填项：{string.Join("、", missing)}。\n\n是否返回修改？（选“否”将放弃本次修改）",
                "配置缺失",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer == DialogResult.Yes)
            {
                return false;
            }

            return true;
        }

        _providers[_currentIndex] = editing;
        return true;
    }

    private void ProviderListBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_suppress)
        {
            return;
        }

        var newIndex = ProviderListBox.SelectedIndex;
        if (newIndex < 0 || newIndex == _currentIndex)
        {
            return;
        }

        if (_currentIndex >= 0 && _currentIndex < _providers.Count)
        {
            var editing = ReadEditor(_providers[_currentIndex]);

            if (editing.IsCompletelyBlank())
            {
                _providers.RemoveAt(_currentIndex);
                RefreshList(newIndex > _currentIndex ? newIndex - 1 : newIndex);
                return;
            }

            var missing = editing.MissingFields();
            if (missing.Count > 0)
            {
                var name = string.IsNullOrWhiteSpace(editing.Name) ? "(未命名)" : editing.Name;
                var answer = MessageBox.Show(
                    $"{name} 缺少必填项：{string.Join("、", missing)}。\n\n是否返回修改？（选“否”将放弃本次修改）",
                    "配置缺失",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (answer == DialogResult.Yes)
                {
                    _suppress = true;
                    try
                    {
                        ProviderListBox.SelectedIndex = _currentIndex;
                    }
                    finally
                    {
                        _suppress = false;
                    }
                    return;
                }
            }
            else
            {
                _providers[_currentIndex] = editing;
            }
        }

        _currentIndex = ProviderListBox.SelectedIndex;
        FillEditor(_providers[_currentIndex]);
    }

    private void NewProviderButton_Click(object? sender, EventArgs e)
    {
        if (!CommitCurrent())
        {
            return;
        }

        _providers.Add(new ProviderConfig
        {
            Id = Guid.NewGuid().ToString("N"),
            Name = string.Empty,
            ApiType = ApiType.DeepSeek,
        });
        RefreshList(_providers.Count - 1);
        NameTextBox.Focus();
    }

    private void NameTextBox_TextChanged(object? sender, EventArgs e)
    {
        if (_suppress || _currentIndex < 0 || _currentIndex >= _providers.Count)
        {
            return;
        }

        var text = NameTextBox.Text.Trim();

        _suppress = true;
        try
        {
            ProviderListBox.Items[_currentIndex] = string.IsNullOrWhiteSpace(text) ? "(未命名)" : text;
        }
        finally
        {
            _suppress = false;
        }
    }

    private void DeleteButton_Click(object? sender, EventArgs e)
    {
        if (_currentIndex < 0 || _currentIndex >= _providers.Count)
        {
            return;
        }

        var provider = _providers[_currentIndex];
        var name = string.IsNullOrWhiteSpace(provider.Name) ? "(未命名)" : provider.Name;
        if (MessageBox.Show($"真的要删除「{name}」吗？此操作不可撤销！", "删除",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        _providers.RemoveAt(_currentIndex);
        RefreshList(Math.Min(_currentIndex, _providers.Count - 1));
    }

    private void MoveUpButton_Click(object? sender, EventArgs e) => Move(-1);

    private void MoveDownButton_Click(object? sender, EventArgs e) => Move(1);

    private void Move(int offset)
    {
        if (_currentIndex < 0 || !CommitCurrent())
        {
            return;
        }

        var target = _currentIndex + offset;
        if (target < 0 || target >= _providers.Count)
        {
            return;
        }

        (_providers[_currentIndex], _providers[target]) = (_providers[target], _providers[_currentIndex]);
        RefreshList(target);
    }

    private void ApplyButton_Click(object? sender, EventArgs e)
    {
        if (!CommitCurrent())
        {
            return;
        }

        var config = _configStore.Load();
        config.Providers.Clear();
        config.Providers.AddRange(_providers);
        config.AutoUpdateEnabled = AutoUpdateDataCheckBox.Checked;
        config.UpdateIntervalMinutes = (int)numericUpDown1.Value;
        config.EstimateUsageEnabled = EstimateUsageCheckBox.Checked;

        try
        {
            _configStore.Save(config);
        }
        catch (ConfigSaveFailedException)
        {
            MessageBox.Show(Strings.TODO_COPY_SAVE_FAILED, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Close();
    }

    private static string GetVersionText()
    {
        var assembly = typeof(SettingForm).Assembly;

        var informational = assembly
            .GetCustomAttributes(typeof(System.Reflection.AssemblyInformationalVersionAttribute), false)
            .OfType<System.Reflection.AssemblyInformationalVersionAttribute>()
            .FirstOrDefault()?.InformationalVersion;

        if (!string.IsNullOrWhiteSpace(informational))
        {
            var plus = informational.IndexOf('+');
            return plus >= 0 ? informational[..plus] : informational;
        }

        var version = assembly.GetName().Version;
        return version is null ? "未能获取到版本号 :(" : $"{version.Major}.{version.Minor}.{version.Build}";
    }
}
