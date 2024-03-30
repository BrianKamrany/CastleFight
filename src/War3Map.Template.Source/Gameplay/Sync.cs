using System;
using System.Collections.Generic;
using War3Map.Template.Common.Constants;
using static War3Api.Common;
using static War3Api.Blizzard;

namespace War3Map.Template.Source
{
    class Sync
    {
        //Note: Synced units have UserData == 1

        static protected Dictionary<unit, unit> SyncTargetPerStructure = new Dictionary<unit, unit>();
        static protected Dictionary<unit, image> ImagePerUnit = new Dictionary<unit, image>();
        static protected Dictionary<unit, List<unit>> UnitsWaitingPerSyncTarget = new Dictionary<unit, List<unit>>();

        //Let's say footman1 spawned from barrack1 and waits. Then footman2 spawns from barrack1, while footman1 still waits.
        //In this case release footman1; otherwise you could pile up lots of units waiting for building that stopped production!
        //Is a list because of heroic shrine and double spawn...
        static protected Dictionary<unit, List<unit>> LastProducedUnitsPerStructure = new Dictionary<unit, List<unit>>();

        static protected List<unit> UnitsWaitingForRelease = new List<unit>();
        static protected bool LastUnitReleaseWorked = true; //For Debug
        static protected unit LastUnitTriedToRelease = null; //For Debug
        static protected int debugVarRelease = 8; //For Debug
        static protected int debugVarRelease2 = 3; //For Debug

        public Sync()
        {
            if (Modes.desync)
                return;

            var trgUnitOrdered = CreateTrigger();
            TriggerRegisterAnyUnitEventBJ(trgUnitOrdered, EVENT_PLAYER_UNIT_ISSUED_TARGET_ORDER);
            TriggerAddAction(trgUnitOrdered, OnUnitOrdered);

            timer ReleaseUnitsTimer = CreateTimer();
            TimerStart(ReleaseUnitsTimer, 0.01f, true, () => 
            {
                if (LastUnitReleaseWorked == false)
                {
                    LastUnitReleaseWorked = true;
                    General.Error("Error releasing a unit from sync. debugVarRelease: |r"+ debugVarRelease+" / "+ debugVarRelease2);
                    General.Error("Last unit in list: |r" + LastUnitTriedToRelease + " aka " + GetUnitName(LastUnitTriedToRelease));
                }
                debugVarRelease2 = 0;
                LastUnitReleaseWorked = false;
                debugVarRelease2 = 1;
                //Not too much at once, otherwise command limit...
                if (UnitsWaitingForRelease.Count > 0)
                {
                    debugVarRelease2 = 2;
                    LastUnitTriedToRelease = UnitsWaitingForRelease[UnitsWaitingForRelease.Count - 1];
                    unit u = UnitsWaitingForRelease[UnitsWaitingForRelease.Count - 1];
                    debugVarRelease2 = 3;
                    UnitsWaitingForRelease.RemoveAt(UnitsWaitingForRelease.Count - 1);
                    debugVarRelease2 = 4;
                    ReleaseAndOrderUnit(u);
                }
                debugVarRelease2 = 5;
                LastUnitReleaseWorked = true;
            });
        }

        static public void StructureDied(unit u)
        {
            if (Modes.desync)
                return;

            ReleasePreviouslyTrainedUnits(u);
            ReleaseWaitingUnitsForStructure(u);
            //Instead of checking all entries of SyncTargetPerStructure for this value, we unsync other structures when they finished training, checking if this one is alive.
        }

        static public void SyncBuilding(unit u, unit targ)
        {
            if (Modes.desync)
                return;

            if (u == null || targ == null)
                return;

            bool msg = false;
            if (targ == u || GetUnitTypeId(targ) == ID.Castle || GetUnitTypeId(targ) == ID.MercenaryCamp)
            {
                msg = true;
                SyncTargetPerStructure.Remove(u);
                DestroyEffect(AddSpecialEffect(Models.AncestralMissile, GetUnitX(u), GetUnitY(u)));
                ReleasePreviouslyTrainedUnits(u);
            }
            else if (IsUnitType(targ, UNIT_TYPE_STRUCTURE))
            {
                float targMaxMana = GetUnitState(targ, UNIT_STATE_MAX_MANA);
                float uMaxMana = GetUnitState(u, UNIT_STATE_MAX_MANA);
                //General.MsgAll("Brian Syncing: " + uMaxMana + " --> " + targMaxMana);

                if (uMaxMana < targMaxMana + 1)
                {
                    msg = true;
                    SyncTargetPerStructure[u] = targ;
                    lightning l = AddLightning(LightningCode.AerialShackles, true, GetUnitX(u), GetUnitY(u), GetUnitX(targ), GetUnitY(targ));
                    General.InvokeDelayed(() =>
                    {
                        DestroyLightning(l);
                    }, 0.9f);
                }
            }

            //Sync message
            if (msg)
            {
                player p = GetOwningPlayer(u);
                PlayerInfo pInfo = PlayerInfo.FromBlzPlayer(p);
                bool teamWest = GetPlayerId(p) < 3;
                if (teamWest)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        if (PlayerInfo.Players[i].DisplaySyncMsg)
                        {
                            if (targ == u)
                            {
                                General.MsgPlayer(PlayerInfo.Players[i].BlzPlayer, pInfo.PlayerColor + pInfo.Name + "|r unsynced |cffffcc00" + GetUnitName(u) + "|r", 3f);
                            }
                            else
                            {
                                General.MsgPlayer(PlayerInfo.Players[i].BlzPlayer, pInfo.PlayerColor + pInfo.Name + "|r synced |cffffcc00" + GetUnitName(u) + "|r to |cffffcc00" + GetUnitName(targ) + "|r", 3f);
                            }
                        }
                    }
                }
                else
                {
                    for (int i = 3; i < 6; i++)
                    {
                        if (PlayerInfo.Players[i].DisplaySyncMsg)
                        {
                            if (targ == u)
                            {
                                General.MsgPlayer(PlayerInfo.Players[i].BlzPlayer, pInfo.PlayerColor + pInfo.Name + "|r unsynced |cffffcc00" + GetUnitName(u) + "|r", 3f);
                            }
                            else
                            {
                                General.MsgPlayer(PlayerInfo.Players[i].BlzPlayer, pInfo.PlayerColor + pInfo.Name + "|r synced |cffffcc00" + GetUnitName(u) + "|r to |cffffcc00" + GetUnitName(targ) + "|r", 3f);
                            }
                        }
                    }
                }
            }
        }

        static public void ReleaseWaitingUnitsForStructure(unit uStructure)
        {
            if (Modes.desync)
                return;

            //Others are synced to us. Release other units from waiting.
            List<unit> waitingUnits2;
            if (UnitsWaitingPerSyncTarget.TryGetValue(uStructure, out waitingUnits2))
            {
                for (int i = 0; i < waitingUnits2.Count; i++)
                {
                    if (waitingUnits2[i] != null)
                    {
                        unit u = waitingUnits2[i];
                        UnitsWaitingForRelease.Add(u);
                    }
                }
                waitingUnits2.Clear();
                UnitsWaitingPerSyncTarget.Remove(uStructure);
            }
        }

        static public bool IsUnitWaitingForSyncMasterToSpawn(unit u)
        {
            return GetUnitUserData(u) == 1;
        }

        static public void ReleaseAndOrderUnit(unit u)
        {
            if (GetUnitUserData(u) == 0)
            {
                //Unit was already released.
                debugVarRelease = 8;
                return;
            }
            debugVarRelease = 0;

            SetUnitUserData(u, 0);
            debugVarRelease = 1;
            ShowUnit(u, true);
            debugVarRelease = 2;
            SetUnitPathing(u, true);
            debugVarRelease = 3;
            int id = GetUnitTypeId(u);
            if (id != ID2.RepairGoblin)
            {
                SetUnitInvulnerable(u, false);
            }
            debugVarRelease = 4;
            PauseUnit(u, false);
            debugVarRelease = 5;
            SetUnitPosition(u, GetUnitX(u), GetUnitY(u));
            image img;
            if (ImagePerUnit.TryGetValue(u, out img))
            {
                DestroyImage(img);
                ImagePerUnit.Remove(u);
            }
            debugVarRelease = 6;

            if (GetUnitX(u) < 0f)
            {
                IssuePointOrder(u, "attack", PlayerConstants.CastleEast.X, PlayerConstants.CastleEast.Y);
            }
            else
            {
                IssuePointOrder(u, "attack", PlayerConstants.CastleWest.X, PlayerConstants.CastleWest.Y);
            }
            debugVarRelease = 7;

            UnitInfo info = UnitInfo.GetUnitInfo(u);
            if (info != null)
            {
                UnitInfo.AddUnitToTargetingLists(info);
            }
            else
            {
                General.Error("ReleaseAndOrderUnit: UnitInfo was null");
                General.Error("ReleaseAndOrderUnit: UnitInfo was null for unit "+GetUnitName(u)+" aka "+u);
            }
            debugVarRelease = 8;
        }

        static public void ReleasePreviouslyTrainedUnits(unit uStructure)
        {
            if (Modes.desync)
                return;

            //Release previously trained unit of the same structure.
            List<unit> previousTrainedUnits;
            if (LastProducedUnitsPerStructure.TryGetValue(uStructure, out previousTrainedUnits))
            {
                for (int i = previousTrainedUnits.Count - 1; i >= 0; i--)
                {
                    //SetUnitPathing(previousTrainedUnits[i], true); //still can't build there
                    //UnitInfo.ReorderUnit(previousTrainedUnits[i]);
                    unit u = previousTrainedUnits[i];
                    ReleaseAndOrderUnit(u);
                }
                LastProducedUnitsPerStructure.Remove(uStructure);
            }
        }

        static public void OnStructureFinishedTraining(unit uStructure, List<unit> uTrainedList)
        {
            ReleasePreviouslyTrainedUnits(uStructure);
            
            //We are synced. Make unit wait or attack enemy castle.
            unit syncTarget = null;
            if (!Modes.desync && SyncTargetPerStructure.TryGetValue(uStructure, out syncTarget) && UnitAlive(syncTarget))
            {
                LastProducedUnitsPerStructure[uStructure] = uTrainedList;
                float structX = GetUnitX(uStructure);
                float structY = GetUnitY(uStructure);

                List<unit> waitingUnits;
                if (!UnitsWaitingPerSyncTarget.TryGetValue(syncTarget, out waitingUnits))
                {
                    waitingUnits = new List<unit>();
                    UnitsWaitingPerSyncTarget.Add(syncTarget, waitingUnits);
                }
                location loc = GetUnitRallyPoint(uStructure);
                float dx = (GetLocationX(loc) - structX);
                float dy = (GetLocationY(loc) - structY);
                RemoveLocation(loc);
                float d = SquareRoot(dx * dx + dy * dy);
                float x = structX + 64f * dx / d;
                float y = structY + 64f * dy / d;
                for (int i = uTrainedList.Count - 1; i >= 0; i--)
                {
                    unit u = uTrainedList[i];
                    waitingUnits.Add(u);
                    SetUnitUserData(u, 1);
                    ShowUnit(u, false);
                    SetUnitPathing(u, false);
                    SetUnitInvulnerable(u, true);
                    SetUnitX(u, x);
                    SetUnitY(u, y);
                    PauseUnit(u, true);
                    IssueImmediateOrder(u, "stop");
                    image img = CreateImage(Models.ImageAlly, 48f, 48f, 630f, structX + 40f, structY - 48f + (16f * i), 0f, 0f, 0f, 0f, 1);
                    ImagePerUnit.Add(u, img);
                    ShowImage(img, true);
                    SetImageRender(img, true);
                    SetImageRenderAlways(img, true);
                }

                lightning l = AddLightning(LightningCode.AerialShackles, true, structX, structY, GetUnitX(syncTarget), GetUnitY(syncTarget));
                General.InvokeDelayed(() =>
                {
                    DestroyLightning(l);
                }, 0.6f);
            }
            else
            {
                for (int i = uTrainedList.Count - 1; i >= 0; i--)
                {
                    unit u = uTrainedList[i];
                    UnitInfo.ReorderUnit(u);
                    UnitInfo info = UnitInfo.GetUnitInfo(u);
                    if (info != null)
                    {
                        UnitInfo.AddUnitToTargetingLists(info);
                    }
                    else
                    {
                        General.Error("OnStructureFinishedTraining: UnitInfo was null");
                        General.Error("OnStructureFinishedTraining: UnitInfo was null for unit " + GetUnitName(u) + " aka " + u);
                    }
                }
                if (syncTarget == null)
                {
                    SyncTargetPerStructure.Remove(uStructure);
                }
            }
        }

        public static void CleanupRound()
        {
            SyncTargetPerStructure.Clear();
            foreach (var pair in UnitsWaitingPerSyncTarget)
            {
                foreach (var u in pair.Value)
                {
                    RemoveUnit(u);
                }
            }
            UnitsWaitingPerSyncTarget.Clear();
            LastProducedUnitsPerStructure.Clear();
            UnitsWaitingForRelease.Clear();
            foreach (var pair in ImagePerUnit)
            {
                DestroyImage(pair.Value);
            }
            ImagePerUnit.Clear();
        }

        public void OnUnitOrdered()
        {
            if (Modes.desync)
                return;

            int orderID = GetIssuedOrderId();
            if (orderID == ID.OrderSmart || orderID == ID.OrderRally)
            {
                unit u = GetOrderedUnit();
                if (IsUnitType(u, UNIT_TYPE_STRUCTURE))
                {
                    int id = GetUnitTypeId(u);
                    if (id != ID.Castle && id != ID.MercenaryCamp && id != ID2.SparePartHeap)
                    {
                        unit targ = GetOrderTargetUnit();
                        SyncBuilding(u, targ);
                    }
                }
            }
        }
    }
}
