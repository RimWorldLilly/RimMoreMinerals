using UnityEngine;
using Verse;

namespace MineraisEMeteoros
{
    public class MineraisModSettings : ModSettings
    {
        // 1.25 = +25% ore blotches during map generation.
        public float multiplicadorMinerio = 1.25f;

        // When true, the meteorite leaves the storyteller's "Misc" event pool
        // (baseChance = 0) and falls on its own fixed interval. When false, it
        // goes back to the vanilla baseChance and competes like any other event.
        public bool meteoroPeriodico = true;

        // Interval, in game days, between one impact and the next. Rolled
        // uniformly in this range for each meteorite.
        public float meteoroDiasMin = 15f;
        public float meteoroDiasMax = 30f;

        // Every meteorite carries ore; none arrives as a lump of plain stone.
        public bool soMeteoroDeMinerio = true;

        // When true, the meteorite size stops being 8-20 random blocks and
        // becomes one of three fixed shapes (cross 5 / 3x3 9 / star 13), chosen
        // by the rarity of the rolled ore.
        public bool formatoPorRaridade = true;

        // Chance for the "matching" shape of that ore to be used. The remainder
        // is split evenly between the other two shapes (0.90 -> 90/5/5).
        public float chanceFormatoPrincipal = 0.90f;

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
        }
    }

    // Static access to the settings. Centralises the null check so the patches
    // do not need to know whether the Mod has been instantiated yet (a patch can
    // run before that on a load error).
    public static class MineraisSettings
    {
        public static MineraisModSettings Get
        {
            get { return MineraisMod.Settings; }
        }

        public static float MultiplicadorMinerio
        {
            get { return Get != null ? Get.multiplicadorMinerio : 1.25f; }
        }

        public static bool MeteoroPeriodico
        {
            get { return Get == null || Get.meteoroPeriodico; }
        }

        public static float MeteoroDiasMin
        {
            get { return Get != null ? Get.meteoroDiasMin : 15f; }
        }

        // Never returns a maximum below the minimum -- the two sliders are
        // independent and the player can cross one over the other.
        public static float MeteoroDiasMax
        {
            get
            {
                float max = Get != null ? Get.meteoroDiasMax : 30f;
                float min = MeteoroDiasMin;
                return max < min ? min : max;
            }
        }

        public static bool SoMeteoroDeMinerio
        {
            get { return Get == null || Get.soMeteoroDeMinerio; }
        }

        public static bool FormatoPorRaridade
        {
            get { return Get == null || Get.formatoPorRaridade; }
        }

        public static float ChanceFormatoPrincipal
        {
            get { return Get != null ? Get.chanceFormatoPrincipal : 0.90f; }
        }
    }

    public class MineraisMod : Mod
    {
        public static MineraisModSettings Settings;

        public MineraisMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<MineraisModSettings>();
        }

        public override string SettingsCategory()
        {
            return "MEM_SettingsCategory".Translate();
        }

        // Every string in this window comes from Languages/<lang>/Keyed. The
        // mod's base language is English; the other languages are translation
        // layers, never a literal string here.
        public override void DoSettingsWindowContents(Rect inRect)
        {
            Listing_Standard list = new Listing_Standard();
            list.Begin(inRect);

            list.Label("MEM_OreDensityLabel".Translate(
                ((Settings.multiplicadorMinerio - 1f) * 100f).ToString("F0")));
            list.Label("MEM_OreDensityDesc".Translate());
            // 11x total generation = 1000% more ore than the vanilla baseline.
            Settings.multiplicadorMinerio = list.Slider(Settings.multiplicadorMinerio, 1f, 11f);

            list.GapLine();

            list.CheckboxLabeled("MEM_MeteoriteFixedInterval".Translate(),
                ref Settings.meteoroPeriodico,
                "MEM_MeteoriteFixedIntervalTip".Translate());

            if (Settings.meteoroPeriodico)
            {
                list.Label("MEM_MeteoriteIntervalLabel".Translate(
                    Settings.meteoroDiasMin.ToString("F0"),
                    MineraisSettings.MeteoroDiasMax.ToString("F0")));

                list.Label("MEM_MeteoriteIntervalMin".Translate(Settings.meteoroDiasMin.ToString("F0")));
                Settings.meteoroDiasMin = Mathf.Round(list.Slider(Settings.meteoroDiasMin, 1f, 120f));

                list.Label("MEM_MeteoriteIntervalMax".Translate(Settings.meteoroDiasMax.ToString("F0")));
                Settings.meteoroDiasMax = Mathf.Round(list.Slider(Settings.meteoroDiasMax, 1f, 120f));

                list.Label("MEM_MeteoriteIntervalNote".Translate());
            }

            list.GapLine();

            list.CheckboxLabeled("MEM_MeteoriteAlwaysOre".Translate(),
                ref Settings.soMeteoroDeMinerio,
                "MEM_MeteoriteAlwaysOreTip".Translate());

            list.CheckboxLabeled("MEM_MeteoriteShapeByRarity".Translate(),
                ref Settings.formatoPorRaridade,
                "MEM_MeteoriteShapeByRarityTip".Translate());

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
            }

            list.End();
            base.DoSettingsWindowContents(inRect);
        }

        // Called when the settings window closes. The meteorite baseChance is a
        // Def field (not read from the setting at runtime), so it has to be
        // reapplied here -- otherwise the checkbox would only take effect on the
        // next boot. The meteorite clock is also re-adjusted, in case the player
        // shortened the interval with a long countdown already running.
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
