using System.Windows;
using System.Windows.Controls;

namespace TranslucentTaskbar;

public partial class MainWindow : Window
{
    private static readonly Dictionary<string, uint> Tints = new()
    {
        ["Dark"] = 0x202020u,
        ["Blue"] = 0x2B3A52u,
        ["Magenta"] = 0x2D2038u,
        ["None"] = 0x000000u,
    };

    private readonly TaskbarApplier _applier;
    private AccentState _mode = AccentState.ACCENT_ENABLE_BLURBEHIND;

    public MainWindow(TaskbarApplier applier)
    {
        InitializeComponent();
        _applier = applier;
        OpacitySlider.ValueChanged += (_, _) => Refresh();
        foreach (RadioButton rb in TintPanel.Children.OfType<RadioButton>())
            rb.Checked += (_, _) => Refresh();
        Refresh();
    }

    private void ModeClick(object sender, RoutedEventArgs e)
    {
        _mode = ((Button)sender).Tag.ToString() switch
        {
            "Blur" => AccentState.ACCENT_ENABLE_BLURBEHIND,
            "Acrylic" => AccentState.ACCENT_ENABLE_ACRYLICBLURBEHIND,
            "Clear" => AccentState.ACCENT_ENABLE_TRANSPARENTGRADIENT,
            _ => AccentState.ACCENT_DISABLED,
        };
        Refresh();
    }

    private void Refresh()
    {
        if (_mode == AccentState.ACCENT_DISABLED)
        {
            _applier.Current = null;
            return;
        }

        string tint = TintPanel.Children.OfType<RadioButton>().First(rb => rb.IsChecked == true).Tag.ToString()!;
        byte alpha = (byte)OpacitySlider.Value;
        uint color = tint == "None" ? 0u : ((uint)alpha << 24) | Tints[tint];
        _applier.Current = new Mode(_mode, color);
    }
}
