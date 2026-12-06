using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace MineraisEMeteoros
{
    /// <summary>
    /// Per-ore weights used only by GenStep_ScatterLumpsMineable.
    /// The original ThingDef values are read after all Defs have loaded and are
    /// never modified, so meteorite selection and other mods keep their values.
    /// </summary>
    public static class OreWeightSettings
    {
        private static readonly Dictionary<string, float> OriginalWeights = new Dictionary<string, float>();
        private static List<ThingDef> oreDefs;

        public static List<ThingDef> OreDefs
        {
            get
            {
                EnsureInitialized();
                return oreDefs;
            }
        }

        public static void EnsureInitialized()
        {
            if (oreDefs != null) return;

            oreDefs = DefDatabase<ThingDef>.AllDefsListForReading
                .Where(d => d.building != null && d.building.isResourceRock && d.building.mineableThing != null)
                .OrderBy(d => d.label)
                .ThenBy(d => d.defName)
                .ToList();

            for (int i = 0; i < oreDefs.Count; i++)
            {
                ThingDef def = oreDefs[i];
                OriginalWeights[def.defName] = def.building.mineableScatterCommonality;
            }
        }

        public static float OriginalWeight(string defName)
        {
            EnsureInitialized();
            float value;
            return OriginalWeights.TryGetValue(defName, out value) ? value : 0f;
        }

        public static float GetWeight(string defName)
        {
            MineraisModSettings settings = MineraisMod.Settings;
            if (settings != null)
            {
                float value;
                if (settings.oreWeights.TryGetValue(defName, out value))
                    return value;
            }
            return OriginalWeight(defName);
        }

        public static void RestoreDefaults()
        {
            if (MineraisMod.Settings != null)
                MineraisMod.Settings.oreWeights.Clear();
        }

        public static void CaptureDefaults()
        {
            EnsureInitialized();
            if (MineraisMod.Settings == null) return;

            // Existing saved values are retained. Newly installed ore Defs simply
            // fall back to their current original Def value until edited.
        }
    }
}