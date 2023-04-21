using static War3Api.Common;
using System.Collections.Generic;

namespace War3Map.Template.Source
{
    class UnitLifetimeHandler : TriggerCollection
    {
        static public bool DebugLogs = false;
        static public bool RegisterUnitsEnabled = false; //Initially false so autocast target wont be registered

        public UnitLifetimeHandler()
        {
            var trgEnter = CreateTrigger();
            var trgDie = CreateTrigger();
            foreach (var p in PlayerInfo.Players)
            {
                TriggerRegisterPlayerUnitEvent(trgDie, p.BlzPlayer, EVENT_PLAYER_UNIT_DEATH, null);
            }
            TriggerRegisterEnterRegion(trgEnter, General.WholeMap, null);

            TriggerAddAction(trgEnter, UnitEntersMap);
            TriggerAddAction(trgDie, UnitDies);
        }

        public void UnitEntersMap()
        {
            if (RegisterUnitsEnabled)
            {
                unit u = GetEnteringUnit();
                if (General.IsUnitMissleOrDummy(u))
                {
                    return;
                }
                if (u == null)
                {
                    General.Error("UnitEntersMap: Unit was null");
                }
                else
                {
                    UnitInfo.RegisterNewUnit(u);
                }
            }
        }

        public void UnitDies()
        {
            if (RegisterUnitsEnabled)
            {
                //General.MsgAll("");
                unit u = GetDyingUnit();
                if (!General.IsUnitMissleOrDummy(u))
                {
                    unit uKiller = GetKillingUnit();
                    UnitInfo.RegisterUnitDied(u, uKiller);
                }
                else if (GetUnitTypeId(u) == ID.AncientWondersWisp)
                {
                    Explosion.Spawn(u, 200f, GetUnitX(u), GetUnitY(u), 350f, effectModel1: Models.WispExplode);
                }
            }
        }
    }
}
