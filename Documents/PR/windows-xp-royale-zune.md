# Fix: Royale and Zune sprite chrome

## Summary

Windows XP Royale, Royale Noir, and Zune now paint their caption, frame, button, check, radio, combo, and progress art from the sheets already in `Krypton.Resources`. Luna uses the same sprite renderer. Embedded stays on the shared Windows XP gradient renderer.

## Type of change

- [x] Bug fix (`Resolved`)
- [ ] Feature / enhancement (`Implemented`)
- [ ] **Breaking change** (API removal/rename, behavior change requiring migration, assembly/namespace move)
- [ ] Documentation only

## Changes

- `Krypton.Toolkit`: `RenderWindowsXPSprite` 9-slices a registered sheet. Luna, Royale, Royale Noir, and Zune derive from it. The tool-strip renderer uses the current theme's button sheet. Progress chunks follow that renderer.
- `Krypton.Themes`: Royale, Royale Noir, and Zune palettes return their caption, frame, button, check, radio, and caption-glyph sheets. Highlight colours already on those palettes are unchanged.

## Affected packages & target frameworks

- Packages: `Krypton.Toolkit`, `Krypton.Themes`.
- TFMs verified: `net472` for the screenshots. The suite Debug build below covers the solution TFMs.

## Validation

- TestForm demo: `WindowsXPThemesDemo`.
- Standard-Toolkit-Demos: no new example. The existing theme list already includes these palettes.
- Manual steps:
  1. Open Windows XP Themes and choose Luna Blue. The caption corners are the caption colour, and the progress chunks are green.
  2. Choose Royale, Royale Noir, and Zune. Caption, frame, buttons, check, radio, and progress use that theme's sheets.
  3. Embedded still uses the gradient renderer.
- Build: `dotnet build ".\Source\Krypton Components\Krypton Toolkit Suite 2022 - VS2022.sln" -c Debug`

![Build log](./windows-xp-royale-zune-build.png)

## Screenshots / GIFs

Luna Blue after the shared sprite renderer, then Royale, Royale Noir, and Zune.

![Luna Blue](./windows-xp-luna-blue.png)

![Royale](./windows-xp-royale.png)

![Royale Noir](./windows-xp-royale-noir.png)

![Zune](./windows-xp-zune.png)

## Changelog

- Entry added to `Documents/Changelog/Changelog.md`:

```markdown
- Resolved, Windows XP sprite caption corners no longer bleed magenta, and Luna Blue progress uses the green chunk.
- Resolved, Windows XP Royale, Royale Noir, and Zune paint their caption, frame, button, check, radio, and progress sheets. Embedded stays on the shared Windows XP gradient renderer.
```

## Breaking changes & migration

None.

## Developer documentation

No new guide.

## Checklist

- [x] Builds for `net472` and is C# 7.3 compatible where required
- [x] New compiler/analyzer warnings in touched code addressed
- [x] `Documents/Changelog/Changelog.md` updated
- [x] TestForm demo added or updated (features / observable bug fixes)
- [x] Screenshots/GIFs included (UI changes)
- [x] Build log screenshot included
- [x] Breaking-change impact and TFM notes documented above
