namespace TranslucentTaskbar;

internal enum AccentState
{
    ACCENT_DISABLED = 0,
    ACCENT_ENABLE_GRADIENT = 1,             // solid color, opague
    ACCENT_ENABLE_TRANSPARENTGRADIENT = 2,  // fully see-through with tint
    ACCENT_ENABLE_BLURBEHIND = 3,           // blur + tint (smooth on w10)
    ACCENT_ENABLE_ACRYLICBLURBEHIND = 4,    // acryllic + tint (might lag on w10)
}

