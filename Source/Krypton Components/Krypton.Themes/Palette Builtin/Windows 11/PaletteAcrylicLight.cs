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
/// Windows 11 Acrylic on the shared light Windows 11 surfaces. The form client shows Acrylic; controls stay opaque.
/// </summary>
public sealed class PaletteAcrylicLight : PaletteWindows11LightBase
{
    /// <inheritdoc />
    public override Windows11BackdropKind BackdropKind => Windows11BackdropKind.Acrylic;
}
