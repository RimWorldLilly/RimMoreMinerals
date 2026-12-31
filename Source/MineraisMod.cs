using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using Verse;

namespace MineraisEMeteoros
{
    public class MineraisModSettings : ModSettings
    {
        public float multiplicadorMinerio = 1.25f;
        public bool meteoroPeriodico = true;
        public float meteoroDiasMin = 15f;
        public float meteoroDiasMax = 30f;
        public bool soMeteoroDeMinerio = true;
        public bool formatoPorRaridade = true;
        public float chanceFormatoPrincipal = 0.90f;

        // User-configurable limits for numeric settings.
        public float maxOreDensityMultiplier = 11f;
        public float maxIndividualOreWeight = 1000000f;
        public float maxMeteorIntervalDays = 120f;
        public float minMainShapeChance = 0.34f;
        public int meteorRetryDelayTicks = 2500;

        // Only explicitly edited values are stored. Missing keys use the current
        // original ThingDef value, which also supports ores added by other mods.
        public Dictionary<string, float> oreWeights = new Dictionary<string, float>();
        private List<string> savedOreNames = new List<string>();
        private List<float> savedOreWeights = new List<float>();

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref multiplicadorMinerio, "multiplicadorMinerio", 1.25f);
            Scribe_Values.Look(ref meteoroPeriodico, "meteoroPeriodico", true);
            Scribe_Values.Look(ref meteoroDiasMin, "meteoroDiasMin", 15f);
            Scribe_Values.Look(ref meteoroDiasMax, "meteoroDiasMax", 30f);
            Scribe_Values.Look(ref soMeteoroDeMinerio, "soMeteoroDeMinerio", true);
            Scribe_Values.Look(ref formatoPorRaridade, "formatoPorRaridade", true);
            Scribe_Values.Look(ref chanceFormatoPrincipal, "chanceFormatoPrincipal", 0.90f);
            Scribe_Values.Look(ref maxOreDensityMultiplier, "maxOreDensityMultiplier", 11f);
            Scribe_Values.Look(ref maxIndividualOreWeight, "maxIndividualOreWeight", 1000000f);
            Scribe_Values.Look(ref maxMeteorIntervalDays, "maxMeteorIntervalDays", 120f);
            Scribe_Values.Look(ref minMainShapeChance, "minMainShapeChance", 0.34f);
            Scribe_Values.Look(ref meteorRetryDelayTicks, "meteorRetryDelayTicks", 2500);
            // Build the parallel lists before Scribe serializes them.
            if (Scribe.mode == LoadSaveMode.Saving)
            {
                savedOreNames = new List<string>(oreWeights.Keys);
                savedOreWeights = new List<float>();
                for (int i = 0; i < savedOreNames.Count; i++)
                    savedOreWeights.Add(oreWeights[savedOreNames[i]]);
            }

            Scribe_Collections.Look(ref savedOreNames, "oreWeightDefNames", LookMode.Value);
            Scribe_Collections.Look(ref savedOreWeights, "oreWeightValues", LookMode.Value);

            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                oreWeights.Clear();
                if (savedOreNames != null && savedOreWeights != null)
                {
                    int count = Mathf.Min(savedOreNames.Count, savedOreWeights.Count);
                    for (int i = 0; i < count; i++)
                    {
                        if (!string.IsNullOrEmpty(savedOreNames[i]))
                            oreWeights[savedOreNames[i]] = Mathf.Max(0f, savedOreWeights[i]);
                    }
                }
            }

            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                maxOreDensityMultiplier = Mathf.Clamp(maxOreDensityMultiplier, 1.01f, 1000f);
                maxIndividualOreWeight = Mathf.Clamp(maxIndividualOreWeight, 0.01f, 1000000000f);
                maxMeteorIntervalDays = Mathf.Clamp(maxMeteorIntervalDays, 1f, 5000f);
                minMainShapeChance = Mathf.Clamp01(minMainShapeChance);
                meteorRetryDelayTicks = Mathf.Clamp(meteorRetryDelayTicks, 1, 60000);

                multiplicadorMinerio = Mathf.Clamp(multiplicadorMinerio, 1f, maxOreDensityMultiplier);
                meteoroDiasMin = Mathf.Clamp(meteoroDiasMin, 1f, maxMeteorIntervalDays);
                meteoroDiasMax = Mathf.Clamp(meteoroDiasMax, meteoroDiasMin, maxMeteorIntervalDays);
                chanceFormatoPrincipal = Mathf.Clamp(chanceFormatoPrincipal, minMainShapeChance, 1f);

                oreWeights ??= new Dictionary<string, float>();
                foreach (string key in new List<string>(oreWeights.Keys))
                    oreWeights[key] = Mathf.Clamp(oreWeights[key], 0f, maxIndividualOreWeight);
            }
        }
    }

    public static class MineraisSettings
    {
        public static MineraisModSettings Get { get { return MineraisMod.Settings; } }
        public static float MultiplicadorMinerio { get { return Get != null ? Get.multiplicadorMinerio : 1.25f; } }
        public static bool MeteoroPeriodico { get { return Get == null || Get.meteoroPeriodico; } }
        public static float MeteoroDiasMin { get { return Get != null ? Get.meteoroDiasMin : 15f; } }
        public static float MeteoroDiasMax
        {
            get
            {
                float max = Get != null ? Get.meteoroDiasMax : 30f;
                return max < MeteoroDiasMin ? MeteoroDiasMin : max;
            }
        }
        public static bool SoMeteoroDeMinerio { get { return Get == null || Get.soMeteoroDeMinerio; } }
        public static bool FormatoPorRaridade { get { return Get == null || Get.formatoPorRaridade; } }
        public static float ChanceFormatoPrincipal { get { return Get != null ? Get.chanceFormatoPrincipal : 0.90f; } }
        public static int MeteorRetryDelayTicks { get { return Get != null ? Get.meteorRetryDelayTicks : 2500; } }
    }

    public class MineraisMod : Mod
    {
        public static MineraisModSettings Settings;
        private Vector2 settingsScrollPosition;
        private static readonly Dictionary<string, string> oreWeightBuffers = new Dictionary<string, string>();
        private string maxOreDensityBuffer = string.Empty;
        private string maxOreWeightBuffer = string.Empty;
        private string maxMeteorIntervalBuffer = string.Empty;
        private string minimumShapeChanceBuffer = string.Empty;
        private string meteorRetryDelayBuffer = string.Empty;

        public MineraisMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<MineraisModSettings>();
            maxOreDensityBuffer = Settings.maxOreDensityMultiplier.ToString("0.##", CultureInfo.InvariantCulture);
            maxOreWeightBuffer = Settings.maxIndividualOreWeight.ToString("0.########", CultureInfo.InvariantCulture);
            maxMeteorIntervalBuffer = Settings.maxMeteorIntervalDays.ToString("0.##", CultureInfo.InvariantCulture);
            minimumShapeChanceBuffer = Settings.minMainShapeChance.ToString("0.##", CultureInfo.InvariantCulture);
            meteorRetryDelayBuffer = Settings.meteorRetryDelayTicks.ToString(CultureInfo.InvariantCulture);
            // Capture original weights after RimWorld completes Def loading.
            LongEventHandler.ExecuteWhenFinished(OreWeightSettings.CaptureDefaults);
        }

        public override string SettingsCategory()
        {
            return "MEM_SettingsCategory".Translate();
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            OreWeightSettings.EnsureInitialized();
            float contentHeight = 900f + OreWeightSettings.OreDefs.Count * 30f;
            Rect viewRect = new Rect(0f, 0f, inRect.width - 18f, contentHeight);
            Widgets.BeginScrollView(inRect, ref settingsScrollPosition, viewRect, true);

            Listing_Standard list = new Listing_Standard();
            list.Begin(viewRect);
            list.Label("MEM_OreDensityLabel".Translate(
                ((Settings.multiplicadorMinerio - 1f) * 100f).ToString("F0")));
            list.Label("MEM_OreDensityDesc".Translate());
            DrawFloatInput(list, "MEM_MaxOreDensityMultiplier".Translate(),
                ref Settings.maxOreDensityMultiplier, ref maxOreDensityBuffer, 1.01f, 1000f);
            Settings.multiplicadorMinerio = list.Slider(
                Settings.multiplicadorMinerio, 1f, Settings.maxOreDensityMultiplier);
            Settings.multiplicadorMinerio = Mathf.Clamp(
                Settings.multiplicadorMinerio, 1f, Settings.maxOreDensityMultiplier);

            list.GapLine();
            list.Label("MEM_IndividualOreWeightsTitle".Translate());
            list.Label("MEM_IndividualOreWeightsDesc".Translate());
            DrawFloatInput(list, "MEM_MaxIndividualOreWeight".Translate(),
                ref Settings.maxIndividualOreWeight, ref maxOreWeightBuffer, 0.01f, 1000000000f);
            foreach (string defName in new List<string>(Settings.oreWeights.Keys))
            {
                if (Settings.oreWeights[defName] > Settings.maxIndividualOreWeight)
                {
                    Settings.oreWeights[defName] = Settings.maxIndividualOreWeight;
                    oreWeightBuffers.Remove(defName);
                }
            }
            Rect resetRect = list.GetRect(28f);
            if (Widgets.ButtonText(resetRect, "MEM_RestoreOreWeights".Translate()))
            {
                OreWeightSettings.RestoreDefaults();
                oreWeightBuffers.Clear();
            }

            List<ThingDef> defs = OreWeightSettings.OreDefs;
            if (defs.Count == 0)
                list.Label("MEM_NoMineableDefsFound".Translate());
            for (int i = 0; i < defs.Count; i++)
            {
                ThingDef def = defs[i];
                Rect row = list.GetRect(28f);
                Rect labelRect = new Rect(row.x, row.y, row.width * 0.62f, row.height);
                Rect fieldRect = new Rect(labelRect.xMax + 6f, row.y, row.width - labelRect.width - 6f, row.height);
                Widgets.Label(labelRect, def.LabelCap);
                string buffer;
                if (!oreWeightBuffers.TryGetValue(def.defName, out buffer))
                    buffer = OreWeightSettings.GetWeight(def.defName).ToString("0.########", CultureInfo.InvariantCulture);
                string edited = Widgets.TextField(fieldRect, buffer);
                if (edited != buffer)
                {
                    oreWeightBuffers[def.defName] = edited;
                    float parsed;
                    if (float.TryParse(edited, NumberStyles.Float, CultureInfo.InvariantCulture, out parsed)
                        && !float.IsNaN(parsed) && !float.IsInfinity(parsed))
                    {
                        Settings.oreWeights[def.defName] = Mathf.Clamp(parsed, 0f, Settings.maxIndividualOreWeight);
                    }
                }
            }

            list.GapLine();
            list.CheckboxLabeled("MEM_MeteoriteFixedInterval".Translate(),
                ref Settings.meteoroPeriodico, "MEM_MeteoriteFixedIntervalTip".Translate());
            if (Settings.meteoroPeriodico)
            {
                list.Label("MEM_MeteoriteIntervalLabel".Translate(
                    Settings.meteoroDiasMin.ToString("F0"), MineraisSettings.MeteoroDiasMax.ToString("F0")));
                list.Label("MEM_MeteoriteIntervalMin".Translate(Settings.meteoroDiasMin.ToString("F0")));
                DrawFloatInput(list, "MEM_MaxMeteorIntervalDays".Translate(),
                    ref Settings.maxMeteorIntervalDays, ref maxMeteorIntervalBuffer, 1f, 5000f);
                Settings.meteoroDiasMin = Mathf.Clamp(
                    Settings.meteoroDiasMin, 1f, Settings.maxMeteorIntervalDays);
                Settings.meteoroDiasMax = Mathf.Clamp(
                    Settings.meteoroDiasMax, Settings.meteoroDiasMin, Settings.maxMeteorIntervalDays);
                Settings.meteoroDiasMin = Mathf.Round(list.Slider(
                    Settings.meteoroDiasMin, 1f, Settings.maxMeteorIntervalDays));
                list.Label("MEM_MeteoriteIntervalMax".Translate(Settings.meteoroDiasMax.ToString("F0")));
                Settings.meteoroDiasMin = Mathf.Clamp(Settings.meteoroDiasMin, 1f, Settings.maxMeteorIntervalDays);
                Settings.meteoroDiasMax = Mathf.Round(list.Slider(
                    Settings.meteoroDiasMax, Settings.meteoroDiasMin, Settings.maxMeteorIntervalDays));
                Settings.meteoroDiasMax = Mathf.Clamp(
                    Settings.meteoroDiasMax, Settings.meteoroDiasMin, Settings.maxMeteorIntervalDays);
                list.Label("MEM_MeteoriteIntervalNote".Translate());
            }

            list.GapLine();
            list.CheckboxLabeled("MEM_MeteoriteAlwaysOre".Translate(),
                ref Settings.soMeteoroDeMinerio, "MEM_MeteoriteAlwaysOreTip".Translate());
            list.CheckboxLabeled("MEM_MeteoriteShapeByRarity".Translate(),
                ref Settings.formatoPorRaridade, "MEM_MeteoriteShapeByRarityTip".Translate());
            if (Settings.formatoPorRaridade)
            {
                list.Label("MEM_MeteoriteMainShapeChance".Translate(
                    (Settings.chanceFormatoPrincipal * 100f).ToString("F0"),
                    ((1f - Settings.chanceFormatoPrincipal) * 100f).ToString("F0")));
                DrawFloatInput(list, "MEM_MinMainShapeChance".Translate(),
                    ref Settings.minMainShapeChance, ref minimumShapeChanceBuffer, 0f, 1f);
                Settings.chanceFormatoPrincipal = list.Slider(
                    Settings.chanceFormatoPrincipal, Settings.minMainShapeChance, 1f);
                Settings.chanceFormatoPrincipal = Mathf.Clamp(
                    Settings.chanceFormatoPrincipal, Settings.minMainShapeChance, 1f);
            }

            list.GapLine();
            DrawIntInput(list, "MEM_MeteorRetryDelayTicks".Translate(),
                ref Settings.meteorRetryDelayTicks, ref meteorRetryDelayBuffer, 1, 60000);

            list.GapLine();
            if (list.ButtonText("MEM_RestoreDefaults".Translate()))
            {
                Settings.multiplicadorMinerio = 1.25f;
                Settings.meteoroPeriodico = true;
                Settings.meteoroDiasMin = 15f;
                Settings.meteoroDiasMax = 30f;
                Settings.soMeteoroDeMinerio = true;
                Settings.formatoPorRaridade = true;
                Settings.chanceFormatoPrincipal = 0.90f;
                Settings.maxOreDensityMultiplier = 11f;
                Settings.maxIndividualOreWeight = 1000000f;
                Settings.maxMeteorIntervalDays = 120f;
                Settings.minMainShapeChance = 0.34f;
                Settings.meteorRetryDelayTicks = 2500;
                maxOreDensityBuffer = "11";
                maxOreWeightBuffer = "1000000";
                maxMeteorIntervalBuffer = "120";
                minimumShapeChanceBuffer = "0.34";
                meteorRetryDelayBuffer = "2500";
                OreWeightSettings.RestoreDefaults();
                oreWeightBuffers.Clear();
            }

            list.End();
            Widgets.EndScrollView();
            base.DoSettingsWindowContents(inRect);
        }

        private static void DrawFloatInput(
            Listing_Standard list,
            string label,
            ref float value,
            ref string buffer,
            float minimum,
            float maximum)
        {
            list.Label(label + ": " + value.ToString("0.########", CultureInfo.InvariantCulture));
            Rect row = list.GetRect(28f);
            if (string.IsNullOrEmpty(buffer))
                buffer = value.ToString("0.########", CultureInfo.InvariantCulture);
            Widgets.TextFieldNumeric<float>(row, ref value, ref buffer, minimum, maximum);
            value = Mathf.Clamp(value, minimum, maximum);
        }

        private static void DrawIntInput(
            Listing_Standard list,
            string label,
            ref int value,
            ref string buffer,
            int minimum,
            int maximum)
        {
            list.Label(label + ": " + value.ToString(CultureInfo.InvariantCulture));
            Rect row = list.GetRect(28f);
            if (string.IsNullOrEmpty(buffer))
                buffer = value.ToString(CultureInfo.InvariantCulture);
            Widgets.TextFieldNumeric<int>(row, ref value, ref buffer, minimum, maximum);
            value = Mathf.Clamp(value, minimum, maximum);
        }

        public override void WriteSettings()
        {
            base.WriteSettings();
            MineraisStartup.AplicarModoDoMeteoro();
            if (Current.Game != null)
            {
                MeteoroAgendado agenda = Current.Game.GetComponent<MeteoroAgendado>();
                if (agenda != null) agenda.AjustarAoNovoIntervalo();
            }
        }
    }
}