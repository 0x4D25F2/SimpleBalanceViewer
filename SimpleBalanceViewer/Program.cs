using Serilog;
using SimpleBalanceView.Config;
using Log = Serilog.Log;

namespace SimpleBalanceView;

internal static class Program
{
    private const string MutexName = @"Local\SimpleBalanceViewer.SingleInstance";

    [STAThread]
    private static void Main()
    {
        using var mutex = new Mutex(true, MutexName, out var createdNew);
        if (!createdNew)
        {
            MessageBox.Show("Simple Balance Viewer 已经在运行。", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        Directory.CreateDirectory(LogDirectory);

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.File(
                Path.Combine(LogDirectory, "app-.log"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 7,
                shared: true)
            .CreateLogger();

        try
        {
            ApplicationConfiguration.Initialize();
            HookGlobalExceptionHandlers();

            var configStore = new ConfigStore();
            var store = new SimpleBalanceView.Data.SqliteStore();
            using var summary = new SummaryService(configStore, store);

            summary.Start();
            Application.Run(new MainForm(configStore, summary));
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "启动失败");
            MessageBox.Show($"启动失败：{ex.Message}\n\n日志目录：{LogDirectory}", "错误",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }

    private static string LogDirectory =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SimpleBalanceView", "logs");

    private static void HookGlobalExceptionHandlers()
    {
        Application.ThreadException += (_, e) =>
        {
            Log.Error(e.Exception, "UI 线程未处理异常");
            MessageBox.Show($"发生错误：{e.Exception.Message}", "错误",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        };

        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            Log.Fatal(e.ExceptionObject as Exception, "未处理的异常");

        TaskScheduler.UnobservedTaskException += (_, e) =>
        {
            Log.Error(e.Exception, "未观察的任务异常");
            e.SetObserved();
        };
    }
}
