using System.Runtime.InteropServices;
using System.Text;

namespace TranslucentTaskbar;

internal sealed record Mode(AccentState State, uint Color);

internal sealed class TaskbarApplier
{
    private volatile Mode? _current;
    private readonly System.Threading.Timer _timer;

    public TaskbarApplier()
    {
        _timer = new System.Threading.Timer(_ => ApplyCurrent(), null, 1000, 1000);
    }

    public Mode? Current
    {
        get => _current;
        set
        {
            _current = value;
            ApplyCurrent();
        }
    }

    private void ApplyCurrent()
    {
        var mode = _current;
        if (mode is null) SetAll(AccentState.ACCENT_DISABLED, 0);
        else SetAll(mode.State, mode.Color);
    }

    private static void SetAll(AccentState state, uint color)
    {
        IntPtr main = Native.FindWindow("Shell_TrayWnd", null);
        if (main != IntPtr.Zero) ApplyWindow(main, state, color);

        Native.EnumWindows((hwnd, _) =>
        {
            var name = new StringBuilder(64);
            _ = Native.GetClassName(hwnd, name, name.Capacity);
            if (name.ToString() == "Shell_SecondaryTrayWnd") ApplyWindow(hwnd, state, color);
            return true;
        }, IntPtr.Zero);
    }

    private static void ApplyWindow(IntPtr hwnd, AccentState state, uint color)
    {
        var policy = new AccentPolicy { AccentState = state, AccentFlags = 2, GradientColor = color };
        IntPtr ptr = Marshal.AllocHGlobal(Marshal.SizeOf<AccentPolicy>());
        try
        {
            Marshal.StructureToPtr(policy, ptr, false);
            var data = new WindowCompositionAttributeData
            {
                Attribute = WindowCompositionAttribute.WCA_ACCENT_POLICY,
                Data = ptr,
                SizeOfData = Marshal.SizeOf<AccentPolicy>(),
            };
            _ = Native.SetWindowCompositionAttribute(hwnd, ref data);
        }
        finally
        {
            Marshal.FreeHGlobal(ptr);
        }
    }
}
