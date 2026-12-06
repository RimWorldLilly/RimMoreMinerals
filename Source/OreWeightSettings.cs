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
            // Mod constructors may run before DefDatabase has finished loading.
            // Never cache an empty result; retry from startup/settings UI.
            if (allDefs == null || allDefs.Count == 0) return;

            List<ThingDef> found = allDefs
                .Where(d => d.building != null && d.building.mineableThing != null)
                .OrderBy(d => d.label)
                .ThenBy(d => d.defName)
                .ToList();
            if (found.Count == 0) return;

            oreDefs = found;
            for (int i = 0; i < oreDefs.Count; i++)
                OriginalWeights[oreDefs[i].defName] = oreDefs[i].building.mineableScatterCommonality;

            Log.Message("[RimMoreMinerals] Loaded " + oreDefs.Count + " mineable ore/resource definitions for individual weight settings.");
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
                if (settings.oreWeights.TryGetValue(defName, out value)) return value;
            }
            return OriginalWeight(defName);
        }

        public static void RestoreDefaults()
        {
            if (MineraisMod.Settings != null) MineraisMod.Settings.oreWeights.Clear();
        }

        public static void CaptureDefaults()
        {
            EnsureInitialized();
        }
    }
}