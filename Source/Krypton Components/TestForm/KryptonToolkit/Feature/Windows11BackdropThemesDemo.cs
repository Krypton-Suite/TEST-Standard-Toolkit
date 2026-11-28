#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege et al. 2026. All rights reserved.
 *
 */
#endregion

namespace TestForm;

/// <summary>
/// Switches the Windows 11 Mica and Acrylic extra themes on a <see cref="KryptonForm"/>.
/// </summary>
public partial class Windows11BackdropThemesDemo : KryptonForm
{
    private static readonly (string Name, PaletteMode Mode)[] Themes =
    {
        ("Mica Light", PaletteMode.MicaLight),
        ("Mica Dark", PaletteMode.MicaDark),
        ("Acrylic Light", PaletteMode.AcrylicLight),
        ("Acrylic Dark", PaletteMode.AcrylicDark)
    };

    private PaletteMode _previousMode;
    private bool _suppressApply;

    public Windows11BackdropThemesDemo()
    {
        InitializeComponent();
    }

    private void Windows11BackdropThemesDemo_Load(object sender, EventArgs e)
    {
        _previousMode = KryptonManager.CurrentGlobalPaletteMode;
        _suppressApply = true;
        cmbTheme.Items.Clear();
        foreach (var theme in Themes)
        {
            cmbTheme.Items.Add(theme.Name);
        }

        cmbTheme.SelectedIndex = 0;
        _suppressApply = false;
        ApplySelectedTheme();
        RefreshStatus();
    }

    private void Windows11BackdropThemesDemo_FormClosed(object sender, FormClosedEventArgs e) =>
        ThemeManager.ApplyTheme(_previousMode, kryptonManager1);

    private void cmbTheme_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_suppressApply)
        {
            return;
        }

        ApplySelectedTheme();
        RefreshStatus();
    }

    private void ApplySelectedTheme()
    {
        if (cmbTheme.SelectedIndex < 0 || cmbTheme.SelectedIndex >= Themes.Length)
        {
            return;
        }

        ThemeManager.ApplyTheme(Themes[cmbTheme.SelectedIndex].Mode, kryptonManager1);
    }

    private void RefreshStatus()
    {
        var mode = KryptonManager.CurrentGlobalPaletteMode;
        var family = KryptonThemeCatalog.TryGetDescriptor(mode, out var descriptor) && descriptor != null
            ? descriptor.Family
            : @"(unknown)";
        var backdrop = KryptonThemeCatalog.GetPalette(mode) is IWindows11SystemBackdrop systemBackdrop
            ? systemBackdrop.BackdropKind.ToString()
            : @"none";
        klblStatus.Values.Text = $"Current: {mode} | Family: {family} | Backdrop: {backdrop}";
    }
}
