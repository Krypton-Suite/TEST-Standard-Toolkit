# Fix: Paint Windows XP Luna chrome from the Luna sprite sheets

## Summary

Luna Blue, Olive, and Silver now paint the extracted Luna caption, frame, button, check, radio, and progress sprites, and they use each scheme's highlight and caption colours. Push buttons keep the sheet's rounded corner and, when the button is the form default, the theme accent border. Caption chroma is filled with the neighbouring caption colour, and Luna Blue progress uses the green chunk. Luna Blue's bottom edge is the blue frame, the caption corners are rounded, and the client sits against that frame. The icon, window text, button specs, and caption buttons sit on that caption instead of being clipped by the frame. Combo and menu selection is the scheme highlight (Blue and Olive white text, Silver black text) instead of the push-button orange accent.

## Type of change

- [x] Bug fix (`Resolved`)
- [ ] Feature / enhancement (`Implemented`)
- [ ] **Breaking change** (API removal/rename, behavior change requiring migration, assembly/namespace move)
- [ ] Documentation only

## Changes

- `Krypton.Toolkit`: cached per-scheme Luna sheets, 9-slice drawing with the caption chroma key, form frame edges, push-button and combo-button faces, caption glyphs, and a Luna menu colour table. Luna progress paints the track and tiled chunks.
- `Krypton.Themes`: Luna Blue, Olive, and Silver supply those sheets and the scheme highlight, caption, dialog, and group-box colours. Embedded stays on its gradient renderer.
- `TestForm`: `WindowsXPThemesDemo` includes a checked radio beside the existing checkbox.

## Affected packages & target frameworks

- Packages: `Krypton.Toolkit`, `Krypton.Themes`.
- TFMs verified: `net472` for the screenshots. The suite Debug build below covers the solution TFMs.

## Validation

- TestForm demo: `WindowsXPThemesDemo` (registered in `StartScreen.AddButtons()`).
- Standard-Toolkit-Demos: no Windows XP example exists, so TestForm is the demo.
- Manual steps:
  1. Open Windows XP Themes and choose Luna Blue, Luna Olive, and Luna Silver.
  2. The caption and frame follow that scheme. Push buttons are rounded; the form's default button shows the accent border. The progress bar tiles the scheme chunks, and the check and radio show the Luna glyphs.
  3. Open the theme combo. The tracked row uses the scheme highlight, not the orange push-button accent.
- Build: `dotnet build ".\Source\Krypton Components\Krypton Toolkit Suite 2022 - VS2022.sln" -c Debug`

![Build log](./windows-xp-luna-blue-build.png)

## Screenshots / GIFs

Luna Blue push buttons. The normal face is the gray rounded sheet. Making the button the form default shows the orange accent border.

![Luna Blue buttons](./windows-xp-luna-buttons.png)

![Normal push button](./windows-xp-luna-button-normal.png)

![Default push button](./windows-xp-luna-button-default.png)

Luna Blue, Olive, and Silver with the combo closed, then Luna Blue with the theme list open.

![Luna Blue](./windows-xp-luna-blue.png)

![Luna Olive](./windows-xp-luna-olive.png)

![Luna Silver](./windows-xp-luna-silver.png)

![Luna Blue theme list](./windows-xp-luna-blue-dropdown.png)

## Changelog

- Entry added to `Documents/Changelog/Changelog.md`:

```markdown
- Resolved, Windows XP push buttons follow the rounded sheet. A normal button is the gray face, and the default button shows the theme accent border.
- Resolved, Windows XP sprite title bars no longer clip the icon, window text, button specs, or caption buttons. The caption paints the full title bar, including the gloss along the top.
```

## Breaking changes & migration

None.

## Developer documentation

No new guide. This corrects the existing Luna themes rather than adding a subsystem.

## Checklist

- [x] Builds for `net472` and is C# 7.3 compatible where required
- [x] New compiler/analyzer warnings in touched code addressed
- [x] `Documents/Changelog/Changelog.md` updated
- [x] TestForm demo added or updated (features / observable bug fixes)
- [x] Screenshots/GIFs included (UI changes)
- [x] Build log screenshot included
- [x] Breaking-change impact and TFM notes documented above
