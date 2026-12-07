using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using SimpleBalanceView.Models;

namespace SimpleBalanceView.Config;

public sealed class ConfigStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() },
    };

    public string FilePath { get; }

    public string? LastLoadWarning { get; private set; }

    public ConfigStore(string? filePath = null)
    {
        FilePath = filePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SimpleBalanceView",
            "config.json");
    }

    public AppConfig Load()
    {
        LastLoadWarning = null;

        if (!File.Exists(FilePath))
        {
            return new AppConfig();
        }

        try
        {
            var json = File.ReadAllText(FilePath);
            var config = JsonSerializer.Deserialize<AppConfig>(json, JsonOptions) ?? new AppConfig();
            return config.Normalized();
        }
        catch (Exception ex) when (ex is JsonException or IOException)
        {
            var backup = $"{FilePath}.corrupt-{DateTime.Now:yyyyMMddHHmmss}";
            try
            {
                File.Copy(FilePath, backup, overwrite: true);
            }
            catch
            {
            }

            LastLoadWarning = $"配置文件无法读取，已备份为 {Path.GetFileName(backup)}：{ex.Message}";
            return new AppConfig();
        }
    }

    public void Save(AppConfig config)
    {
        var directory = Path.GetDirectoryName(FilePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(config.Normalized(), JsonOptions);
        var temp = FilePath + ".tmp";

        File.WriteAllText(temp, json);
        File.Move(temp, FilePath, overwrite: true);
    }
}
