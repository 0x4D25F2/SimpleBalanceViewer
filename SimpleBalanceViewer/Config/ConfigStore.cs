using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using SimpleBalanceView.Models;
using SimpleBalanceView.Services;

using Log = Serilog.Log;

namespace SimpleBalanceView.Config;

public sealed class ConfigSaveFailedException : Exception
{
    public ConfigSaveFailedException(string message, Exception? inner = null) : base(message, inner)
    {
    }
}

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
            var config = (JsonSerializer.Deserialize<AppConfig>(json, JsonOptions) ?? new AppConfig()).Normalized();

            DecryptSecrets(config);

            return config;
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
        var snapshot = config.Normalized();

        try
        {
            var encrypted = new List<(ProviderConfig Provider, string? ApiKeyEnc, string? KeySecretEnc)>(snapshot.Providers.Count);

            foreach (var provider in snapshot.Providers)
            {
                encrypted.Add((provider,
                    EncryptField(provider.ApiKey, provider.ApiKeyEnc),
                    EncryptField(provider.KeySecret, provider.KeySecretEnc)));
            }

            foreach (var item in encrypted)
            {
                item.Provider.ApiKeyEnc = item.ApiKeyEnc;
                item.Provider.KeySecretEnc = item.KeySecretEnc;
            }
        }
        catch (Exception ex)
        {
            LogFailure("protect", ex);
            throw new ConfigSaveFailedException("Config save failed", ex);
        }

        try
        {
            var json = JsonSerializer.Serialize(snapshot, JsonOptions);

            var directory = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var temp = FilePath + ".tmp";
            File.WriteAllText(temp, json);
            File.Move(temp, FilePath, overwrite: true);
        }
        catch (Exception ex)
        {
            LogFailure("io", ex);
            throw new ConfigSaveFailedException("Config save failed", ex);
        }
    }

    private static void DecryptSecrets(AppConfig config)
    {
        foreach (var provider in config.Providers)
        {
            var keyNeedsReinput = false;
            var secretNeedsReinput = false;

            provider.ApiKey = ResolveSecret(
                provider.ApiKeyEnc, provider.Id, nameof(ProviderConfig.ApiKey), ref keyNeedsReinput);

            provider.KeySecret = ResolveSecret(
                provider.KeySecretEnc, provider.Id, nameof(ProviderConfig.KeySecret), ref secretNeedsReinput);

            provider.NeedsReinput = keyNeedsReinput || secretNeedsReinput;
        }
    }

    private static string? ResolveSecret(
        string? stored, string providerId, string field, ref bool needsReinput)
    {
        if (string.IsNullOrEmpty(stored))
        {
            return null;
        }

        if (!SecretProtector.IsProtected(stored))
        {
            needsReinput = true;

            Log.Warning(
                "Secret is not in dpapi1 format, treated as unreadable: provider={ProviderId} field={Field}",
                providerId, field);

            return null;
        }

        try
        {
            return SecretProtector.Unprotect(stored);
        }
        catch (SecretUnprotectException ex)
        {
            needsReinput = true;

            var cause = ex.InnerException ?? ex;
            Log.Warning(
                "Secret unprotect failed: provider={ProviderId} field={Field} type={ExceptionType} hresult={HResult}",
                providerId, field, cause.GetType().Name, cause.HResult);

            return null;
        }
    }

    private static string? EncryptField(string? plain, string? existingCipher)
    {
        if (string.IsNullOrEmpty(plain))
        {
            return existingCipher;
        }

        return SecretProtector.Protect(plain);
    }

    private static void LogFailure(string stage, Exception ex)
    {
        Log.Error(
            "Config save failed: stage={Stage} type={ExceptionType} hresult={HResult}",
            stage, ex.GetType().Name, ex.HResult);
    }
}
