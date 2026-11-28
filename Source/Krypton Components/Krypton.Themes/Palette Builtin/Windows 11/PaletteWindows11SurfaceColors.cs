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
/// Shared Win11 light and dark surface colours for Mica and Acrylic palettes.
/// </summary>
/// <remarks>
/// The form page itself is the DWM material. These colours are the opaque caption and cards that sit on top of it.
/// None of them is the form transparency key.
/// </remarks>
internal static class PaletteWindows11SurfaceColors
{
    private static readonly Color LightCaptionActive = Color.FromArgb(243, 243, 243);
    private static readonly Color LightCaptionInactive = Color.FromArgb(232, 232, 232);
    private static readonly Color LightCard = Color.White;
    private static readonly Color LightCardAlt = Color.FromArgb(249, 249, 249);

    private static readonly Color DarkCaptionActive = Color.FromArgb(32, 32, 32);
    private static readonly Color DarkCaptionInactive = Color.FromArgb(48, 48, 48);
    private static readonly Color DarkCard = Color.FromArgb(44, 44, 44);
    private static readonly Color DarkCardAlt = Color.FromArgb(50, 50, 50);

    internal static bool TryGet(bool dark, PaletteBackStyle style, PaletteState state, out Color color)
    {
        switch (style)
        {
            case PaletteBackStyle.FormMain:
            case PaletteBackStyle.FormCustom1:
            case PaletteBackStyle.FormCustom2:
            case PaletteBackStyle.FormCustom3:
                color = state == PaletteState.Disabled
                    ? (dark ? DarkCaptionInactive : LightCaptionInactive)
                    : (dark ? DarkCaptionActive : LightCaptionActive);
                return true;
            case PaletteBackStyle.PanelClient:
            case PaletteBackStyle.ControlGroupBox:
                color = dark ? DarkCard : LightCard;
                return true;
            case PaletteBackStyle.PanelAlternate:
                color = dark ? DarkCardAlt : LightCardAlt;
                return true;
            default:
                color = Color.Empty;
                return false;
        }
    }
}
