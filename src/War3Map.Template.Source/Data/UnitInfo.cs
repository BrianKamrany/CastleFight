using System.Collections.Generic;
using static War3Api.Common;
using static War3Api.Blizzard;
using War3Map.Template.Common.Constants;
using System.Numerics;

namespace War3Map.Template.Source
{
    /* Additional unit info per unit. */
    class UnitInfo
    {
        static public List<UnitInfo> Units = new List<UnitInfo>();

        //The following 6 groups are used for targeting of spells/special buildings
        static public List<UnitInfo> UnitsWestGround = new List<UnitInfo>();
        static public List<UnitInfo> UnitsWestAir = new List<UnitInfo>();
        static public List<UnitInfo> UnitsWestStruct = new List<UnitInfo>();
        static public List<UnitInfo> UnitsEastGround = new List<UnitInfo>();
        static public List<UnitInfo> UnitsEastAir = new List<UnitInfo>();
        static public List<UnitInfo> UnitsEastStruct = new List<UnitInfo>();

        static public List<unit> AdditionalUnitsToRemoveAtRoundEnd = new List<unit>();
        static public List<UnitInfo> AdditionalSummonedUnitsToReorderWest = new List<UnitInfo>();
        static public List<UnitInfo> AdditionalSummonedUnitsToReorderEast = new List<UnitInfo>();

        static protected List<UnitInfo> DeadUnitsToRemove = new List<UnitInfo>();
        static protected Dictionary<unit, UnitInfo> UnitMap = new Dictionary<unit, UnitInfo>();
        static protected int DebugUnitsInUnitMap = 0;

        static protected int LastUnitRegisterDebugVar = 6; //For Debug
        static protected unit LastUnitTriedToRegister = null; //For Debug
        static protected string LastUnitNameTriedToRegister = ""; //For Debug

        public unit BlzUnit;
        public bool WasAddedToTargetGroups = false;
        public bool IsTeamWest;
        public bool IsStructure;
        public bool IsAir;
        public float PreviousX; //Used for re-order, to check if unit moved.

        static public timer cleanupTimer = null;

        static public void Initialize()
        {
            group BlzAllUnits = CreateGroup();
            GroupEnumUnitsInRange(BlzAllUnits, 0, 0, General.MapSize, null);
            ForGroup(BlzAllUnits, () => { RegisterNewUnit(GetEnumUnit()); });
            DestroyGroup(BlzAllUnits);

            cleanupTimer = CreateTimer();
            TimerStart(cleanupTimer, 0.01f, true, CleanupDeadUnits);
            PauseTimer(cleanupTimer);
        }

        static public void AddUnitToTargetingLists(UnitInfo info)
        {
            if (info == null)
            {
                General.Error("AddUnitToTargetingLists: unit null");
                return;
            }
            if (info.WasAddedToTargetGroups)
            {
                return;
            }
            info.WasAddedToTargetGroups = true;
            if (info.IsTeamWest)
            {
                if (info.IsStructure)
                {
                    UnitsWestStruct.Add(info);
                }
                else
                {
                    if (info.IsAir)
                    {
                        UnitsWestAir.Add(info);
                    }
                    else
                    {
                        UnitsWestGround.Add(info);
                    }
                }
            }
            else
            {
                if (info.IsStructure)
                {
                    UnitsEastStruct.Add(info);
                }
                else
                {
                    if (info.IsAir)
                    {
                        UnitsEastAir.Add(info);
                    }
                    else
                    {
                        UnitsEastGround.Add(info);
                    }
                }
            }
        }

        public static UnitInfo registerNewAdhocUnit(unit unit, bool summoned = false)
        {
            UnitInfo existingInfo = UnitInfo.GetUnitInfo(unit);
            if (existingInfo != null)
            {
                return existingInfo;
            }

            int id = GetUnitTypeId(unit);
            UnitInfo info = new UnitInfo(unit);
            Units.Add(info);
            UnitMap.Add(unit, info);
            Abilities.OnUnitEntersMap(info);
            info.PreviousX = GetUnitX(unit);

            UnitInfo.AddUnitToTargetingLists(info);
            if (summoned)
            {
                info.WasAddedToTargetGroups = true;
                if (info.IsTeamWest)
                {
                    AdditionalSummonedUnitsToReorderWest.Add(info);
                }
                else
                {
                    AdditionalSummonedUnitsToReorderEast.Add(info);
                }
            }

            UnitAddAbility(unit, ID.AbilityRallypoint);
            UnitInfo.ReorderUnit(unit);
            return info;
        }

        static public UnitInfo RegisterNewUnit(unit BlzUnit, bool IsRevivedUnit = false)
        {
            if (LastUnitRegisterDebugVar != 6)
            {
                General.Error("Error in RegisterNewUnit at number "+ LastUnitRegisterDebugVar);
                LastUnitRegisterDebugVar = 6;
                General.Error("Error unit: |r" + LastUnitNameTriedToRegister + " aka " + LastUnitTriedToRegister);
            }
            LastUnitRegisterDebugVar = 0;
            LastUnitTriedToRegister = BlzUnit;
            LastUnitNameTriedToRegister = GetUnitName(BlzUnit);

            UnitInfo existingInfo = UnitInfo.GetUnitInfo(BlzUnit);
            if (existingInfo != null)
            {
                LastUnitRegisterDebugVar = 6;
                //Was already registered by Structure.OnConstructed
                //General.Debug("ignore unit spawn, already in map: " + GetUnitName(BlzUnit) + " aka " + BlzUnit, 1f);
                return existingInfo;
            }
            if (!UnitAlive(BlzUnit) || GetWidgetLife(BlzUnit) <= 1)
            {
                LastUnitRegisterDebugVar = 6;
                General.Debug("ignore unit spawn, not alive/zero hp: " + GetUnitName(BlzUnit) + " aka " + BlzUnit, 1f);
                //Formerly: Has been sacrificed. Now: unused. If we want to use this condition again, set unit life to zero instead of just killing it.
                return null;
            }
            LastUnitRegisterDebugVar = 1;
            int id = GetUnitTypeId(BlzUnit);
            if (id == ID2.SacrificialStatue || (ID2.BloodFiendVariantsUnique.Contains(id) && !IsRevivedUnit))
            {
                LastUnitRegisterDebugVar = 6;
                return null;
            }
            if (id == ID2.DummyRaisedGhoul1)
            {
                player p = GetOwningPlayer(BlzUnit);
                float x = GetUnitX(BlzUnit);
                float y = GetUnitY(BlzUnit);
                RemoveUnit(BlzUnit);
                id = ID2.RaisedSkeletonsLvl1[GetRandomInt(0, ID2.RaisedSkeletonsLvl1.Length - 1)];
                DestroyEffect(AddSpecialEffect(Models.RaiseDead, x, y));
                BlzUnit = CreateUnit(p, id, x, y, 0f);
                UnitInfo.registerNewAdhocUnit(BlzUnit, summoned: true);
            }
            else if (id == ID2.DummyRaisedGhoul2)
            {
                player p = GetOwningPlayer(BlzUnit);
                float x = GetUnitX(BlzUnit);
                float y = GetUnitY(BlzUnit);
                RemoveUnit(BlzUnit);
                id = ID2.RaisedSkeletonsLvl2[GetRandomInt(0, ID2.RaisedSkeletonsLvl2.Length - 1)];
                DestroyEffect(AddSpecialEffect(Models.RaiseDead, x, y));
                BlzUnit = CreateUnit(p, id, x, y, 0f);
                UnitInfo.registerNewAdhocUnit(BlzUnit, summoned: true);
            }
            else if (id == ID4.bastionOfHellUnit)
            {
                General.Error("1");
                player p = GetOwningPlayer(BlzUnit);
                float x = GetUnitX(BlzUnit);
                float y = GetUnitY(BlzUnit);
                RemoveUnit(BlzUnit);
                General.Error("2");
                int idxx = ID4.legendaryUnits[GetRandomInt(0, ID4.legendaryUnits.Length - 1)];
                //DestroyEffect(AddSpecialEffect(Models.RaiseDead, x, y));
                unit BlzUnitxxx = CreateUnit(p, idxx, x, y, 0f);
                General.Error("3");
                return UnitInfo.registerNewAdhocUnit(BlzUnitxxx);
            }
            else if (id == ID2.DummyRaisedGhoul3)
            {
                player p = GetOwningPlayer(BlzUnit);
                float x = GetUnitX(BlzUnit);
                float y = GetUnitY(BlzUnit);
                RemoveUnit(BlzUnit);
                id = ID2.RaisedSkeletonsLvl2[GetRandomInt(0, ID2.RaisedSkeletonsLvl2.Length - 1)];
                DestroyEffect(AddSpecialEffect(Models.RaiseDead, x, y));
                BlzUnit = CreateUnit(p, id, x, y, 0f);
                UnitAddAbility(BlzUnit, ID2.AbilityLichSkeleArmor);
                UnitAddAbility(BlzUnit, ID2.AbilityLichSkeleDamage);
                UnitInfo.registerNewAdhocUnit(BlzUnit, summoned: true);
            }
            LastUnitRegisterDebugVar = 2;
            UnitInfo info = new UnitInfo(BlzUnit);
            LastUnitRegisterDebugVar = 3;
            Units.Add(info);
            UnitMap.Add(BlzUnit, info);
            DebugUnitsInUnitMap += 1;
            LastUnitRegisterDebugVar = 4;
            Abilities.OnUnitEntersMap(info);
            info.PreviousX = GetUnitX(BlzUnit);
            LastUnitRegisterDebugVar = 5;
            if (info.IsStructure && id != ID.Castle && id != ID.CastleNI && id != ID.MercenaryCamp && id != ID2.SacrificialStatue)
            {
                AddUnitToTargetingLists(info);
                //Otherwise Sync will take care of it.
            }
            else if ((General.IsUnitSummoned(BlzUnit) || UnitHasBuffBJ(BlzUnit, ID2.BuffMirrorImage)) && id != ID2.RepairGoblin && id != ID2.Rakanishu)
            {
                info.WasAddedToTargetGroups = true;
                if (info.IsTeamWest)
                {
                    AdditionalSummonedUnitsToReorderWest.Add(info);
                }
                else
                {
                    AdditionalSummonedUnitsToReorderEast.Add(info);
                }
            }
            LastUnitRegisterDebugVar = 6;
            return info;
        }

        static public void RemoveUnitInfo(unit u, bool RemoveBlzUnit)
        {
            if (u == null)
            {
                return;
            }
            UnitInfo info = GetUnitInfo(u);
            if (info == null || DeadUnitsToRemove.Contains(info))
            {
                //Unit already was/gets cleaned up, it was probably removed via RemoveUnitInfo.
                if (RemoveBlzUnit)
                {
                    RemoveUnit(u);
                }
                return;
            }
            DeadUnitsToRemove.Add(info);
            ResumeTimer(cleanupTimer);
            Abilities.OnUnitRemoved(u);
            Buff.OnUnitRemoved(u);
            if (RemoveBlzUnit)
            {
                RemoveUnit(u);
            }
        }

        static public void RegisterUnitDied(unit u, unit uKiller)
        {
            UnitInfo info = GetUnitInfo(u);
            if (info == null || DeadUnitsToRemove.Contains(info))
            {
                //Unit already was/gets cleaned up, it was probably removed via RemoveUnitInfo.
                return;
            }
            DeadUnitsToRemove.Add(info);
            ResumeTimer(cleanupTimer);
            Abilities.OnUnitDied(u, uKiller);
            Buff.OnUnitRemoved(u);
            if (Round.Instance != null && Round.Instance.structures != null)
            {
                Round.Instance.structures.OnUnitDied(u, uKiller);
            }
            CorpseInfo.OnUnitDeath(u);
        }

        static public UnitInfo GetUnitInfo(unit u)
        {
            UnitInfo info = null;
            UnitMap.TryGetValue(u, out info);
            if (DebugUnitsInUnitMap != UnitMap.Count)
            {
                //General.Error("DebugUnitsInUnitMap != UnitMap.Count");
                DebugUnitsInUnitMap = UnitMap.Count;
            }
            return info;
        }

        static public void CleanupDeadUnits()
        {
            PauseTimer(cleanupTimer);
            foreach (UnitInfo info in DeadUnitsToRemove)
            {
                unit u = info.BlzUnit;
                //General.Debug("cleanup: " + GetUnitName(u) + " aka " + u, 1f);
                UnitMap.Remove(u);
                Units.Remove(info);
                DebugUnitsInUnitMap -= 1;
                if (info.IsTeamWest)
                {
                    if (info.IsStructure)
                    {
                        UnitsWestStruct.Remove(info);
                        //if (!UnitsWestStruct.Remove(info))
                        //{
                        //    General.Debug("CleanupDeadUnits: |cffff0000Unit was not in UnitsWestStruct: "+GetUnitName(info.BlzUnit));
                        //}
                    }
                    else
                    {
                        if (info.IsAir)
                        {
                            UnitsWestAir.Remove(info);
                            //if (!UnitsWestAir.Remove(info))
                            //{
                            //    General.Debug("CleanupDeadUnits: |cffff0000Unit was not in UnitsWestAir: " + GetUnitName(info.BlzUnit));
                            //}
                        }
                        else
                        {
                            UnitsWestGround.Remove(info);
                            //if (!UnitsWestGround.Remove(info))
                            //{
                            //    General.Debug("CleanupDeadUnits: |cffff0000Unit was not in UnitsWestGround: " + GetUnitName(info.BlzUnit));
                            //}
                        }
                    }
                    AdditionalSummonedUnitsToReorderWest.Remove(info);
                }
                else
                {
                    if (info.IsStructure)
                    {
                        UnitsEastStruct.Remove(info);
                        //if (!UnitsEastStruct.Remove(info))
                        //{
                        //    General.Debug("CleanupDeadUnits: |cffff0000Unit was not in UnitsEastStruct: " + GetUnitName(info.BlzUnit));
                        //}
                    }
                    else
                    {
                        if (info.IsAir)
                        {
                            UnitsEastAir.Remove(info);
                            //if (!UnitsEastAir.Remove(info))
                            //{
                            //    General.Debug("CleanupDeadUnits: |cffff0000Unit was not in UnitsEastAir: " + GetUnitName(info.BlzUnit));
                            //}
                        }
                        else
                        {
                            UnitsEastGround.Remove(info);
                            //if (!UnitsEastGround.Remove(info))
                            //{
                            //    General.Debug("CleanupDeadUnits: |cffff0000Unit was not in UnitsEastGround: " + GetUnitName(info.BlzUnit));
                            //}
                        }
                    }
                    AdditionalSummonedUnitsToReorderEast.Remove(info);
                }
            }
            DeadUnitsToRemove.Clear();
        }

        public UnitInfo(unit BlzUnit)
        {
            this.BlzUnit = BlzUnit;
            this.IsTeamWest = IsUnitAlly(BlzUnit, PlayerInfo.Players[0].BlzPlayer);
            this.IsStructure = IsUnitType(BlzUnit, UNIT_TYPE_STRUCTURE);
            this.IsAir = IsUnitType(BlzUnit, UNIT_TYPE_FLYING);
        }

        static public void RemoveAllUnits()
        {
            bool RegisterUnitsEnabled_bak = UnitLifetimeHandler.RegisterUnitsEnabled;
            UnitLifetimeHandler.RegisterUnitsEnabled = false;
            for (int i = 0; i < Units.Count; i++)
            {
                Abilities.OnUnitRemoved(Units[i].BlzUnit);
                RemoveUnit(Units[i].BlzUnit);
            }
            for (int i = 0; i < AdditionalUnitsToRemoveAtRoundEnd.Count; i++)
            {
                RemoveUnit(AdditionalUnitsToRemoveAtRoundEnd[i]);
            }
            Units.Clear();
            AdditionalUnitsToRemoveAtRoundEnd.Clear();
            UnitsWestGround.Clear();
            UnitsWestAir.Clear();
            UnitsWestStruct.Clear();
            UnitsEastGround.Clear();
            UnitsEastAir.Clear();
            UnitsEastStruct.Clear();
            DeadUnitsToRemove.Clear();
            UnitMap.Clear();
            AdditionalSummonedUnitsToReorderWest.Clear();
            AdditionalSummonedUnitsToReorderEast.Clear();
            DebugUnitsInUnitMap = 0;
            UnitLifetimeHandler.RegisterUnitsEnabled = RegisterUnitsEnabled_bak;
        }

        static private void ReorderUnitGeneric(unit u, string command)
        {
            player owner = GetOwningPlayer(u);
            PlayerInfo p = PlayerInfo.FromBlzPlayer(owner);
            bool teamWest = p.TeamWest;
            if (teamWest)
            {
                IssuePointOrder(u, command, PlayerConstants.CastleEast.X, PlayerConstants.CastleEast.Y);
            }
            else
            {
                IssuePointOrder(u, command, PlayerConstants.CastleWest.X, PlayerConstants.CastleWest.Y);
            }

        }

        static public void ReorderUnitDelayed(unit u)
        {
            General.InvokeDelayed(() =>
            {
                ReorderUnitGeneric(u, "attack");
            }, 1f);
        }

        static public void ReorderUnit(unit u)
        {
            ReorderUnitGeneric(u, "attack");
        }

        static public void ReorderUnitMove(unit u)
        {
            ReorderUnitGeneric(u, "move");

        }/**/

        /*static public void ReorderUnitMove(unit u)
        {
            General.Error("move");
            player owner = GetOwningPlayer(u);
            PlayerInfo p = PlayerInfo.FromBlzPlayer(owner);
            bool teamWest = p.TeamWest;
            //float unitXAdjusted = true ? GetUnitX(u) + 500 : GetUnitX(u) + 0;

            float unitXAdjusted = GetUnitX(u) + 500;
            float unitY = GetUnitY(u);
            if (true)
            {
                Vector2 quartile;
                if (unitXAdjusted < PlayerConstants.quartile25.X)
                {
                    General.Error("1");
                    quartile = PlayerConstants.quartile25;
                }
                else if (unitXAdjusted < PlayerConstants.quartile50.X)
                {
                    General.Error("2");
                    quartile = PlayerConstants.quartile50;
                }
                else if (unitXAdjusted < PlayerConstants.quartile75.X)
                {
                    General.Error("3");
                    quartile = PlayerConstants.quartile75;
                }
                else
                {
                    General.Error("4");
                    quartile = PlayerConstants.CastleEast;
                }

                float targetX = quartile.X;
                float targetY = quartile.Y;
                IssuePointOrder(u, "move", targetX, targetY);
            }
            else
            {

            }
            //IssuePointOrder(u, "move", p.TeamWest ? PlayerConstants.CastleEast.X : PlayerConstants.CastleWest.X, p.TeamWest ? PlayerConstants.CastleEast.Y : PlayerConstants.CastleWest.Y);
        }*/

        /*static public void ReorderUnit(unit u)
        {

            General.Error("move");
            player owner = GetOwningPlayer(u);
            PlayerInfo p = PlayerInfo.FromBlzPlayer(owner);
            bool teamWest = p.TeamWest;
            //float unitXAdjusted = true ? GetUnitX(u) + 500 : GetUnitX(u) + 0;

            float unitXAdjusted = GetUnitX(u) + 500;
            float unitY = GetUnitY(u);
            if (true)
            {
                Vector2 quartile;
                if (unitXAdjusted < PlayerConstants.quartile25.X)
                {
                    General.Error("1");
                    quartile = PlayerConstants.quartile25;
                }
                else if (unitXAdjusted < PlayerConstants.quartile50.X)
                {
                    General.Error("2");
                    quartile = PlayerConstants.quartile50;
                }
                else if (unitXAdjusted < PlayerConstants.quartile75.X)
                {
                    General.Error("3");
                    quartile = PlayerConstants.quartile75;
                }
                else
                {
                    General.Error("4");
                    quartile = PlayerConstants.CastleEast;
                }

                float targetX = quartile.X;
                float targetY = quartile.Y;
                IssuePointOrder(u, "move", targetX, targetY);
            }
            else
            {

            }
            //IssuePointOrder(u, "move", p.TeamWest ? PlayerConstants.CastleEast.X : PlayerConstants.CastleWest.X, p.TeamWest ? PlayerConstants.CastleEast.Y : PlayerConstants.CastleWest.Y);
        }*/

        static public void ReorderUnitSideways(unit u)
        {
            player owner = GetOwningPlayer(u);
            PlayerInfo p = PlayerInfo.FromBlzPlayer(owner);

            float newY = GetUnitY(u);
            newY = GetRandomInt(0, 1) == 0 ? newY + 500 : newY - 500;

            IssuePointOrder(u, "move", GetUnitX(u), newY);
        }

        public void ReplaceUnit(unit NewUnit, bool RemoveOldUnit)
        {
            if (DeadUnitsToRemove.Contains(this))
            {
                //No need to do this...
                return;
            }
            float x = GetUnitX(BlzUnit);
            float y = GetUnitY(BlzUnit);
            float r = GetUnitFacing(BlzUnit);
            UnitMap.Remove(BlzUnit);
            DebugUnitsInUnitMap -= 1;
            if (RemoveOldUnit)
            {
                RemoveUnit(BlzUnit);
            }
            BlzUnit = NewUnit;
            SetUnitX(BlzUnit, x);
            SetUnitY(BlzUnit, y);
            SetUnitFacing(BlzUnit, r);
            UnitMap.Add(BlzUnit, this);
            DebugUnitsInUnitMap += 1;
        }
        public void ChangeOwner(player newOwner)
        {
            SetUnitOwner(BlzUnit, newOwner, true);
            bool previouslyTeamWest = IsTeamWest;
            IsTeamWest = GetPlayerId(newOwner) < 3;
            if (IsAir)
            {
                if (UnitsWestAir.Remove(this) && !previouslyTeamWest) General.Error("ChangeOwner: Unit was in UnitsWestAir wrongly: "+GetUnitName(BlzUnit) + " aka "+BlzUnit);
                if (UnitsEastAir.Remove(this) && previouslyTeamWest) General.Error("ChangeOwner: Unit was in UnitsEastAir wrongly: " + GetUnitName(BlzUnit) + " aka " + BlzUnit);
                if (IsTeamWest)
                {
                    UnitsWestAir.Add(this);
                }
                else
                {
                    UnitsEastAir.Add(this);
                }
            }
            else if (IsStructure)
            {
                if (UnitsWestStruct.Remove(this) && !previouslyTeamWest) General.Error("ChangeOwner: Unit was in UnitsWestStruct wrongly: " + GetUnitName(BlzUnit) + " aka " + BlzUnit);
                if (UnitsEastStruct.Remove(this) && previouslyTeamWest) General.Error("ChangeOwner: Unit was in UnitsEastStruct wrongly: " + GetUnitName(BlzUnit) + " aka " + BlzUnit);
                if (IsTeamWest)
                {
                    UnitsWestStruct.Add(this);
                }
                else
                {
                    UnitsEastStruct.Add(this);
                }
            }
            else
            {
                if (UnitsWestGround.Remove(this) && !previouslyTeamWest) General.Error("ChangeOwner: Unit was in UnitsWestGround wrongly: " + GetUnitName(BlzUnit) + " aka " + BlzUnit);
                if (UnitsEastGround.Remove(this) && previouslyTeamWest) General.Error("ChangeOwner: Unit was in UnitsEastGround wrongly: " + GetUnitName(BlzUnit) + " aka " + BlzUnit);
                if (IsTeamWest)
                {
                    UnitsWestGround.Add(this);
                }
                else
                {
                    UnitsEastGround.Add(this);
                }
            }
        }

        static public void AddMissingUnitInfosNearPoint(float x, float y, float range = 1000f)
        {
            location l = Location(x, y);
            group g = GetUnitsInRangeOfLocAll(range, l);
            ForGroupBJ(g, () =>
            {
                unit u = GetEnumUnit();
                if (!UnitAlive(u) || IsUnitType(u, UNIT_TYPE_PEON) || IsUnitType(u, UNIT_TYPE_STRUCTURE) || General.IsUnitSummonedOrDummy(u)) return;
                UnitInfo info = UnitInfo.GetUnitInfo(u);
                if (info == null)
                {
                    if (u == null)
                    {
                        General.Error("AddMissingUnitInfosNearPoint: unit was null");
                    }
                    else
                    {
                        info = UnitInfo.RegisterNewUnit(u, true);
                        if (info != null)
                        {
                            UnitInfo.AddUnitToTargetingLists(info);
                            info.IsTeamWest = IsUnitAlly(u, PlayerInfo.Players[0].BlzPlayer);
                        }
                        else
                        {
                            General.Error("AddMissingUnitInfosNearPoint failed to add UnitInfo: " + GetUnitName(u) + " aka " + u);
                        }
                    }
                }
                if (info != null)
                {
                    if (DeadUnitsToRemove.Contains(info))
                    {
                        DeadUnitsToRemove.Remove(info);
                    }
                }
            });
            DestroyGroup(g);
            RemoveLocation(l);
        }

        static public void ReorderIdleUnits()
        {
            float x;
            for (int i = 0; i < UnitsWestGround.Count; i++)
            {
                x = GetUnitX(UnitsWestGround[i].BlzUnit);
                if (x <= UnitsWestGround[i].PreviousX && GetUnitCurrentOrder(UnitsWestGround[i].BlzUnit) == 0)
                {
                    if (!Sync.IsUnitWaitingForSyncMasterToSpawn(UnitsWestGround[i].BlzUnit))
                    {
                        UnitInfo.ReorderUnit(UnitsWestGround[i].BlzUnit);
                    }
                }
                UnitsWestGround[i].PreviousX = x;
            }
            for (int i = 0; i < UnitsWestAir.Count; i++)
            {
                x = GetUnitX(UnitsWestAir[i].BlzUnit);
                if (x <= UnitsWestAir[i].PreviousX && GetUnitCurrentOrder(UnitsWestAir[i].BlzUnit) == 0)
                {
                    if (!Sync.IsUnitWaitingForSyncMasterToSpawn(UnitsWestAir[i].BlzUnit))
                    {
                        UnitInfo.ReorderUnit(UnitsWestAir[i].BlzUnit);
                    }
                }
                UnitsWestAir[i].PreviousX = x;
            }
            for (int i = 0; i < UnitsEastGround.Count; i++)
            {
                x = GetUnitX(UnitsEastGround[i].BlzUnit);
                if (x <= UnitsEastGround[i].PreviousX && GetUnitCurrentOrder(UnitsEastGround[i].BlzUnit) == 0)
                {
                    if (!Sync.IsUnitWaitingForSyncMasterToSpawn(UnitsEastGround[i].BlzUnit))
                    {
                        IssuePointOrder(UnitsEastGround[i].BlzUnit, "attack", PlayerConstants.CastleWest.X, PlayerConstants.CastleWest.Y);
                    }
                }
                UnitsEastGround[i].PreviousX = x;
            }
            for (int i = 0; i < UnitsEastAir.Count; i++)
            {
                x = GetUnitX(UnitsEastAir[i].BlzUnit);
                if (x <= UnitsEastAir[i].PreviousX && GetUnitCurrentOrder(UnitsEastAir[i].BlzUnit) == 0)
                {
                    if (!Sync.IsUnitWaitingForSyncMasterToSpawn(UnitsEastAir[i].BlzUnit))
                    {
                        IssuePointOrder(UnitsEastAir[i].BlzUnit, "attack", PlayerConstants.CastleWest.X, PlayerConstants.CastleWest.Y);
                    }
                }
                UnitsEastAir[i].PreviousX = x;
            }
            for (int i = AdditionalSummonedUnitsToReorderWest.Count-1; i >= 0; i--)
            {
                x = GetUnitX(AdditionalSummonedUnitsToReorderWest[i].BlzUnit);
                if (x <= AdditionalSummonedUnitsToReorderWest[i].PreviousX && GetUnitCurrentOrder(AdditionalSummonedUnitsToReorderWest[i].BlzUnit) == 0)
                {
                    if (!Sync.IsUnitWaitingForSyncMasterToSpawn(AdditionalSummonedUnitsToReorderWest[i].BlzUnit))
                    {
                        UnitInfo.ReorderUnit(AdditionalSummonedUnitsToReorderWest[i].BlzUnit);
                    }
                }
                AdditionalSummonedUnitsToReorderWest[i].PreviousX = x;
            }
            for (int i = AdditionalSummonedUnitsToReorderEast.Count - 1; i >= 0; i--)
            {
                x = GetUnitX(AdditionalSummonedUnitsToReorderEast[i].BlzUnit);
                if (x <= AdditionalSummonedUnitsToReorderEast[i].PreviousX && GetUnitCurrentOrder(AdditionalSummonedUnitsToReorderEast[i].BlzUnit) == 0)
                {
                    if (!Sync.IsUnitWaitingForSyncMasterToSpawn(AdditionalSummonedUnitsToReorderEast[i].BlzUnit))
                    {
                        IssuePointOrder(AdditionalSummonedUnitsToReorderEast[i].BlzUnit, "attack", PlayerConstants.CastleWest.X, PlayerConstants.CastleWest.Y);
                    }
                }
                AdditionalSummonedUnitsToReorderEast[i].PreviousX = x;
            }
        }
    }
}
