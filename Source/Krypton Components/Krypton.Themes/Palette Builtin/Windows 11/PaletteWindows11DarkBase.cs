#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege et al. 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Themes;

/// <summary>
/// Microsoft 365 Black (Dark Mode) chrome with the shared Windows 11 dark caption and card colours.
/// </summary>
/// <remarks>
/// Mica Dark and Acrylic Dark differ only by <see cref="BackdropKind"/>.
/// </remarks>
public abstract class PaletteWindows11DarkBase : PaletteMicrosoft365BlackDarkMode, IWindows11SystemBackdrop
{
    /// <inheritdoc />
    public bool UseImmersiveDarkMode => true;

    /// <inheritdoc />
    public abstract Windows11BackdropKind BackdropKind { get; }

    /// <inheritdoc />
    public override Color GetBackColor1(PaletteBackStyle style, PaletteState state) =>
        PaletteWindows11SurfaceColors.TryGet(true, style, state, out Color color)
            ? color
            : base.GetBackColor1(style, state);

    /// <inheritdoc />
    public override Color GetBackColor2(PaletteBackStyle style, PaletteState state) =>
        PaletteWindows11SurfaceColors.TryGet(true, style, state, out Color color)
            ? color
            : base.GetBackColor2(style, state);
}
