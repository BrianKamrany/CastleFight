using System;
using System.Collections.Generic;
using War3Map.Template.Common.Constants;
using static War3Api.Common;
using static War3Api.Blizzard;

namespace War3Map.Template.Source
{
    class Structures
    {
        static public readonly int IncIncreaseGoldCostThreshold = 50;
        static public readonly float[] TreasureBoxIncreasedIncome = { 0.2f, 0.3f, 0.35f, 0.38f, 0.4f };
        static public readonly int[] HeroicShrineDoubleSpawnChances = { 20, 40, 60, 80, 100 };
        protected int DoubleSpawnChanceEast = 0;
        protected int DoubleSpawnChanceWest = 0;
        protected int LinkersWest = 0;
        protected int LinkersEast = 0;
        protected int JusticeShrinesWest = 0;
        protected int JusticeShrinesEast = 0;
        protected Dictionary<unit, int> FullyConstructedBuildings = new Dictionary<unit, int>(20); //Only contains some buildings, not all!
        protected trigger trgConstructed;
        protected trigger trgTrained;
        protected trigger trgUpgraded;
        protected trigger trgTrainCancel;
        protected trigger trgUnitSold;
        protected trigger trgTraining;

        protected bool GaveGoldToFirstPlayer = false;
        protected bool GaveGoldToSecondPlayer = false;
        protected bool GaveGoldToThirdPlayer = false;
        protected bool GaveGoldToFourthPlayer = false;
        protected player GaveGoldFirstPlayer = null;
        protected player GaveGoldSecondPlayer = null;
        protected player GaveGoldThirdPlayer = null;
        protected player GaveGoldFourthPlayer = null;

        public Structures()
        {
            trgConstructed = CreateTrigger();
            TriggerRegisterAnyUnitEventBJ(trgConstructed, EVENT_PLAYER_UNIT_CONSTRUCT_FINISH);
            TriggerAddAction(trgConstructed, OnConstructed);

            trgTraining = CreateTrigger();
            TriggerRegisterAnyUnitEventBJ(trgTraining, EVENT_PLAYER_UNIT_TRAIN_START);
            TriggerAddAction(trgTraining, OnTraining);

            trgTrained = CreateTrigger();
            TriggerRegisterAnyUnitEventBJ(trgTrained, EVENT_PLAYER_UNIT_TRAIN_FINISH);
            TriggerAddAction(trgTrained, OnTrainedUnit);

            trgUpgraded = CreateTrigger();
            TriggerRegisterAnyUnitEventBJ(trgUpgraded, EVENT_PLAYER_UNIT_UPGRADE_FINISH);
            TriggerAddAction(trgUpgraded, OnUpgraded);

            trgTrainCancel = CreateTrigger();
            TriggerRegisterAnyUnitEventBJ(trgTrainCancel, EVENT_PLAYER_UNIT_TRAIN_CANCEL);
            TriggerAddAction(trgTrainCancel, OnTrainCanceled);

            trgUnitSold = CreateTrigger();
            TriggerRegisterAnyUnitEventBJ(trgUnitSold, EVENT_PLAYER_UNIT_SELL);
            TriggerAddAction(trgUnitSold, onUnitSold);
        }

        public void Cleanup()
        {
            FullyConstructedBuildings.Clear();
            DisableTrigger(trgConstructed);
            DisableTrigger(trgTrained);
            DisableTrigger(trgUpgraded);
            GaveGoldToFirstPlayer = false;
            GaveGoldToSecondPlayer = PlayerInfo.NumInvolvedPlayers < 2;
            GaveGoldToThirdPlayer = PlayerInfo.NumInvolvedPlayers < 3;
            GaveGoldToFourthPlayer = PlayerInfo.NumInvolvedPlayers < 4;
            GaveGoldFirstPlayer = null;
            GaveGoldSecondPlayer = null;
            GaveGoldThirdPlayer = null;
            GaveGoldFourthPlayer = null;
            DoubleSpawnChanceEast = 0;
            DoubleSpawnChanceWest = 0;
            LinkersWest = 0;
            LinkersEast = 0;
            JusticeShrinesWest = 0;
            JusticeShrinesEast = 0;
        }

        public void OnUnitDied(unit u, unit uKiller)
        {
            int id = GetUnitTypeId(u);
            if (id == ID.HeroicShrine)
            {
                if (FullyConstructedBuildings.ContainsKey(u))
                {
                    FullyConstructedBuildings.Remove(u);
                    player p = GetOwningPlayer(u);
                    if (GetPlayerId(p) < 3)
                    {
                        if (DoubleSpawnChanceWest > 0)
                        {
                            DoubleSpawnChanceWest--;
                        }
                    }
                    else
                    {
                        if (DoubleSpawnChanceEast > 0)
                        {
                            DoubleSpawnChanceEast--;
                        }
                    }
                }
            }
            else if (id == ID.Linker)
            {
                if (FullyConstructedBuildings.ContainsKey(u))
                {
                    FullyConstructedBuildings.Remove(u);
                    player p = GetOwningPlayer(u);
                    if (GetPlayerId(p) < 3)
                    {
                        if (LinkersWest > 0)
                        {
                            LinkersWest--;
                        }
                    }
                    else
                    {
                        if (LinkersEast > 0)
                        {
                            LinkersEast--;
                        }
                    }
                }
            }
            else if (id == ID.ShrineOfJustice)
            {
                if (FullyConstructedBuildings.ContainsKey(u))
                {
                    FullyConstructedBuildings.Remove(u);
                    player p = GetOwningPlayer(u);
                    if (GetPlayerId(p) < 3)
                    {
                        if (JusticeShrinesWest > 0)
                        {
                            JusticeShrinesWest--;
                        }
                    }
                    else
                    {
                        if (JusticeShrinesEast > 0)
                        {
                            JusticeShrinesEast--;
                        }
                    }
                }
            }
            else if (id == ID.TreasureBox)
            {
                if (FullyConstructedBuildings.ContainsKey(u))
                {
                    FullyConstructedBuildings.Remove(u);
                    player p = GetOwningPlayer(u);
                    PlayerInfo.FromBlzPlayer(p).NumTreasureBoxes--;
                }
            }
            else if (id == ID3.PowerPlant)
            {
                UpdatePowerPlantBuff(u);
            }

            if (IsUnitType(u, UNIT_TYPE_STRUCTURE))
            {
                Sync.StructureDied(u);
            }
            else if (!General.IsUnitSummonedOrDummy(u))
            {
                if (LinkersWest > 0)
                {
                    if (IsUnitAlly(u, PlayerInfo.Players[0].BlzPlayer))
                    {
                        if (Abilities.Instance != null)
                        {
                            Abilities.Instance.OnLinker(u, true);
                        }
                    }
                }
                else if (LinkersEast > 0)
                {
                    if (!IsUnitAlly(u, PlayerInfo.Players[0].BlzPlayer))
                    {
                        if (Abilities.Instance != null)
                        {
                            Abilities.Instance.OnLinker(u, false);
                        }
                    }
                }

                if (JusticeShrinesWest > 0)
                {
                    if (IsUnitAlly(u, PlayerInfo.Players[0].BlzPlayer))
                    {
                        if (Abilities.Instance != null)
                        {
                            Abilities.Instance.OnJusticeShrine(u, JusticeShrinesWest);
                        }
                    }
                }
                else if (JusticeShrinesEast > 0)
                {
                    if (!IsUnitAlly(u, PlayerInfo.Players[0].BlzPlayer))
                    {
                        if (Abilities.Instance != null)
                        {
                            Abilities.Instance.OnJusticeShrine(u, JusticeShrinesEast);
                        }
                    }
                }
            }
        }

        public void OnConstructed()
        {
            unit u = GetConstructedStructure();
            player p = GetOwningPlayer(u);
            PlayerInfo pInfo = PlayerInfo.FromBlzPlayer(p);

            if (!GaveGoldToFirstPlayer)
            {
                GaveGoldFirstPlayer = p;
                GaveGoldToFirstPlayer = true;
                AdjustPlayerStateBJ(20, p, PLAYER_STATE_RESOURCE_GOLD);
                General.MsgAll(pInfo.PlayerColor + pInfo.Name + "|r received |cffffcc0020|r gold for being the first player that finished a structure!", 12f);
            }
            else if (!GaveGoldToSecondPlayer && GaveGoldFirstPlayer != p)
            {
                GaveGoldSecondPlayer = p;
                GaveGoldToSecondPlayer = true;
                AdjustPlayerStateBJ(15, p, PLAYER_STATE_RESOURCE_GOLD);
                General.MsgAll(pInfo.PlayerColor + pInfo.Name + "|r received |cffffcc0015|r gold for being the second player that finished a structure!", 11f);
            }
            else if (!GaveGoldToThirdPlayer && GaveGoldFirstPlayer != p && GaveGoldSecondPlayer != p)
            {
                GaveGoldThirdPlayer = p;
                GaveGoldToThirdPlayer = true;
                AdjustPlayerStateBJ(10, p, PLAYER_STATE_RESOURCE_GOLD);
                General.MsgAll(pInfo.PlayerColor + pInfo.Name + "|r received |cffffcc0010|r gold for being the third player that finished a structure!", 10f);
            }
            else if (!GaveGoldToFourthPlayer && GaveGoldFirstPlayer != p && GaveGoldThirdPlayer != p && GaveGoldSecondPlayer != p)
            {
                GaveGoldFourthPlayer = p;
                GaveGoldToFourthPlayer = true;
                AdjustPlayerStateBJ(5, p, PLAYER_STATE_RESOURCE_GOLD);
                General.MsgAll(pInfo.PlayerColor + pInfo.Name + "|r received |cffffcc005|r gold for being the fourth player that finished a structure!", 9f);
            }

            TriggerSleepAction(0f);
            
            int id = GetUnitTypeId(u);
            int goldCost = GetUnitGoldCost(id);
            TryGiveLumber(u, p, goldCost, id);
            pInfo.income += (float) goldCost / IncIncreaseGoldCostThreshold;

            int trainId;
            if (ID.StructureTrainUnit.TryGetValue(id, out trainId) && trainId > 0)
            {
                IssueImmediateOrderById(u, trainId);
            }

            if (id == ID.HeroicShrine)
            {
                FullyConstructedBuildings.Add(u, 0);
                if (GetPlayerId(p) < 3)
                {
                    DoubleSpawnChanceWest++;
                }
                else
                {
                    DoubleSpawnChanceEast++;
                }
            }
            else if (id == ID.Linker)
            {
                FullyConstructedBuildings.Add(u, 0);
                if (GetPlayerId(p) < 3)
                {
                    LinkersWest++;
                }
                else
                {
                    LinkersEast++;
                }
            }
            else if (id == ID.ShrineOfJustice)
            {
                FullyConstructedBuildings.Add(u, 0);
                if (GetPlayerId(p) < 3)
                {
                    JusticeShrinesWest++;
                }
                else
                {
                    JusticeShrinesEast++;
                }
            }
            else if (id == ID.TreasureBox)
            {
                FullyConstructedBuildings.Add(u, 0);
                PlayerInfo.FromBlzPlayer(p).NumTreasureBoxes++;
            }
            else if (id == ID3.PowerPlant)
            {
                UpdatePowerPlantBuff(u);
                CreateUnit(p, ID4.powerPlantTeleport, GetUnitX(u), GetUnitY(u), 0f);
            }

            //In case structure was built after PP
            if (UnitHasBuffBJ(u, ID.BuffPowerPlant))
            {
                if (GetUnitAbilityLevel(u, ID3.AbilitySpellDamageReductionPP) == 0)
                {
                    UnitAddAbility(u, ID3.AbilitySpellDamageReductionPP);
                }
            }
        }

        public void OnTraining()
        {
            unit u = GetTriggerUnit();
            int id = GetUnitTypeId(u);
            player p = GetOwningPlayer(u);
            //PlayerInfo pInfo = PlayerInfo.FromBlzPlayer(p);

            if (id == ID4.Lightforge)
            {
                SetUnitAnimation(u, "stand");
            }
        }

        static public void TryGiveLumber(unit structure, player p, int goldCost, int id)
        {
            if (ID.StructureTrainUnit.ContainsKey(id) && id != ID2.SparePartHeap && GetUnitAbilityLevel(structure, ID.LegendaryAbility) < 1)
            {
                AdjustPlayerStateBJ(goldCost, p, PLAYER_STATE_RESOURCE_LUMBER);
            } else if (id == ID2.SkullPile1 || id == ID2.SkullPile2)
            {
                AdjustPlayerStateBJ(goldCost, p, PLAYER_STATE_RESOURCE_LUMBER);
            }
        }

        public void OnUpgraded()
        {
            unit u = GetTriggerUnit();
            TriggerSleepAction(0f);

            int id = GetUnitTypeId(u);
            player p = GetOwningPlayer(u);
            int goldCost = GetUnitGoldCost(id);
            TryGiveLumber(u, p, goldCost, id);
            PlayerInfo pInfo = PlayerInfo.FromBlzPlayer(p);
            pInfo.income += (float) goldCost / IncIncreaseGoldCostThreshold;

            int trainId;
            if (ID.StructureTrainUnit.TryGetValue(GetUnitTypeId(u), out trainId) && trainId > 0)
            {
                IssueImmediateOrderById(u, trainId);
            }
            else
            {
                IssueImmediateOrder(u, "parasiteon");
            }
        }

        public void OnTrainCanceled()
        {
            unit u = GetTriggerUnit();
            Sync.ReleaseWaitingUnitsForStructure(u);
        }

        public void onUnitSold()
        {
            unit unit = GetSoldUnit();
            int unitId = GetUnitTypeId(unit);

            if (unitId == ID.lordBurizaHarpoonist)
            {
                UnitInfo.registerNewAdhocUnit(unit);

                player p = GetOwningPlayer(unit);
                int goldCost = GetUnitGoldCost(unitId);
                PlayerInfo pInfo = PlayerInfo.FromBlzPlayer(p);
                pInfo.income += (float)goldCost / IncIncreaseGoldCostThreshold;
            }
            else if (unitId == ID4.orcishSiegeDecimator)
            {
                UnitInfo.registerNewAdhocUnit(unit);

                player p = GetOwningPlayer(unit);
                int goldCost = GetUnitGoldCost(unitId);
                PlayerInfo pInfo = PlayerInfo.FromBlzPlayer(p);
                pInfo.income += (float)goldCost / IncIncreaseGoldCostThreshold;
            }
        }

        public void OnTrainedUnit()
        {
            unit u = GetTriggerUnit();
            unit uTrained = GetTrainedUnit();
            player p = GetOwningPlayer(uTrained);
            int id = GetUnitTypeId(uTrained);

            if (uTrained == null)
            {
                General.Error("Trained unit was null");
                return;
            }

            if (id == ID2.RepairGoblin)
            {
                SetUnitInvulnerable(uTrained, true);
                UnitAddAbility(uTrained, ID.AbilityRallypoint);
                UnitApplyTimedLife(uTrained, ID2.BuffTimedLife, 100f);
                UnitInfo.ReorderUnit(uTrained);
                IssueImmediateOrderById(u, id);
                return;
            }

            UnitInfo.RegisterNewUnit(uTrained);

            bool sacrificedUnit = Sacrifice.SacrificeUnit(uTrained, p);
            Sync.ReleaseWaitingUnitsForStructure(u);
            SetUnitInvulnerable(uTrained, true);
            ShowUnitHide(uTrained);

            TriggerSleepAction(0f);

            if (Round.Instance.BattleEnded)
            {
                RemoveUnit(uTrained);
                return;
            }

            IssueImmediateOrderById(u, id);

            if (sacrificedUnit)
            {
                return;
            }

            if (id != ID2.RepairGoblin)
            {
                SetUnitInvulnerable(uTrained, false);
            }

            ShowUnitShow(uTrained);

            //Unit info register is called first so we do all these unit replacements here
            List<unit> AllTrainedUnits = new List<unit>();
            AllTrainedUnits.Add(uTrained);

            unit extraUnit = ApplyDoubleUnitSpawn(p, uTrained, id);
            if (extraUnit != null)
            {
                AllTrainedUnits.Add(extraUnit);
                if (extraUnit == null)
                {
                    General.Error("Spawn extra unit was null");
                }
                else
                {
                    UnitInfo.RegisterNewUnit(extraUnit);
                }
            }

            int doubleSpawnChances = GetPlayerId(p) < 3 ? DoubleSpawnChanceWest : DoubleSpawnChanceEast;
            if (doubleSpawnChances > 0)
            {
                unit extraUnitHeroic = ApplyHeroicShrine(p, uTrained, id, doubleSpawnChances);
                if (extraUnitHeroic != null)
                {
                    AllTrainedUnits.Add(extraUnitHeroic);
                    if (extraUnitHeroic == null)
                    {
                        General.Error("HeroicShrine extra unit was null");
                    }
                    else
                    {
                        UnitInfo.RegisterNewUnit(extraUnitHeroic);
                    }
                }
                if (extraUnit != null)
                {
                    extraUnitHeroic = ApplyHeroicShrine(p, uTrained, id, doubleSpawnChances);
                    if (extraUnitHeroic != null)
                    {
                        AllTrainedUnits.Add(extraUnitHeroic);
                        if (extraUnitHeroic == null)
                        {
                            General.Error("HeroicShrine extra unit was null");
                        }
                        else
                        {
                            UnitInfo.RegisterNewUnit(extraUnitHeroic);
                        }
                    }
                }
            }

            if (id == ID.BloodFiendBase)
            {
                for (int i = AllTrainedUnits.Count-1; i >= 0; i--)
                {
                    AllTrainedUnits[i] = ApplyTrainedBloodFiend(p, AllTrainedUnits[i], id);
                }
            }

            if (UnitHasBuffBJ(u, ID.BuffPowerPlant))
            {
                for (int i = AllTrainedUnits.Count - 1; i >= 0; i--)
                {
                    UnitAddAbility(AllTrainedUnits[i], ID.AbilityPPItemHP);
                    UnitAddAbility(AllTrainedUnits[i], ID.AbilityPPItem2Armor);
                    UnitAddAbility(AllTrainedUnits[i], ID.AbilityPP20PercDmg);
                }
            }
            if (id == ID4.amazon)
            {
                MapInit.turnToNight();
            }

            /*if (id == ID.Giant)
            {
                destructable[] trees = new destructable[AllTrainedUnits.Count];
                List<unit> tempList = new List<unit>();
                for (int i = AllTrainedUnits.Count - 1; i >= 0; i--)
                {
                    unit temp = AllTrainedUnits[i];
                    destructable tree = CreateDestructable(ID.GiantsTree, GetUnitX(uTrained), GetUnitY(uTrained), 0f, 1f, 0);
                    trees[i] = tree;
                    tempList.Add(temp);
                    IssueTargetDestructableOrder(temp, "grabtree", tree);
                    UnitAddAbility(temp, ID.AbilityRallypoint);
                }
                General.InvokeDelayed(() =>
                {
                    for (int i = 0; i < trees.Length; i++)
                    {
                        RemoveDestructable(trees[i]);
                    }
                    Sync.OnStructureFinishedTraining(u, tempList);
                }, 2f);
            }
            else*/
            if (id == ID.Assassin1 || id == ID.Assassin2)
            {
                for (int i = AllTrainedUnits.Count - 1; i >= 0; i--)
                {
                    unit temp = AllTrainedUnits[i];
                    IssueImmediateOrder(temp, "windwalk");
                    UnitAddAbility(temp, ID.AbilityRallypoint);
                    General.InvokeDelayed(() => 
                    {
                        Abilities.Instance.ActiveAssassins.Add(temp);
                        UnitInfo.ReorderUnitMove(temp);
                    }, 1f);
                }
            }
            else
            {
                for (int i = AllTrainedUnits.Count - 1; i >= 0; i--)
                {
                    UnitAddAbility(AllTrainedUnits[i], ID.AbilityRallypoint); //Prevents smart odered move (but not attack)
                }
                Sync.OnStructureFinishedTraining(u, AllTrainedUnits);
            }
        }

        protected unit ApplyDoubleUnitSpawn(player p, unit uTrained, int id)
        {
            for (int i = ID.UnitsDoubleSpawn.Length-1; i >= 0; i--)
            {
                if (ID.UnitsDoubleSpawn[i] == id)
                {
                    unit newUnit = CreateUnit(p, id, GetUnitX(uTrained), GetUnitY(uTrained), GetUnitFacing(uTrained));
                    return newUnit;
                }
            }
            return null;
        }

        protected unit ApplyHeroicShrine(player p, unit uTrained, int id, int doubleSpawnChances)
        {
            if (doubleSpawnChances >= HeroicShrineDoubleSpawnChances.Length) doubleSpawnChances = HeroicShrineDoubleSpawnChances.Length - 1;
            if (GetRandomInt(0, 99) < HeroicShrineDoubleSpawnChances[doubleSpawnChances-1])
            {
                if (GetUnitAbilityLevel(uTrained, ID.LegendaryAbility) == 0)
                {
                    unit newUnit = CreateUnit(p, id, GetUnitX(uTrained), GetUnitY(uTrained), GetUnitFacing(uTrained));
                    return newUnit;
                }
            }
            return null;
        }

        protected unit ApplyTrainedBloodFiend(player p, unit uTrained, int id)
        {
            UnitInfo info = UnitInfo.GetUnitInfo(uTrained);
            if (info != null)
            {
                unit newUnit = CreateUnit(p, ID.BloodFiendVariantsWeighted[GetRandomInt(0, ID.BloodFiendVariantsWeighted.Length - 1)], 0f, 0f, 0f);
                uTrained = newUnit;
                info.ReplaceUnit(newUnit, true);
                UnitAddAbility(newUnit, ID.BloodFiendAbilities[GetRandomInt(0, ID.BloodFiendAbilities.Length - 1)]);
            }
            else
            {
                General.Error("UnitInfo for replacing blood fiend did not exist.");
            }
            return uTrained;
        }

        protected void UpdatePowerPlantBuff(unit pp)
        {
            float x = GetUnitX(pp);
            float y = GetUnitY(pp);
            General.InvokeDelayed(() =>
            {
                location l = Location(x, y);
                group g = GetUnitsInRangeOfLocAll(300f, l);
                ForGroupBJ(g, () =>
                {
                    unit u = GetEnumUnit();
                    if (UnitHasBuffBJ(u, ID.BuffPowerPlant))
                    {
                        if (GetUnitAbilityLevel(u, ID3.AbilitySpellDamageReductionPP) == 0)
                        {
                            UnitAddAbility(u, ID3.AbilitySpellDamageReductionPP);
                        }
                    }
                    else
                    {
                        if (GetUnitAbilityLevel(u, ID3.AbilitySpellDamageReductionPP) > 0)
                        {
                            UnitRemoveAbility(u, ID3.AbilitySpellDamageReductionPP);
                        }
                    }
                });
                DestroyGroup(g);
                RemoveLocation(l);
            }, 2f);
        }
    }
}
