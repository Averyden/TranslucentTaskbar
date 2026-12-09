using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace TranslucentTaskbar;

public partial class MainWindow : Window
{
    private readonly TaskbarApplier _applier;
    private readonly Settings _settings;

    public MainWindow(TaskbarApplier applier, Settings settings)
    {
        InitializeComponent();
        _applier = applier;
        _settings = settings;

        foreach (RadioButton rb in ModePanel.Children.OfType<RadioButton>())
            rb.Checked += (_, _) => Refresh();
        foreach (RadioButton rb in TintPanel.Children.OfType<RadioButton>())
            rb.Checked += (_, _) => Refresh();
        OpacitySlider.ValueChanged += (_, _) => OnSliderChanged();
        OpacityBox.LostFocus += (_, _) => OnBoxCommitted();
        OpacityBox.KeyDown += (_, e) =>
        {
            if (e.Key is System.Windows.Input.Key.Enter or System.Windows.Input.Key.Return)
                OnBoxCommitted();
        };
        AutostartBox.Checked += (_, _) => SetAutostart(true);
        AutostartBox.Unchecked += (_, _) => SetAutostart(false);

        Restore(settings);
    }

    private void Restore(Settings s)
    {
        OpacitySlider.Value = Math.Round(s.Alpha * 100.0 / 255.0);
        foreach (RadioButton rb in TintPanel.Children.OfType<RadioButton>())
            rb.IsChecked = rb.Tag.ToString() == s.Tint;
        foreach (RadioButton rb in ModePanel.Children.OfType<RadioButton>())
            rb.IsChecked = rb.Tag.ToString() == s.Mode;
        AutostartBox.IsChecked = Autostart.IsEnabled();
        Refresh();
    }

    private void OnSliderChanged()
    {
        OpacityBox.Text = ((int)OpacitySlider.Value).ToString();
        Refresh();
    }

    private void OnBoxCommitted()
    {
        if (int.TryParse(OpacityBox.Text.Trim(), out int value))
        {
            OpacitySlider.Value = Math.Clamp(value, 0, 100);
        }
        OpacityBox.Text = ((int)OpacitySlider.Value).ToString();
    }

    private void Refresh()
    {
        string mode = ActiveTag(ModePanel);
        _settings.Mode = mode;
        _settings.Tint = ActiveTag(TintPanel);
        _settings.Alpha = (byte)Math.Round(OpacitySlider.Value * 255.0 / 100.0);
        _settings.Save();

        _applier.Current = mode switch
        {
            "Blur" => new Mode(AccentState.ACCENT_ENABLE_BLURBEHIND, _settings.Color()),
            "Acrylic" => new Mode(AccentState.ACCENT_ENABLE_ACRYLICBLURBEHIND, _settings.Color()),
            "Clear" => new Mode(AccentState.ACCENT_ENABLE_TRANSPARENTGRADIENT, _settings.Color()),
            _ => null,
        };
    }

    private void SetAutostart(bool enabled)
    {
        Autostart.Set(enabled);
        _settings.Autostart = enabled;
        _settings.Save();
    }

    private static string ActiveTag(Panel panel) =>
        panel.Children.OfType<RadioButton>().First(rb => rb.IsChecked == true).Tag.ToString()!;

    protected override void OnClosing(CancelEventArgs e)
    {
        e.Cancel = true;
        Hide();
    }
}
