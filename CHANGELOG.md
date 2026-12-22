# Changelog

## 1.1.18

- Added attribution for the original Rim More Minerals mod by Antonio (antoniojmalves), including its Nexus Mods source page.
- Clarified that the Steam Workshop link is a distribution page, separate from the original Nexus Mods source.

## 1.1.4

Documentation and localisation refresh.

- Updated the player-facing description of map ore density and individual ore weights.
- Clarified that the density setting controls the number of ore-lump placements, while individual values change the relative selection weights.
- Documented the meteorite settings and their independence from map ore-weight overrides.
- Updated all 10 language files with the individual-weight setting labels, explanation, reset text and missing-Def notice.
- Refreshed the publishing checklist and corrected the old +200% / RimWorld 1.6-only instructions.

## 1.1.3

- Reworked the mineable selection patch to mirror the RimWorld 1.7 `ChooseThingDef` candidate enumeration, forced-Def path, max-value filter and weighted fallback.
- Added a vanilla-weight fallback when the settings cache is not ready.
- Deferred original-weight capture until Def loading is finished.
- Fixed settings-list serialization ordering and reset-field buffering.

## 1.1.2

- Fixed an early empty-Def-list cache and broadened mineable Def detection to use `mineableThing`.
- Added a log message reporting the number of mineable resource definitions discovered.

## 1.1.1

- Fixed saving the parallel DefName/value lists before Scribe serializes them.
- Clear the displayed input buffers when restoring individual ore weights.

## 1.1.0

- Added direct editing of each mineable Def's original `mineableScatterCommonality` value.
- Added zero-weight support and restore-original-weights control.
- Kept individual map-generation weights separate from meteorite ore selection and did not mutate ThingDef fields.
- Added English and Korean translations for the new settings.

## 1.0.9

- Increased the map ore density slider maximum from +200% to +1000%.

## 1.0.2

- Added the RimWorld 1.7 / .NET 10 build project and relative game/Harmony references.
- Added the AI work guide and refreshed the build documentation.

## 1.0.0

First public release for RimWorld 1.6.

- More ore on newly generated maps.
- Meteorites on a fixed 15–30 day interval (toggleable).
- Meteorites always carry ore instead of plain stone (toggleable).
- Meteorite shape (cross / 3×3 / star) selected by ore rarity (toggleable).
- Localised into English, German, Spanish, French, Italian, Portuguese (Brazil), Russian, Japanese, Korean and Simplified Chinese.
