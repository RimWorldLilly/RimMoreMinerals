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
    }

    public class MineraisMod : Mod
    {
        public static MineraisModSettings Settings;
        private Vector2 settingsScrollPosition;
        private static readonly Dictionary<string, string> oreWeightBuffers = new Dictionary<string, string>();

        public MineraisMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<MineraisModSettings>();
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
            float contentHeight = 690f + OreWeightSettings.OreDefs.Count * 30f;
            Rect viewRect = new Rect(0f, 0f, inRect.width - 18f, contentHeight);
            Widgets.BeginScrollView(inRect, ref settingsScrollPosition, viewRect, true);

            Listing_Standard list = new Listing_Standard();
            list.Begin(viewRect);
            list.Label("MEM_OreDensityLabel".Translate(
                ((Settings.multiplicadorMinerio - 1f) * 100f).ToString("F0")));
            list.Label("MEM_OreDensityDesc".Translate());
            Settings.multiplicadorMinerio = list.Slider(Settings.multiplicadorMinerio, 1f, 11f);

            list.GapLine();
            list.Label("MEM_IndividualOreWeightsTitle".Translate());
            list.Label("MEM_IndividualOreWeightsDesc".Translate());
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
                        Settings.oreWeights[def.defName] = Mathf.Clamp(parsed, 0f, 1000000f);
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
                Settings.meteoroDiasMin = Mathf.Round(list.Slider(Settings.meteoroDiasMin, 1f, 120f));
                list.Label("MEM_MeteoriteIntervalMax".Translate(Settings.meteoroDiasMax.ToString("F0")));
                Settings.meteoroDiasMax = Mathf.Round(list.Slider(Settings.meteoroDiasMax, 1f, 120f));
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
                Settings.chanceFormatoPrincipal = list.Slider(Settings.chanceFormatoPrincipal, 0.34f, 1f);
            }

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
                OreWeightSettings.RestoreDefaults();
                oreWeightBuffers.Clear();
            }

            list.End();
            Widgets.EndScrollView();
            base.DoSettingsWindowContents(inRect);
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