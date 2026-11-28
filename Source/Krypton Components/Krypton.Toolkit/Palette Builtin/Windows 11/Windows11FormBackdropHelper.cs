#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege et al. 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit;

/// <summary>
/// Applies or clears the Windows 11 system backdrop on a <see cref="KryptonForm"/> for an <see cref="IWindows11SystemBackdrop"/> palette.
/// </summary>
internal static class Windows11FormBackdropHelper
{
    internal static void ApplyWindowEffects(KryptonForm form, IWindows11SystemBackdrop palette)
    {
        if (!form.IsHandleCreated)
        {
            return;
        }

        // Designer and MDI children cannot host the layered colour-key client.
        if (form.InDesignMode() || form.IsMdiChild)
        {
            ClearWindowEffects(form);
            return;
        }

        // macOS blur and this backdrop both own the accent policy and frame margins.
        MacOSFormChromeHelper.ClearWindowEffects(form);

        PI.Dwm.WindowSetAttribute(form.Handle, PI.Dwm.DWMWINDOWATTRIBUTE.UseImmersiveDarkMode, palette.UseImmersiveDarkMode ? 1 : 0);
        PI.Dwm.Windows10EnableAcrylicBlurBehind(form.Handle, false, Color.Empty);
        PI.Dwm.WindowSheetOfGlass(form.Handle);

        bool systemBackdrop = PI.Dwm.WindowSetAttribute(
            form.Handle,
            PI.Dwm.DWMWINDOWATTRIBUTE.SystemBackdropType,
            (int)palette.BackdropKind);

        if (systemBackdrop)
        {
            form.NotifyWindows11Backdrop(true, true);
            return;
        }

        // Attribute 38 is Windows 11 22H2+. Mica has no older equivalent.
        if (palette.BackdropKind == Windows11BackdropKind.Acrylic)
        {
            PI.Dwm.Windows10EnableAcrylicBlurBehind(form.Handle, true, AcrylicFallbackTint(palette.UseImmersiveDarkMode));
            form.NotifyWindows11Backdrop(true, true);
            return;
        }

        PI.Dwm.WindowExtendIntoClientArea(form.Handle, new PI.MARGINS(0, 0, 0, 0));
        form.NotifyWindows11Backdrop(true, false);
    }

    internal static void ClearWindowEffects(KryptonForm form)
    {
        if (!form.Windows11BackdropApplied)
        {
            form.NotifyWindows11Backdrop(false, false);
            return;
        }

        if (form.IsHandleCreated && !form.InDesignMode())
        {
            PI.Dwm.WindowSetAttribute(form.Handle, PI.Dwm.DWMWINDOWATTRIBUTE.SystemBackdropType, (int)PI.Dwm.DWM_SYSTEMBACKDROP_TYPE.DWMSBT_NONE);
            PI.Dwm.WindowSetAttribute(form.Handle, PI.Dwm.DWMWINDOWATTRIBUTE.UseImmersiveDarkMode, 0);
            PI.Dwm.Windows10EnableAcrylicBlurBehind(form.Handle, false, Color.Empty);
            PI.Dwm.WindowExtendIntoClientArea(form.Handle, new PI.MARGINS(0, 0, 0, 0));
        }

        form.NotifyWindows11Backdrop(false, false);
    }

    private static Color AcrylicFallbackTint(bool dark) =>
        dark ? Color.FromArgb(200, 32, 32, 32) : Color.FromArgb(200, 243, 243, 243);
}
