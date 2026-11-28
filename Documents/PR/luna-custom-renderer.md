# Fix: Give Luna its own renderer

## Summary

Windows XP Luna caption, frame, button, combo, and progress painting now lives on `RenderWindowsXPLuna`. Royale, Zune, and Embedded stay on the shared Windows XP renderer. A custom palette can replace the Luna renderer with `KryptonCustomPaletteBase.BaseRenderer`.

## Type of change

- [x] Bug fix (`Resolved`)
- [ ] Feature / enhancement (`Implemented`)
- [ ] **Breaking change** (API removal/rename, behavior change requiring migration, assembly/namespace move)
- [ ] Documentation only

## Changes

- `Krypton.Toolkit`: `RenderWindowsXPLuna` draws the Luna sheets. `KryptonWindowsXPLunaRenderer` draws Luna menu-bar and toolbar buttons. The shared Windows XP renderer is the gradient and sprite-slice path used by the other XP themes. Luna progress runs only when the resolved renderer is `RenderWindowsXPLuna`.
- `TestForm`: `CustomRendererDemo` uses a `KryptonCustomPaletteBase` based on Luna Blue. Clearing `BaseRenderer` restores Luna. Assigning a stripe renderer paints standalone buttons with orange bands and returns the progress bar to the standard bar.

## Affected packages & target frameworks

- Packages: `Krypton.Toolkit`.
- TFMs verified: `net472` for the screenshots. The suite Debug build below covers the solution TFMs.

## Validation

- TestForm demos: `WindowsXPThemesDemo` and `CustomRendererDemo` (registered in `StartScreen.AddButtons()`).
- Standard-Toolkit-Demos: no new example. This uses the existing `BaseRenderer` property.
- Manual steps:
  1. Open Windows XP Themes and choose Luna Blue. Caption, button, progress chunks, and the open combo highlight match the Luna sheets.
  2. Open Custom renderer. With Luna renderer, the sample button and progress chunks are Luna.
  3. Click Use stripe renderer. Standalone buttons show orange bands. The check stays a Luna check. The progress bar uses the standard bar.
- Build: `dotnet build ".\Source\Krypton Components\Krypton Toolkit Suite 2022 - VS2022.sln" -c Debug`

![Build log](./luna-custom-renderer-build.png)

## Screenshots / GIFs

Luna Blue after the renderer move, including the open theme list. Then the custom-renderer demo with Luna's renderer and with the stripe renderer.

![Luna Blue](./windows-xp-luna-blue.png)

![Luna Blue theme list](./windows-xp-luna-blue-dropdown.png)

![Custom renderer using Luna](./luna-custom-renderer-luna.png)

![Custom renderer using stripes](./luna-custom-renderer-stripe.png)

## Changelog

- Entry added to `Documents/Changelog/Changelog.md`:

```markdown
- Resolved, Windows XP Luna caption, frame, button, and progress painting is owned by `RenderWindowsXPLuna`. A custom palette can replace that renderer with `KryptonCustomPaletteBase.BaseRenderer`.
```

## Breaking changes & migration

None. `KryptonWindowsXPRenderer` is no longer sealed so the Luna tool-strip renderer can derive from it.

## Developer documentation

No new guide. `BaseRenderer` is the existing custom-renderer hook.

## Checklist

- [x] Builds for `net472` and is C# 7.3 compatible where required
- [x] New compiler/analyzer warnings in touched code addressed
- [x] `Documents/Changelog/Changelog.md` updated
- [x] TestForm demo added or updated (features / observable bug fixes)
- [x] Screenshots/GIFs included (UI changes)
- [x] Build log screenshot included
- [x] Breaking-change impact and TFM notes documented above
