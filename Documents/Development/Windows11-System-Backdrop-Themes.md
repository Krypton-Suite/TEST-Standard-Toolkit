# Windows 11 Mica and Acrylic themes

Extra themes that host the Windows 11 system backdrop on `KryptonForm`. The page shows Mica or Acrylic. Caption chrome, cards, and other controls stay opaque.

## Overview

A Krypton palette paints with GDI. Desktop blur is a window effect, not a colour. These themes combine a Microsoft 365 colour scheme with the same kind of per-palette DWM hook already used for macOS blur.

Owned by `Krypton.Themes` (the four palettes) and `Krypton.Toolkit` (the form hook and DWM calls). `Krypton.Themes` must be loaded, or the modes fall back to Microsoft 365 Blue like any other extra theme.

| Palette mode | Material | Surfaces |
|---|---|---|
| `MicaLight` | Mica (`DWMSBT_MAINWINDOW`) | Shared light caption and cards |
| `MicaDark` | Mica | Shared dark caption and cards |
| `AcrylicLight` | Acrylic (`DWMSBT_TRANSIENTWINDOW`) | Shared light caption and cards |
| `AcrylicDark` | Acrylic | Shared dark caption and cards |

Mica and Acrylic of the same luminance share one set of caption and card colours. The backdrop kind is the only difference.

## Architecture

```
PaletteMicaLight / PaletteAcrylicLight
        extends PaletteWindows11LightBase (Microsoft 365 White)
PaletteMicaDark / PaletteAcrylicDark
        extends PaletteWindows11DarkBase (Microsoft 365 Black Dark Mode)
                implements IWindows11SystemBackdrop
                        |
                        v
              KryptonForm (global or local palette)
                        |
                        v
         Windows11FormBackdropHelper
            DWMWA_USE_IMMERSIVE_DARK_MODE
            DwmExtendFrameIntoClientArea (sheet of glass)
            DWMWA_SYSTEMBACKDROP_TYPE
                        |
                        v
         Internal KryptonPanel paints the form transparency key
         Child controls paint their own opaque backgrounds
```

`Windows11FormBackdropHelper` is internal. Public detection is `IWindows11SystemBackdrop` (`BackdropKind`, `UseImmersiveDarkMode`).

Chrome kind stays `KryptonThemeChromeKind.Microsoft365`. Family key is `KryptonThemeFamilies.Windows11`. There is no new `KryptonManager.Palette*` property.

macOS blur and this backdrop both own the accent policy and the frame margins. Switching themes clears the other effect. A later macOS clear does not collapse the sheet of glass while the backdrop is still applied.

## Public API

```csharp
KryptonManager.GlobalPaletteMode = PaletteMode.MicaLight;
```

```csharp
public enum Windows11BackdropKind
{
    None = 1,    // DWMSBT_NONE
    Mica = 2,    // DWMSBT_MAINWINDOW
    Acrylic = 3  // DWMSBT_TRANSIENTWINDOW
}

public interface IWindows11SystemBackdrop
{
    Windows11BackdropKind BackdropKind { get; }
    bool UseImmersiveDarkMode { get; }
}
```

Display names: `Mica - Light`, `Mica - Dark`, `Acrylic - Light`, `Acrylic - Dark`.

## Usage

Set the global palette, or set `KryptonForm.PaletteMode` to one of the four modes. Place content directly on the form, or on a `KryptonPanel` that does not cover the whole client, when the material should remain visible. A dock-filled panel paints an opaque card and hides the page.

Do not paint the form transparency key (magenta, bug #1749) into content. Those pixels become holes.

## OS behaviour

| OS | Mica | Acrylic |
|---|---|---|
| Windows 11 22H2+ (`DWMWA_SYSTEMBACKDROP_TYPE` succeeds) | Mica | Acrylic |
| Earlier Windows | Solid light or dark fill. The client is not punched. | Windows 10 acrylic accent policy (`ACCENT_ENABLE_ACRYLICBLURBEHIND`), colour-key client |

`net472` uses the existing `DllImport` path. The effect is skipped in the designer and on MDI children.

## Edge cases

- Only the form's internal client panel is the hole. A normal `KryptonPanel`, button, input, or group box keeps its scheme colour.
- Leaving the theme sets the backdrop to none, clears the acrylic accent, and restores zero frame margins.
- Immersive dark mode is set from the palette and cleared when the backdrop is removed, so a later Office theme does not keep a dark system menu.
- Tabbed / Mica Alt (`DWMSBT_TABBEDWINDOW`) is declared on the interop enum and is not a theme in this pass.

## Validation

TestForm: `Windows11BackdropThemesDemo`, registered on `StartScreen` as "Windows 11 Mica and Acrylic".

```text
dotnet run --project ".\Source\Krypton Components\TestForm\TestForm.csproj" -c Debug
```

Screenshot helper (local, not CI):

```text
powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-Windows11BackdropScreenshot.ps1
```

`PrintWindow` records the colour-key client. The script uses a one-pixel inflate so the capture is the composited window.
