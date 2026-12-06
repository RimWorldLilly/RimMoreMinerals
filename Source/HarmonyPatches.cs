using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace MineraisEMeteoros
{
    [StaticConstructorOnStartup]
    public static class MineraisStartup
    {
        private static IncidentDef meteoro;
        private static float baseChanceOriginal;
        private static float baseChanceRoyaltyOriginal;

        static MineraisStartup()
        {
            Harmony harmony = new Harmony("antonio.mineraisemeteoros");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
            OreWeightSettings.EnsureInitialized();
            AplicarModoDoMeteoro();
        }

        public static void AplicarModoDoMeteoro()
        {
            if (meteoro == null)
            {
                meteoro = DefDatabase<IncidentDef>.GetNamedSilentFail("MeteoriteImpact");
                if (meteoro == null)
                {
                    Log.Warning("[MineraisEMeteoros] IncidentDef MeteoriteImpact not found; meteorite frequency was not changed.");
                    return;
                }
                baseChanceOriginal = meteoro.baseChance;
                baseChanceRoyaltyOriginal = meteoro.baseChanceWithRoyalty;
            }

            bool periodico = MineraisSettings.MeteoroPeriodico;
            meteoro.baseChance = periodico ? 0f : baseChanceOriginal;
            if (baseChanceRoyaltyOriginal >= 0f)
                meteoro.baseChanceWithRoyalty = periodico ? 0f : baseChanceRoyaltyOriginal;
        }
    }

    [HarmonyPatch(typeof(GenStep_RocksFromGrid), "GetResourceBlotchesPer10KCellsForMap")]
    public static class Patch_QuantidadeDeMinerio
    {
        [HarmonyPostfix]
        public static void Postfix(ref float __result)
        {
            __result *= MineraisSettings.MultiplicadorMinerio;
        }
    }

    // Replaces only the ore candidate weight used by map lump generation.
    // Forced defs, maxValue filtering, and the game's full Def candidate pool
    // retain the original method's behavior. ThingDef fields are never changed.
    [HarmonyPatch(typeof(GenStep_ScatterLumpsMineable), "ChooseThingDef")]
    public static class Patch_PesoIndividualDosMinerios
    {
        [HarmonyPrefix]
        public static bool Prefix(GenStep_ScatterLumpsMineable __instance, ref ThingDef __result)
        {
            if (__instance.forcedDefToScatter != null)
            {
                __result = __instance.forcedDefToScatter;
                return false;
            }

            __result = DefDatabase<ThingDef>.AllDefs.RandomElementByWeightWithFallback(delegate(ThingDef d)
            {
                if (d.building == null) return 0f;
                if (d.building.mineableThing != null && d.building.mineableThing.BaseMarketValue > __instance.maxValue)
                    return 0f;

                float original = d.building.mineableScatterCommonality;
                // MineableThing identifies the actual mineable resource Def.
                // Do not require isResourceRock: some valid ore Defs (including
                // modded resources) do not set that auxiliary flag.
                if (d.building.mineableThing != null)
                    return OreWeightSettings.GetWeight(d.defName);
                return original;
            }, null);
            return false;
        }
    }

    [HarmonyPatch(typeof(ThingSetMaker_Meteorite), "FindRandomMineableDef")]
    public static class Patch_MeteoroSempreDeMinerio
    {
        [HarmonyPostfix]
        public static void Postfix(ref ThingDef __result)
        {
            if (!MineraisSettings.SoMeteoroDeMinerio) return;
            if (__result != null && __result.building != null && __result.building.isResourceRock) return;
            ThingDef minerio = SortearMinerio();
            if (minerio != null) __result = minerio;
        }

        private static ThingDef SortearMinerio()
        {
            List<ThingDef> pool = ThingSetMaker_Meteorite.nonSmoothedMineables;
            if (pool == null) return null;
            List<ThingDef> minerios = new List<ThingDef>();
            for (int i = 0; i < pool.Count; i++)
            {
                ThingDef d = pool[i];
                if (d.building != null && d.building.isResourceRock && d.building.mineableThing != null)
                    minerios.Add(d);
            }
            if (minerios.Count == 0) return null;
            return minerios.RandomElementByWeight(d => Mathf.Max(d.building.mineableScatterCommonality, 0.01f));
        }
    }

    [HarmonyPatch(typeof(ThingSetMaker_Meteorite), "Generate",
        new Type[] { typeof(ThingSetMakerParams), typeof(List<Thing>) })]
    public static class Patch_FormatoDoMeteoro
    {
        public const int Cruz = 5;
        public const int Quadrado = 9;
        public const int Estrela = 13;
        private static readonly int[] Formatos = { Cruz, Quadrado, Estrela };

        [HarmonyPostfix]
        public static void Postfix(List<Thing> outThings)
        {
            if (!MineraisSettings.FormatoPorRaridade || outThings == null || outThings.Count == 0) return;
            ThingDef minerio = outThings[0].def;
            int alvo = SortearTamanho(minerio);
            while (outThings.Count > alvo) outThings.RemoveAt(outThings.Count - 1);
            while (outThings.Count < alvo) outThings.Add(ThingMaker.MakeThing(minerio));
        }

        private static int SortearTamanho(ThingDef minerio)
        {
            int principal = FormatoPrincipal(minerio);
            if (Rand.Value < MineraisSettings.ChanceFormatoPrincipal) return principal;
            List<int> outros = new List<int>();
            for (int i = 0; i < Formatos.Length; i++)
                if (Formatos[i] != principal) outros.Add(Formatos[i]);
            return outros.RandomElement();
        }

        private static int FormatoPrincipal(ThingDef minerio)
        {
            switch (minerio.defName)
            {
                case "MineableUranium":
                case "MineablePlasteel":
                case "MineableGold": return Cruz;
                case "MineableComponentsIndustrial":
                case "MineableSilver":
                case "MineableJade": return Quadrado;
                case "MineableSteel": return Estrela;
            }
            if (minerio.building == null || !minerio.building.isResourceRock || minerio.building.mineableThing == null)
                return Estrela;
            return minerio.building.mineableThing.BaseMarketValue >= 6f ? Cruz : Quadrado;
        }
    }
}