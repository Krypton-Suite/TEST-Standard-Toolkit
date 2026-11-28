# Feature: Windows 11 Mica and Acrylic themes

## Summary

Adds four extra themes — Mica Light, Mica Dark, Acrylic Light, and Acrylic Dark — that show the Windows 11 desktop material through a `KryptonForm` page. Caption chrome, cards, and other controls stay opaque. On Windows 11 22H2 or later the material is Mica or Acrylic. On earlier Windows, Mica keeps a solid light or dark fill and Acrylic uses the Windows 10 acrylic blur.

## Related issues

- None. Inspired by `Documents/Mica-WindowsForms-main.zip`.

## Type of change

- [x] Feature / enhancement (`Implemented`)

## Changes

- `Krypton.Interop`: `DWMWA_USE_IMMERSIVE_DARK_MODE` (20), `DWMWA_SYSTEMBACKDROP_TYPE` (38), and `Windows10EnableAcrylicBlurBehind` beside the existing blur-behind helper.
- `Krypton.Toolkit`: `IWindows11SystemBackdrop` and `Windows11FormBackdropHelper`. `KryptonForm` applies the backdrop the same way it applies macOS blur, and paints only its internal client panel with the form transparency key while the backdrop is active.
- `Krypton.Themes`: the four palettes, Microsoft 365 chrome, shared light and dark surfaces, family `Windows11`.
- TestForm: `Windows11BackdropThemesDemo`.

## Affected packages & target frameworks

- Packages: `Krypton.Interop`, `Krypton.Toolkit`, `Krypton.Themes`.
- TFMs verified: `net472`, `net48`, `net481`, `net8.0-windows`, `net9.0-windows`, `net10.0-windows`, `net11.0-windows` (Debug suite build, 0 warnings, 0 errors).

## Validation

- TestForm demo: `Windows11BackdropThemesDemo` (registered in `StartScreen.AddButtons()` as "Windows 11 Mica and Acrylic").
- Standard-Toolkit-Demos: not updated. The existing clone is on `alpha-4550-caption-textbox` with unrelated uncommitted changes (`KryptonForm Examples`, `README.md`, the Debug Dev solution, and an untracked `KryptonCaptionForm Example`). Those changes were left in place.
- Manual steps:
  1. Open TestForm and launch "Windows 11 Mica and Acrylic".
  2. Switch Mica Light, Mica Dark, Acrylic Light, and Acrylic Dark.
  3. On Windows 11 22H2 or later, the page around the strip and card shows the desktop material. The strip, card, button, check box, and text box stay opaque.
  4. On earlier Windows, Mica stays a solid fill and Acrylic uses the Windows 10 acrylic blur.
- Build: `dotnet build ".\Source\Krypton Components\Krypton Toolkit Suite 2022 - VS2022.sln" -c Debug`

![Build log](./windows11-mica-acrylic-build.png)

## Screenshots / GIFs

Composited window captures (`CopyFromScreen` via a one-pixel inflate). `PrintWindow` records the colour-key client instead of the DWM material.

![Mica Light](./windows11-mica-light.png)

![Mica Dark](./windows11-mica-dark.png)

![Acrylic Light](./windows11-acrylic-light.png)

![Acrylic Dark](./windows11-acrylic-dark.png)

## Changelog

- Entry added to `Documents/Changelog/Changelog.md`:

```markdown
- Implemented, Windows 11 Mica and Acrylic extra themes (Mica Light, Mica Dark, Acrylic Light, Acrylic Dark) in `Krypton.Themes`.
  - Selecting one of these themes on a `KryptonForm` shows the desktop material through the page. Caption chrome, cards, and other controls stay opaque.
  - On Windows 11 22H2 or later the material is Mica or Acrylic. On earlier Windows, Mica keeps a solid light or dark fill and Acrylic uses the Windows 10 acrylic blur.
  - To use, you will need to download the [Krypton.Standard.Toolkit](https://www.nuget.org/packages/Krypton.Standard.Toolkit) NuGet package (or reference `Krypton.Themes` alongside `Krypton.Toolkit`), so the Extra themes are discovered at runtime.
```

## Breaking changes & migration

None. The four `PaletteMode` values are appended before `Custom`, so existing mode integers stay stable. `Custom` remains last.

## Developer documentation

- `Documents/Development/Windows11-System-Backdrop-Themes.md`
