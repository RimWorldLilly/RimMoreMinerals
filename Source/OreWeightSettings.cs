using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace MineraisEMeteoros
{
    public static class OreWeightSettings
    {
        private static readonly Dictionary<string, float> OriginalWeights = new Dictionary<string, float>();
        private static List<ThingDef> oreDefs;

        public static List<ThingDef> OreDefs
        {
            get
            {
                EnsureInitialized();
                return oreDefs ?? new List<ThingDef>();
            }
        }

        public static void EnsureInitialized()
        {
            if (oreDefs != null) return;
            List<ThingDef> allDefs = DefDatabase<ThingDef>.AllDefsListForReading;
            if (allDefs == null || allDefs.Count == 0) return;

            // This is the exact mineable-def test used by vanilla's mining
            // resource debug listing: a BuildingProperties with mineableThing.
            List<ThingDef> found = allDefs
                .Where(d => d.building != null && d.building.mineableThing != null)
                .OrderBy(d => d.label)
                .ThenBy(d => d.defName)
                .ToList();

            // Do not cache an empty result; allow a later attempt after Def load.
            if (found.Count == 0) return;

            oreDefs = found;
            OriginalWeights.Clear();
            for (int i = 0; i < oreDefs.Count; i++)
                OriginalWeights[oreDefs[i].defName] = oreDefs[i].building.mineableScatterCommonality;

            Log.Message("[RimMoreMinerals] Loaded " + oreDefs.Count
                + " mineable resource definitions for individual weight settings.");
        }

        public static float OriginalWeight(string defName)
        {
            EnsureInitialized();
            float value;
            if (OriginalWeights.TryGetValue(defName, out value)) return value;

            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            return def != null && def.building != null
                ? def.building.mineableScatterCommonality
                : 0f;
        }

        public static float GetWeight(string defName)
        {
            return GetWeight(defName, OriginalWeight(defName));
        }

        // The generation patch passes the live vanilla field. If Def capture has
        // not completed, the original non-zero value is still used, not zero.
        public static float GetWeight(string defName, float vanillaWeight)
        {
            MineraisModSettings settings = MineraisMod.Settings;
            if (settings != null)
            {
                float value;
                if (settings.oreWeights.TryGetValue(defName, out value))
                    return value < 0f ? 0f : value;
            }
            return vanillaWeight;
        }

        public static void RestoreDefaults()
        {
            if (MineraisMod.Settings != null)
                MineraisMod.Settings.oreWeights.Clear();
        }

        public static void CaptureDefaults()
        {
            EnsureInitialized();
        }
    }
}