using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace MineraisEMeteoros
{
    // The meteorite's own clock.
    //
    // In vanilla the meteorite impact is just one of the ~21 events in the
    // "Misc" category: the storyteller fires one Misc event roughly every 4.8
    // days and picks which one by each event's baseChance. Making the meteorite
    // more frequent there necessarily makes every other Misc event rarer -- it
    // does not gain a turn, it steals one.
    //
    // Here the meteorite is taken out of that pool (MineraisStartup zeroes its
    // baseChance) and given its own timer, which competes with nothing. The
    // other Misc events go back to the game's original frequency.
    //
    // GameComponent (not MapComponent) because the interval belongs to the
    // GAME, not to each map: with two colonies open the player still gets one
    // meteorite per cycle, rolling which colony it hits -- not one per colony.
    // The game instantiates every GameComponent subclass in the loaded
    // assemblies on its own, so this needs no Def.
    public class MeteoroAgendado : GameComponent
    {
        // -1 = not scheduled yet (new game, or a save from an earlier version
        // of the mod). The first FinalizeInit resolves it.
        private int ticksAteProximo = -1;

        // When the cycle is due but the meteorite cannot fall right now (no
        // colony map loaded, event refused by the game itself), retry in one
        // in-game hour instead of burning the whole cycle.
        private const int TicksDeNovaTentativa = 2500;

        public MeteoroAgendado(Game game)
        {
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref ticksAteProximo, "ticksAteProximoMeteoro", -1);
        }

        public override void FinalizeInit()
        {
            base.FinalizeInit();
            if (ticksAteProximo < 0) Reagendar();
        }

        public override void GameComponentTick()
        {
            if (!MineraisSettings.MeteoroPeriodico) return;

            if (ticksAteProximo < 0)
            {
                Reagendar();
                return;
            }

            ticksAteProximo--;
            if (ticksAteProximo > 0) return;

            if (Disparar()) Reagendar();
            else ticksAteProximo = TicksDeNovaTentativa;
        }

        // Called when the player closes the settings window. Without this,
        // shortening the interval mid-game would have no effect until the
        // already-scheduled meteorite fell (which could be over 100 days away).
        public void AjustarAoNovoIntervalo()
        {
            int teto = EmTicks(MineraisSettings.MeteoroDiasMax);
            if (ticksAteProximo > teto) ticksAteProximo = teto;
        }

        private void Reagendar()
        {
            float dias = Rand.Range(MineraisSettings.MeteoroDiasMin, MineraisSettings.MeteoroDiasMax);
            ticksAteProximo = Mathf.Max(1, EmTicks(dias));
        }

        private static int EmTicks(float dias)
        {
            return Mathf.RoundToInt(dias * GenDate.TicksPerDay);
        }

        // Runs the vanilla incident as if the storyteller had rolled it: same
        // parms, same worker, same letter. Nothing about the meteorite itself
        // is reimplemented here -- only WHEN it happens.
        private static bool Disparar()
        {
            IncidentDef meteoro = DefDatabase<IncidentDef>.GetNamedSilentFail("MeteoriteImpact");
            if (meteoro == null) return false;

            List<Map> mapas = Find.Maps;
            if (mapas == null) return false;

            List<Map> candidatos = new List<Map>();
            for (int i = 0; i < mapas.Count; i++)
            {
                if (mapas[i].IsPlayerHome) candidatos.Add(mapas[i]);
            }
            if (candidatos.Count == 0) return false;

            Map alvo = candidatos.RandomElement();
            IncidentParms parms = StorytellerUtility.DefaultParmsNow(meteoro.category, alvo);
            if (!meteoro.Worker.CanFireNow(parms)) return false;

            return meteoro.Worker.TryExecute(parms);
        }
    }
}
