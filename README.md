# RimMoreMinerals

An **easy-mode** quality-of-life mod for **RimWorld 1.6** that hands the player
more ore, in two independent ways — without rebalancing the ratio between ores
or touching the game's terrain scaling.

It adds no items, buildings or research and does not redeclare any of the
game's defs, so it stays compatible with mods that change rocks, ores or
events. Everything is adjustable in **Options → Mod settings → RimMoreMinerals**.

## Map generation — new saves only

| Feature | Effect | Default |
|---|---|---|
| **More ore on the map** | The ore deposits placed while a map is generated are made more numerous. The ratio between ores and the per-terrain variation stay as the game intends — only the amount goes up. | +25% (adjustable to +200%) |

This changes only maps **generated after the mod is enabled**. A map that
already exists in your save is not affected.

## Meteorite system — works on any save

| Feature | Effect | Default |
|---|---|---|
| **Fixed interval** | The meteorite impact is removed from the storyteller's miscellaneous-event pool — where making it more frequent only made every other event rarer — and falls on its own clock. | every 15–30 days |
| **Always ore** | In vanilla, 40% of meteorites are a lump of plain stone. Here every meteorite carries ore, drawn with the game's own relative frequencies (steel common, plasteel rare). | on |
| **Shape by rarity** | Instead of 8–20 irregular blocks, the meteorite lands in one of three shapes: a 5-block cross (uranium, plasteel, gold), a 3×3 block (compacted machinery, silver, jade), or a 13-block star (steel). | on, 90% |

These take effect **immediately**, including in an ongoing game. Each option can
be turned off independently.

## Compatibility

- **RimWorld 1.6**, single-player.
- Requires **[Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077)**.
- All four DLCs supported but not required.
- Safe to add to, or remove from, an ongoing save (no custom defs or things are
  left behind).
- Works alongside mods that add their own ores: modded ores are picked up by the
  meteorite roll automatically, weighted by their scatter commonality.

## Languages

English, German, Spanish, French, Italian, Portuguese (Brazil), Russian,
Japanese, Korean and Simplified Chinese. The base language is English.

## How it works

The mod is code only — no XML defs. It uses Harmony to postfix three vanilla
methods and adds one `GameComponent` as the meteorite timer:

- `GenStep_RocksFromGrid.GetResourceBlotchesPer10KCellsForMap` — multiplies the
  ore blotch count, keeping terrain scaling and "no minerals" maps intact.
- `ThingSetMaker_Meteorite.FindRandomMineableDef` — swaps a plain-stone
  meteorite for ore, weighted by `mineableScatterCommonality`.
- `ThingSetMaker_Meteorite.Generate` — sets the block count that decides the
  shape; the game's own radial placement does the rest.
- `MineraisStartup` zeroes the `MeteoriteImpact` `baseChance` so the event
  leaves the Misc pool; `MeteoroAgendado` (a `GameComponent`) fires the vanilla
  incident on the configured interval.

Full source is in [`Source/`](Source/). The internal package id remains
`Antonio.MineraisEMeteoros` (the project's original name) so existing configs
keep working.

## Building from source

Requires a C# compiler (e.g. the Roslyn compiler from Visual Studio Build Tools)
and a RimWorld 1.6 install for the reference assemblies. Compile `Source/*.cs`
against `RimWorldWin64_Data/Managed/*.dll` and `0Harmony.dll`, output to
`Assemblies/MineraisEMeteoros.dll`.

## License

[MIT](LICENSE). Translations and pull requests welcome.
