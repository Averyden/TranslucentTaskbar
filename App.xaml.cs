using System.Windows;
using Hardcodet.Wpf.TaskbarNotification;

namespace TranslucentTaskbar;

public partial class App : Application
{
    private TaskbarApplier _applier = null!;
    private MainWindow _dashboard = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        var settings = Settings.Load();
        _applier = new TaskbarApplier { Current = settings.ToMode() };
        _dashboard = new MainWindow(_applier, settings);

        var icon = (TaskbarIcon)FindResource("TrayIcon");
        icon.TrayMouseDoubleClick += (_, _) => ShowDashboard();
    }

    private void ShowDashboardClick(object sender, RoutedEventArgs e) => ShowDashboard();

    private void ExitClick(object sender, RoutedEventArgs e) => ExitApp();

    public void ShowDashboard()
    {
        _dashboard.Show();
        _dashboard.Activate();
    }

    public void ExitApp()
    {
        _applier.Current = null;
        Current.Shutdown();
    }
}
