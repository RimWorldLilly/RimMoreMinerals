# Publishing checklist

Author-facing checklist for preparing the **RimMoreMinerals** folder for a public release.

The published PackageId is `Antonio.MineraisEMeteoros`. Do not change it: existing mod settings and saves depend on this identity.

## 1. Files to verify before upload

- `About/About.xml`: correct name, PackageId, version, supported game versions, Harmony dependency and player-facing description.
- `Assemblies/MineraisEMeteoros.dll`: rebuild from the current source for the target RimWorld version before publishing. Do not assume a previously committed DLL contains the latest code.
- `Languages/`: all 10 language files contain the same setting keys.
- `README.md`, `CHANGELOG.txt`, `CHANGELOG.md`: reflect the release being uploaded.
- `LICENSE`: MIT license.
- `About/Preview.png`: recommended Workshop preview image.

### Preview.png

- Place at `About/Preview.png`.
- Steam limit: 1 MB; PNG or JPG. Recommended 640×360 or larger with a 16:9 ratio.
- Use a clear title and ore/meteorite theme. Avoid screenshots cluttered with unrelated mod UI.

## 2. Build and test

1. Build from the mod root using `Build.bat`.
2. Confirm that the source project targets the intended game version and uses the current game-root `Assembly-CSharp.dll`, `UnityStubs.dll` and Harmony 3.0 reference.
3. Test the mod with a clean set of settings and with an existing settings file.
4. Open Options → Mod settings → RimMoreMinerals. Confirm that the top density slider displays +25% by default and ranges up to +1000%.
5. Confirm that the individual mineable list loads, values match the active Defs, edits persist after restart, and restoring weights returns to the original values.
6. Generate a new map and verify both the total number of ore-lump placements and the distribution of mineable resources. Existing maps are not changed.
7. Verify meteorite interval, ore-only option and shape option independently. Individual map ore weights must not affect meteorite ore selection.
8. Test the actual game versions being advertised in About.xml. Metadata support alone is not proof of a successful build or runtime test.

## 3. Steam Workshop upload

RimWorld has a built-in uploader.

1. Put the publish folder under `RimWorld/Mods/RimMoreMinerals`.
2. Launch RimWorld and enable the mod.
3. Main menu → Mods → select **RimMoreMinerals** → **Upload to Steam Workshop**.
4. On first upload, keep the generated `About/PublishedFileId.txt` locally so later uploads update the same Workshop item.
5. Update the Workshop description from the current `About.xml` `<description>` text. Steam does not automatically read that field.
6. Check the game-version and Quality of Life tags against the versions actually built and tested.
7. Add the matching release notes from `CHANGELOG.txt`.

## 4. Release maintenance

- Update `About.xml` version, `CHANGELOG.txt`, `CHANGELOG.md`, README and translations together when relevant.
- Rebuild the DLL after source changes; never describe an old binary as containing the current source.
- Keep PackageId and existing Scribe setting keys stable.
- Before adding or retaining a game version in the public metadata, check the Harmony patch targets and perform a game launch/map-generation test for that version.
