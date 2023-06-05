using static War3Api.Common;
using static War3Api.Blizzard;
using System.Collections.Generic;
using War3Map.Template.Common.Constants;

namespace War3Map.Template.Source
{
    class KeyHandler : TriggerCollection
    {
        public KeyHandler()
        {
            var trgKey_Space = CreateTrigger();
            var trgKey_ESC = CreateTrigger();
            var trgKey_Q = CreateTrigger();
            var trgKey_W = CreateTrigger();
            var trgKey_E = CreateTrigger();
            var trgKey_R = CreateTrigger();
            foreach (var p in PlayerInfo.Players)
            {
                BlzTriggerRegisterPlayerKeyEvent(trgKey_Space, p.BlzPlayer, OSKEY_SPACE, 0, true);
                BlzTriggerRegisterPlayerKeyEvent(trgKey_ESC, p.BlzPlayer, OSKEY_ESCAPE, 0, true);
                BlzTriggerRegisterPlayerKeyEvent(trgKey_Q, p.BlzPlayer, OSKEY_Q, 0, true);
                BlzTriggerRegisterPlayerKeyEvent(trgKey_W, p.BlzPlayer, OSKEY_W, 0, true);
                BlzTriggerRegisterPlayerKeyEvent(trgKey_E, p.BlzPlayer, OSKEY_E, 0, true);
                BlzTriggerRegisterPlayerKeyEvent(trgKey_R, p.BlzPlayer, OSKEY_R, 0, true);
            }
            //TriggerAddAction(trgKey_Space, PlayerKeyDown_Space);
            //TriggerAddAction(trgKey_ESC, PlayerKeyDown_ESC);
            TriggerAddAction(trgKey_Q, PlayerKeyDown_Q);
            TriggerAddAction(trgKey_W, PlayerKeyDown_W);
            TriggerAddAction(trgKey_E, PlayerKeyDown_E);
            TriggerAddAction(trgKey_R, PlayerKeyDown_R);
        }

        public void PlayerKeyDown_Q()
        {
            TryUpgradeStructure(0);
        }

        public void PlayerKeyDown_W()
        {
            TryUpgradeStructure(1);
        }

        public void PlayerKeyDown_E()
        {
            TryUpgradeStructure(2);
        }

        public void PlayerKeyDown_R()
        {
            TryUpgradeStructure(3);
        }

        static public void TryUpgradeStructure(int hotkeyType)
        {
            if (!MapInit.InitDone) return;
            var p = GetTriggerPlayer();
            group g = CreateGroup();
            GroupEnumUnitsSelected(g, p, null);
            ForGroupBJ(g, () =>
            {
                unit u = GetEnumUnit();
                player owner = GetOwningPlayer(u);
                PlayerInfo pInfoOwner = PlayerInfo.FromBlzPlayer(owner);
                bool controlled = owner == p || (!IsUnitEnemy(u, p) && pInfoOwner != null && (!pInfoOwner.Active || pInfoOwner.AFK));
                if (!controlled || General.IsUnitMissleOrDummy(u) || !UnitAlive(u) || !IsUnitType(u, UNIT_TYPE_STRUCTURE)) return;
                int id = GetUnitTypeId(u);
                int upgradeID = 0;
                if (hotkeyType == 0) ID3.StructureUpgradesTo_Q.TryGetValue(id, out upgradeID);
                if (hotkeyType == 1) ID3.StructureUpgradesTo_W.TryGetValue(id, out upgradeID);
                if (hotkeyType == 2) ID3.StructureUpgradesTo_E.TryGetValue(id, out upgradeID);
                if (hotkeyType == 3) ID3.StructureUpgradesTo_R.TryGetValue(id, out upgradeID);
                if (upgradeID > 0)
                {
                    int goldCost = GetUnitGoldCost(upgradeID);
                    if (GetPlayerState(owner, PLAYER_STATE_RESOURCE_GOLD) < goldCost) return;
                    IssueImmediateOrderById(u, 851976);
                    IssueImmediateOrderById(u, upgradeID);
                }
            });
            DestroyGroup(g);
        }

        /*public void PlayerKeyDown_Space()
        {
            if (!MapInit.InitDone) return;
            var p = GetTriggerPlayer();
            int pid = GetPlayerId(p);
            PlayerInfo pInfo = PlayerInfo.Players[pid];
            pInfo.ResetCamDistance();
            if (pInfo.BlzBuilder != null)
            {
                SelectUnitForPlayerSingle(pInfo.BlzBuilder, p);
                SetCameraQuickPositionForPlayer(p, GetUnitX(pInfo.BlzBuilder), GetUnitY(pInfo.BlzBuilder));
                SetCameraPositionForPlayer(p, GetUnitX(pInfo.BlzBuilder), GetUnitY(pInfo.BlzBuilder));
            }
        }*/

        public void PlayerKeyDown_ESC()
        {
            if (!MapInit.InitDone) return;
            var p = GetTriggerPlayer();
            if (Modes.Active && p == Modes.ModeSelectionPlayer.BlzPlayer)
            {
                Modes.ApplyDefaultModes(true);
            }

            if (General.DebugMode)
            {
                if (p == Modes.ModeSelectionPlayer.BlzPlayer && !Modes.Active)
                {
                    //DEBUG STUFF
                    for (int i = 0; i < 5; i++)
                    {
                        //CreateUnit(PlayerInfo.Players[3].BlzPlayer, FourCC("o006"), PlayerConstants.CastleEast.X, PlayerConstants.CastleEast.Y, 0f);
                        //unit u = CreateUnit(PlayerInfo.Players[3].BlzPlayer, FourCC("hfoo"), PlayerConstants.CastleWest.X, PlayerConstants.CastleWest.Y, 0f);
                        //unit u = CreateUnit(PlayerInfo.Players[3].BlzPlayer, FourCC("h016"), PlayerConstants.CastleWest.X, PlayerConstants.CastleWest.Y, 0f);
                        //CreateUnit(PlayerInfo.Players[3].BlzPlayer, FourCC("e000"), 1000, 0, 0f);
                        //UnitInfo info = UnitInfo.RegisterNewUnit(u);
                        //UnitInfo.AddUnitToTargetingLists(info);
                    }
                    //CreateUnit(PlayerInfo.Players[3].BlzPlayer, FourCC("n02A"), PlayerConstants.CastleEast.X, PlayerConstants.CastleEast.Y, 0f);
                    CreateUnit(PlayerInfo.Players[0].BlzPlayer, FourCC("h05R"), -4800, 1000, 0f); //building
                    CreateUnit(PlayerInfo.Players[0].BlzPlayer, FourCC("h05R"), -4800, 1000, 0f); //building
                    CreateUnit(PlayerInfo.Players[0].BlzPlayer, FourCC("h05R"), -4800, 1000, 0f); //building
                    CreateUnit(PlayerInfo.Players[3].BlzPlayer, FourCC("h05I"), 4800, 1000, 0f); //building
                    //CreateUnit(PlayerInfo.Players[3].BlzPlayer, ID2.FrostLauncher2, 4800, 1000, 0f); //building
                    //CreateUnit(PlayerInfo.Players[3].BlzPlayer, ID2.FrostLauncher2, 4800, 1000, 0f); //building
                    CreateUnit(PlayerInfo.Players[3].BlzPlayer, ID.TowerRuin, 4800, 1000, 0f); //building
                    //SetUnitManaBJ(CreateUnit(PlayerInfo.Players[3].BlzPlayer, ID.NagaPyramid, 4800, 1000, 0f), 20); //building
                    SetPlayerState(PlayerInfo.Players[0].BlzPlayer, PLAYER_STATE_RESOURCE_GOLD, 9999);
                    SetPlayerState(PlayerInfo.Players[0].BlzPlayer, PLAYER_STATE_RESOURCE_LUMBER, 9999);
                    SetPlayerState(PlayerInfo.Players[0].BlzPlayer, PLAYER_STATE_RESOURCE_FOOD_CAP, 9);


                    unit st = CreateUnit(PlayerInfo.Players[3].BlzPlayer, FourCC("h049"), 5575f, 1928f, 0f);
                    IssueImmediateOrderById(st, ID.StructureTrainUnit[GetUnitTypeId(st)]);
                    unit st2 = CreateUnit(PlayerInfo.Players[3].BlzPlayer, FourCC("h03U"), 5725f, 1825f, 0f);
                    IssueImmediateOrderById(st2, ID.StructureTrainUnit[GetUnitTypeId(st2)]);
                    unit st3 = CreateUnit(PlayerInfo.Players[3].BlzPlayer, FourCC("h03K"), 5831f, 1680f, 0f);
                    IssueImmediateOrderById(st3, ID.StructureTrainUnit[GetUnitTypeId(st3)]);
                    unit st4 = CreateUnit(PlayerInfo.Players[3].BlzPlayer, FourCC("h03K"), 5983f, 1551f, 0f);
                    IssueImmediateOrderById(st4, ID.StructureTrainUnit[GetUnitTypeId(st4)]);
                    unit st5 = CreateUnit(PlayerInfo.Players[3].BlzPlayer, FourCC("h021"), 5967f, 1918f, 0f);
                    IssueImmediateOrderById(st5, ID.StructureTrainUnit[GetUnitTypeId(st5)]);
                    Sync.SyncBuilding(st, st3);
                    Sync.SyncBuilding(st2, st3);
                    //unit st4 = CreateUnit(PlayerInfo.Players[3].BlzPlayer, FourCC("h048"), 5850f, 1240f, 0f);
                    //unit st5 = CreateUnit(PlayerInfo.Players[3].BlzPlayer, FourCC("h03O"), 5850f, 1440f, 0f);


                    //unit b = CreateUnit(PlayerInfo.Players[0].BlzPlayer, ID.ShrineOfDestruction, -5850f, 640f, 0f);
                    //SetUnitManaPercentBJ(b, 80);
                    //CreateUnit(PlayerInfo.Players[0].BlzPlayer, FourCC("u00I"), -5550f, 640f, 0f); //Cast Dummy

                    //CreateUnit(PlayerInfo.Players[4].BlzPlayer, FourCC("h02N"), 5850f, 640f, 0f); //Serpent
                    //CreateUnit(PlayerInfo.Players[4].BlzPlayer, FourCC("n024"), 0f, 0f, 0f); //Adamant
                    //CreateUnit(PlayerInfo.Players[4].BlzPlayer, FourCC("n027"), 0f, 0f, 0f); //Annihilator

                    unit sh = CreateUnit(PlayerInfo.Players[0].BlzPlayer, ID3.Shredder, -5850f, 640f, 0f);
                    UnitInfo info = UnitInfo.RegisterNewUnit(sh);
                    UnitInfo.AddUnitToTargetingLists(info);
                    sh = CreateUnit(PlayerInfo.Players[0].BlzPlayer, ID3.Shredder, -5850f, 640f, 0f);
                    info = UnitInfo.RegisterNewUnit(sh);
                    UnitInfo.AddUnitToTargetingLists(info);
                    sh = CreateUnit(PlayerInfo.Players[0].BlzPlayer, ID3.Shredder, -5850f, 640f, 0f);
                    info = UnitInfo.RegisterNewUnit(sh);
                    UnitInfo.AddUnitToTargetingLists(info);
                    CreateUnit(PlayerInfo.Players[0].BlzPlayer, FourCC("e006"), -5850f, 640f, 0f);
                    CreateUnit(PlayerInfo.Players[0].BlzPlayer, FourCC("e006"), -5850f, 640f, 0f);
                    CreateUnit(PlayerInfo.Players[0].BlzPlayer, FourCC("e006"), -5850f, 640f, 0f);

                    //UnitAddAbility(CreateUnit(PlayerInfo.Players[0].BlzPlayer, FourCC("h03R"), -5850f, 640f, 0f), ID.AbilityObeliskElementsDummy2);
                }
            }
        }
    }
}
