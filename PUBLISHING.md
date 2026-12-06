# Publishing checklist

This file is for the author. It is not needed by players and can be left out of
the Steam upload (it does no harm if included).

The in-game / Workshop name is **RimMoreMinerals**. The internal `packageId`
stays `Antonio.MineraisEMeteoros` (the project's original name) and must not
change once published.

## 1. Folder contents

A publishable RimWorld mod folder needs:

```
RimMoreMinerals/
├── About/
│   ├── About.xml            (done)
│   └── Preview.png          (ADD THIS — see below)
├── Assemblies/
│   └── MineraisEMeteoros.dll (done, built against RimWorld 1.6)
├── Languages/               (done — 10 languages)
├── Source/                  (optional to ship; fine to keep, it is MIT)
├── LICENSE                  (done)
├── README.md               (done)
└── CHANGELOG.md             (done)
```

### Preview.png (required for a good Workshop page)

- Put it at `About/Preview.png`.
- Steam limit: **1 MB max**, PNG or JPG. Recommended size **640×360** or larger
  with a 16:9-ish ratio; it is shown as the mod's thumbnail and header image.
- Keep it clean: mod title, maybe a meteorite / ore motif. No RimWorld
  screenshots that contain other mods' UI if you want to avoid confusion.
- No in-game assets are required; a simple text-on-background image is fine.

## 2. Steam Workshop upload

RimWorld has a built-in uploader — there is no separate SteamCmd step.

1. The mod folder must be inside `RimWorld/Mods/` (in the monorepo the
   `scripts/deploy.ps1` junction points at `mods/MineraisEMeteoros/`, the dev
   copy; for the public upload, copy this `RimMoreMinerals/` folder into
   `RimWorld/Mods/` instead).
2. Launch RimWorld, enable the mod, restart.
3. Main menu → **Mods** → select *RimMoreMinerals* → **Upload to Steam
   Workshop** (bottom bar).
4. First upload creates the Workshop item and writes `About/PublishedFileId.txt`
   into the folder.
   - **Keep that file locally.** Every later upload reads it to update the same
     item instead of creating a duplicate.
   - It is `.gitignore`d on purpose: it is tied to your Steam account, and a
     cloner should not push to your item.
5. On the Workshop page (browser), fill in:
   - **Description** — Steam does not read `About.xml`. Paste the text from
     `About.xml`'s `<description>` (Steam BBCode supported: `[b]`, `[list]`,
     `[h1]`).
   - **Tags** — `Mod`, `1.6`, and pick `Quality of life` / `Balance`.
   - **Visibility** — Public when ready.
6. Subsequent updates: repeat step 3; bump `CHANGELOG.md` and add a Steam change
   note.

## 3. GitHub repo

```bash
cd RimMoreMinerals
git init
git add .
git commit -m "RimMoreMinerals 1.0.0"
git branch -M main
git remote add origin https://github.com/<you>/RimMoreMinerals.git
git push -u origin main
git tag v1.0.0 && git push --tags
```

- Add a GitHub **Release** for `v1.0.0` with a zip of the folder, so non-Steam
  users (and the RimWorld forum thread, if you make one) have a direct download.
- The repo `README.md` is already player-facing; GitHub will show it on the
  landing page.
- Optional: a `.github/workflows/` build check that compiles `Source/` — not
  required, the DLL is committed.

## 4. When RimWorld 1.7 ships

- Rebuild `Assemblies/MineraisEMeteoros.dll` against the new game DLLs.
- Add `<li>1.7</li>` to `About.xml` `<supportedVersions>`.
- Re-check the three patched vanilla methods still exist with the same
  signatures (see `README.md` → *How it works*).
- If 1.6 and 1.7 need different XML/DLLs, add `LoadFolders.xml`. Not needed now.
