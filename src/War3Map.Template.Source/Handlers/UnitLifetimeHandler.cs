using static War3Api.Common;
using static War3Api.Blizzard;
using System.Collections.Generic;
using System;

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
                    int id = GetUnitTypeId(u);
                    if (id != ID4.bastionOfHellUnit)
                    {
                        UnitInfo.RegisterNewUnit(u);
                    }
                }
            }
        }

        public void UnitDies()
        {
            if (RegisterUnitsEnabled)
            {
                unit u = GetDyingUnit();
                if (GetUnitTypeId(u) == ID.AncientWondersWisp)
                {
                    Explosion.Spawn(u, 200f, GetUnitX(u), GetUnitY(u), 350f, effectModel1: Models.WispExplode);
                }
                else if (!General.IsUnitMissleOrDummy(u) && !IsUnitType(u, UNIT_TYPE_STRUCTURE))
                {
                    unit uKiller = GetKillingUnit();
                    UnitInfo.RegisterUnitDied(u, uKiller);

                    int bountyBase = BlzGetUnitIntegerField(u, UNIT_IF_GOLD_BOUNTY_AWARDED_BASE);
                    int dice = BlzGetUnitIntegerField(u, UNIT_IF_GOLD_BOUNTY_AWARDED_NUMBER_OF_DICE);
                    int sides = BlzGetUnitIntegerField(u, UNIT_IF_GOLD_BOUNTY_AWARDED_SIDES_PER_DIE);
                    int bounty = bountyBase + dice * sides;

                    int taxedBounty = Round.CalculateReverseBountyTax(bounty);
                    int adjustment = -1 * (bounty - taxedBounty);
                    player blzp = GetOwningPlayer(uKiller);
                    if (GetUnitTypeId(u) != ID.lordBurizaHarpoonist && adjustment != 0)
                    {
                        //General.MsgAll("Unit has died: " + bounty + " : " + adjustment);
                        AdjustPlayerStateBJ(adjustment, blzp, PLAYER_STATE_RESOURCE_GOLD);
                    }
                    //PlayerInfo p = PlayerInfo.FromBlzPlayer(blzp);
                    //int taxToPayInt = 1;
                    //General.Debug("tax paid: |cffffcc00" + taxToPayInt + "|r on income of |cffffcc00" + diff, 3f);
                }
            }
        }
    }
}
