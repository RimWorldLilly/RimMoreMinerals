using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace MineraisEMeteoros
{
    // Runs after every Def has loaded (the [StaticConstructorOnStartup]
    // contract), which is why it is safe to edit the IncidentDef here.
    [StaticConstructorOnStartup]
    public static class MineraisStartup
    {
        private static IncidentDef meteoro;

        // Captured once so that turning the periodic mode off restores the
        // exact game value instead of a guessed number.
        private static float baseChanceOriginal;
        private static float baseChanceRoyaltyOriginal;

        static MineraisStartup()
        {
            Harmony harmony = new Harmony("antonio.mineraisemeteoros");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
            AplicarModoDoMeteoro();
        }

        // The meteorite event lives in the storyteller's "Misc" category, which
        // fires one event roughly every 4.8 days and picks which of the ~21 Misc
        // events by each one's baseChance. Changing baseChance therefore never
        // creates new events, it only redistributes the same slice -- a more
        // frequent meteorite means every other Misc event becomes rarer.
        //
        // So the periodic mode zeroes baseChance (weight 0 is never picked by
        // TryRandomElementByWeight) and hands the meteorite to the MeteoroAgendado
        // clock, which competes with nothing.
        public static void AplicarModoDoMeteoro()
        {
            if (meteoro == null)
            {
                meteoro = DefDatabase<IncidentDef>.GetNamedSilentFail("MeteoriteImpact");
                if (meteoro == null)
                {
                    Log.Warning("[MineraisEMeteoros] IncidentDef MeteoriteImpact not found; "
                                + "meteorite frequency was not changed.");
                    return;
                }
                baseChanceOriginal = meteoro.baseChance;
                baseChanceRoyaltyOriginal = meteoro.baseChanceWithRoyalty;
            }

            bool periodico = MineraisSettings.MeteoroPeriodico;
            meteoro.baseChance = periodico ? 0f : baseChanceOriginal;

            // baseChanceWithRoyalty is a separate field, consulted only with
            // Royalty active, and defaults to -1 ("not declared") when the Def
            // does not set it -- which is the case for vanilla MeteoriteImpact.
            // Zeroing the -1 would turn it into a valid value and change which
            // field the game reads, so it is only touched when it was actually
            // declared (by another mod).
            if (baseChanceRoyaltyOriginal >= 0f)
            {
                meteoro.baseChanceWithRoyalty = periodico ? 0f : baseChanceRoyaltyOriginal;
            }
        }
    }

    // RimWorld.GenStep_RocksFromGrid.GetResourceBlotchesPer10KCellsForMap(Map) -> float
    //
    // This is the single place the ore blotch count for a map comes from.
    // GenStep_RocksFromGrid calls this method, feeds the result into the
    // countPer10kCellsRange of a GenStep_ScatterLumpsMineable and runs it. The
    // base values are per terrain: flat 4, hills 8, large hills 11, mountainous
    // 15, impassable 16 (10 when the terrain is undefined).
    //
    // Patching here rather than the genstep preserves, for free, the terrain
    // scaling, the maxMineableValue ("no minerals" maps) and any override a
    // GenStepDef may declare -- all applied after this return.
    [HarmonyPatch(typeof(GenStep_RocksFromGrid), "GetResourceBlotchesPer10KCellsForMap")]
    public static class Patch_QuantidadeDeMinerio
    {
        [HarmonyPostfix]
        public static void Postfix(ref float __result)
        {
            __result *= MineraisSettings.MultiplicadorMinerio;
        }
    }

    // RimWorld.ThingSetMaker_Meteorite.FindRandomMineableDef() -> ThingDef
    //
    // The vanilla roll, over the nonSmoothedMineables list (everything mineable,
    // not smoothed, without mineablePreventMeteorite), is:
    //   40%  -> !isResourceRock                       ... plain stone
    //   35%  -> ore with market value < 5             ... steel, silver
    //   25%  -> ore with market value >= 5            ... gold, plasteel, uranium, jade, components
    // This postfix only acts on the first case: if stone came up, swap it for ore.
    //
    // Why not use the vanilla mineablePreventMeteorite field on the stones (which
    // would be pure XML): the 40% branch would be left with an empty candidate
    // list, and RandomElement of an empty collection returns null with a
    // Log.Warning -- ThingMaker.MakeThing(null) right after would break the event.
    // The vanilla roll must keep having something to pick; the swap happens after it.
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

        // Rolls over the same list vanilla uses (already without smoothed stone
        // and already respecting mineablePreventMeteorite, DLCs included),
        // weighting by mineableScatterCommonality -- the same relative rarity the
        // game uses to scatter ore across a map. Steel stays common, plasteel
        // stays rare, with no custom table and without ignoring modded ores.
        private static ThingDef SortearMinerio()
        {
            List<ThingDef> pool = ThingSetMaker_Meteorite.nonSmoothedMineables;
            if (pool == null) return null;

            List<ThingDef> minerios = new List<ThingDef>();
            for (int i = 0; i < pool.Count; i++)
            {
                ThingDef d = pool[i];
                if (d.building != null && d.building.isResourceRock && d.building.mineableThing != null)
                {
                    minerios.Add(d);
                }
            }

            if (minerios.Count == 0) return null;

            // Weight floor: modded ore that does not declare a commonality (0)
            // would enter with weight zero and never come up -- or, if all were
            // 0, the weighted roll would have nothing to choose.
            return minerios.RandomElementByWeight(
                d => Mathf.Max(d.building.mineableScatterCommonality, 0.01f));
        }
    }

    // RimWorld.ThingSetMaker_Meteorite.Generate(ThingSetMakerParams, List<Thing>)
    //
    // Vanilla fills the list with MineablesCountRange (= 8~20, read from the
    // static field) copies of the rolled ore. This postfix only changes that
    // number -- and the number alone is what defines the meteorite shape. Why:
    //
    // Skyfaller.SpawnThings() places each block with GenPlace.TryPlaceThing(...,
    // ThingPlaceMode.Near), which walks GenRadial.RadialPattern -- the list of
    // offsets ordered by distance from the centre -- and takes the first free
    // cell. The first 13 offsets of that list are, in order:
    //
    //   [0]          (0,0)                        -> centre
    //   [1..4]       (0,-1) (1,0) (0,1) (-1,0)    -> the 4 orthogonals, d = 1
    //   [5..8]       the 4 diagonals,             d = 1.41
    //   [9..12]      (0,2) (-2,0) (0,-2) (2,0)    -> +2 on each axis, d = 2
    //
    // So: 5 blocks = cross. 9 blocks = full 3x3. 13 blocks = 3x3 + 1 on each
    // axis (the "star"). There is no placement patch -- it is the game's own
    // radial fill, which has the advantage of degrading gracefully near a
    // mountain edge or map border instead of throwing.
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
            if (!MineraisSettings.FormatoPorRaridade) return;
            if (outThings == null || outThings.Count == 0) return;

            ThingDef minerio = outThings[0].def;
            int alvo = SortearTamanho(minerio);

            while (outThings.Count > alvo)
            {
                outThings.RemoveAt(outThings.Count - 1);
            }
            while (outThings.Count < alvo)
            {
                outThings.Add(ThingMaker.MakeThing(minerio));
            }
        }

        // 90% (adjustable) on the shape for that ore; the remainder split evenly
        // between the other two.
        private static int SortearTamanho(ThingDef minerio)
        {
            int principal = FormatoPrincipal(minerio);
            if (Rand.Value < MineraisSettings.ChanceFormatoPrincipal) return principal;

            List<int> outros = new List<int>();
            for (int i = 0; i < Formatos.Length; i++)
            {
                if (Formatos[i] != principal) outros.Add(Formatos[i]);
            }
            return outros.RandomElement();
        }

        // Requested grouping: the rarer the ore, the smaller the meteorite.
        //   cross (5)    -> uranium, plasteel, gold
        //   3x3 (9)      -> compacted machinery, silver, jade
        //   star (13)    -> steel
        //
        // The list is by defName because market value does not separate these
        // groups the way asked (industrial components are worth 32, more than
        // gold, and still "semi-rare" here). Modded ore not in the list falls
        // back to a value check -- and plain stone (when "always carry ore" is
        // off) comes in the largest shape, as the cheapest content of all.
        private static int FormatoPrincipal(ThingDef minerio)
        {
            switch (minerio.defName)
            {
                case "MineableUranium":
                case "MineablePlasteel":
                case "MineableGold":
                    return Cruz;
                case "MineableComponentsIndustrial":
                case "MineableSilver":
                case "MineableJade":
                    return Quadrado;
                case "MineableSteel":
                    return Estrela;
            }

            if (minerio.building == null || !minerio.building.isResourceRock
                || minerio.building.mineableThing == null)
            {
                return Estrela;
            }

            return minerio.building.mineableThing.BaseMarketValue >= 6f ? Cruz : Quadrado;
        }
    }
}
