using System;
using System.Collections.Generic;
using War3Map.Template.Common.Constants;
using static War3Api.Common;
using static War3Api.Blizzard;

namespace War3Map.Template.Source
{
    class MapInit
    {
        static public MapInit Instance = null;
        static public bool InitDone = false;

        timer ModeSelectionTimer;
        timerdialog ModeSelectionTimerDialog;

        public MapInit()
        {
            Instance = this;

            var trgElapsedZero = CreateTrigger();
            TriggerRegisterTimerEvent(trgElapsedZero, 0.1f, false);
            TriggerAddAction(trgElapsedZero, TimeElapsedZero);

            var trgInit = CreateTrigger();
            TriggerRegisterTimerEvent(trgInit, 0.2f, false);
            TriggerAddAction(trgInit, TimeElapsedOne);

            var trgModeSelectionEnd = CreateTrigger();
            TriggerRegisterTimerEvent(trgModeSelectionEnd, 20f, false);
            TriggerAddAction(trgModeSelectionEnd, TimeElapsedModeSelection);

            //We can do this in map init already - it must come first anyways
            General.Initialize();

            quest q = CreateQuestBJ(bj_QUESTTYPE_OPT_DISCOVERED, "", "", @"ReplaceableTextures\CommandButtons\BTNSorceressMaster.blp");
            QuestSetTitle(q, "Game Modes");
            QuestSetDescription(q, "When the game starts, the first active player can choose modes for the game by typing them in.\n" +
                "|cffffcc00-rrX|r: Random races, X = number of victories required.\n" +
                "|cffffcc00-prX|r: Pick races, X = number of victories required.\n" +
                "|cffffcc00-ur|r: Unique races.\n" +
                "|cffffcc00-ht|r: High taxes, recommended for -it8 and -it7.\n" +
                //"|cffffcc00-artillery|r: Artillery, frost launcher, and shrine of destruction.\n" +
                "|cffffcc00-treasurebox|r: Treasure boxes.\n" +
                "|cffffcc00-nomerc|r: No mercenaries.\n" +
                //"|cffffcc00-statues|r: Sacrificial statues.\n" +
                "|cffffcc00-banX|r: Players can ban races. X bans per side.\n" +
                "|cffffcc00-gldXX|r: Round-time limit. XX = minutes.\n" +
                "|cffffcc00-itXX|r: Income interval. XX = seconds.\n" +
                "|cffffcc00-srgXX|r: Starting gold.\n" +
                "|cffffcc00-srlXX|r: Starting lumber.\n" +
                "|cffffcc00-sruXX|r: Starting legendary limit.\n" +
                "|cffffcc00-ultiX|r: All players get the ultimate builder. X = number of victories required.\n" +
                "|cffffcc00-hu|r: Ultimate builder information is hidden for enemies.\n" +
                "|cffffcc00-skip|r: Skip the remaining waiting time & begin game.\n" +
                "|cffffcc00-desync|r: buildings cannot be synced.\n" +
                "|cffffcc00-ult|r: Enables the ultimate builder.\n" +
                "|cffffcc00-mp2|r: Add one player on both sides (team controlled).\n" +
                "|cffffcc00-mp3|r: Add two players on both sides (team controlled).\n" +
                "|cffffcc00-addwestX|r: Add X players on west side (team controlled).\n" +
                "|cffffcc00-addeastX|r: Add X players on east side (team controlled).\n" +
                "");

            q = CreateQuestBJ(bj_QUESTTYPE_OPT_DISCOVERED, "", "", @"ReplaceableTextures\CommandButtons\BTNSorceressMaster.blp");
            QuestSetTitle(q, "Other Commands");
            QuestSetDescription(q, "Every player can use these commands:\n" +
                "|cffffcc00-modes|r: Displays the game modes.\n" +
                "|cffffcc00-afk|r: Allies get control over your builder until you click.\n" +
                "|cffffcc00-zoomX|r: Changes the zoom of the battlefield camera.\n" +
                "|cffffcc00-sync|r: Toggle sync messages (default: on).\n" +
                "|cffffcc00-draw|r: Vote for ending the round early (no winner).\n" +
                "|cffffcc00-xr|r: Vote for an extra round.\n" +
                "|cffffcc00-builder|r: Selects all builders that you control.  Mp2 or Mp3 only.\n" +
                "|cffffcc00-clear|r or |cffffcc00-c|r: Clears messages on the screen.\n" +
                "|cffffcc00-color X|r: Changes the color of your units and buildings.  X = number between 1 and 24.\n" +
                "");
        }

        private void InitializeScripts()
        {
            PlayerInfo.Initialize();
            UnitInfo.Initialize();
            Buff.Initialize();
            TriggerCollection.InitializeAll();
        }

        public void TimeElapsedZero()
        {
            //CinematicFadeBJ(bj_CINEFADETYPE_FADEOUT, 0f, "ReplaceableTextures\\CameraMasks\\Black_mask.blp", 255f, 255f, 255f, 0f);
            InitializeScripts();

            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                fogmodifier temp = CreateFogModifierRect(PlayerInfo.Players[i].BlzPlayer, FOG_OF_WAR_VISIBLE, General.WholeMapRect, true, true);
                FogModifierStart(temp);
                FogModifierStop(temp);
                DestroyFogModifier(temp);
            }

            float duration = 14;
            General.MsgAll("Welcome to Castle Fight X!", duration);
            General.MsgAll(" ");
            General.MsgAll("Differences between X and EU/DE:", duration);
            General.MsgAll("1) Replaced syncing with stashing.  Units get stored in structures and then released.  Production is not lost!", duration);
            General.MsgAll("2) Structures can be upgraded using a hotkey.  No need to cancel production first!", duration);
            General.MsgAll("3) Added an unholy aura item.  Orb of Lightning now has global range!", duration);
            General.MsgAll("4) Added one legendary unit, one legendary special, and three new units.  More to come!", duration);
            General.MsgAll("5) Ultimate builders always roll 1 legendary unit, 1 legendary special, and 2 specials.", duration);
            General.MsgAll(" ");
            General.MsgAll(" ");
        }

        public void TimeElapsedOne()
        {
            SetMapFlag(MAP_LOCK_RESOURCE_TRADING, true);
            SetGameSpeed(MAP_SPEED_FASTEST);
            EnableMinimapFilterButtons(true, true);
            SetCreepCampFilterState(false);
            turnToDay();
            InitDone = true;
            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                if (PlayerInfo.Players[i].Active)
                {
                    Modes.ModeSelectionPlayer = PlayerInfo.Players[i];
                    General.MsgAll(PlayerInfo.Players[i].PlayerColor + PlayerInfo.Players[i].Name + "|r may now select game modes.");
                    break;
                }
            }
            Modes.Active = true;
            ModeSelectionTimer = CreateTimer();
            TimerStart(ModeSelectionTimer, 20, false, () => { TimeElapsedModeSelection(); });
            ModeSelectionTimerDialog = CreateTimerDialog(ModeSelectionTimer);
            TimerDialogSetTitle(ModeSelectionTimerDialog, "Mode Selection");
            TimerDialogDisplay(ModeSelectionTimerDialog, true);
            
            //Many dummies allows for more parasite casts at the same time it seems.
            CreateUnit(Player(PLAYER_NEUTRAL_AGGRESSIVE), ID.AutocastTargetDummy, PlayerConstants.SpawnEast.X, PlayerConstants.SpawnEast.Y, 0f);
            CreateUnit(Player(PLAYER_NEUTRAL_AGGRESSIVE), ID.AutocastTargetDummy, PlayerConstants.SpawnEast.X, PlayerConstants.SpawnEast.Y, 0f);
            CreateUnit(Player(PLAYER_NEUTRAL_AGGRESSIVE), ID.AutocastTargetDummy, PlayerConstants.SpawnEast.X, PlayerConstants.SpawnEast.Y, 0f);
            CreateUnit(Player(PLAYER_NEUTRAL_AGGRESSIVE), ID.AutocastTargetDummy, PlayerConstants.SpawnEast.X, PlayerConstants.SpawnEast.Y, 0f);
            CreateUnit(Player(PLAYER_NEUTRAL_AGGRESSIVE), ID.AutocastTargetDummy, PlayerConstants.SpawnEast.X, PlayerConstants.SpawnEast.Y, 0f);
            CreateUnit(Player(PLAYER_NEUTRAL_AGGRESSIVE), ID.AutocastTargetDummy, PlayerConstants.SpawnWest.X, PlayerConstants.SpawnWest.Y, 0f);
            CreateUnit(Player(PLAYER_NEUTRAL_AGGRESSIVE), ID.AutocastTargetDummy, PlayerConstants.SpawnWest.X, PlayerConstants.SpawnWest.Y, 0f);
            CreateUnit(Player(PLAYER_NEUTRAL_AGGRESSIVE), ID.AutocastTargetDummy, PlayerConstants.SpawnWest.X, PlayerConstants.SpawnWest.Y, 0f);
            CreateUnit(Player(PLAYER_NEUTRAL_AGGRESSIVE), ID.AutocastTargetDummy, PlayerConstants.SpawnWest.X, PlayerConstants.SpawnWest.Y, 0f);
            CreateUnit(Player(PLAYER_NEUTRAL_AGGRESSIVE), ID.AutocastTargetDummy, PlayerConstants.SpawnWest.X, PlayerConstants.SpawnWest.Y, 0f);
        }

        public void TimeElapsedModeSelection()
        {
            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                SetPlayerState(PlayerInfo.Players[i].BlzPlayer, PLAYER_STATE_GIVES_BOUNTY, 1);
                if (PlayerInfo.Players[i].TeamWest)
                {
                    FogModifierStart(CreateFogModifierRect(PlayerInfo.Players[i].BlzPlayer, FOG_OF_WAR_VISIBLE, General.WestMapRect, true, true));
                }
                else
                {
                    FogModifierStart(CreateFogModifierRect(PlayerInfo.Players[i].BlzPlayer, FOG_OF_WAR_VISIBLE, General.EastMapRect, true, true));
                }
                FogModifierStart(CreateFogModifierRect(PlayerInfo.Players[i].BlzPlayer, FOG_OF_WAR_VISIBLE, Rect(-General.MapSize, -General.MapSizeVertical, General.MapSize, -2100f), true, true));
                FogModifierStart(CreateFogModifierRect(PlayerInfo.Players[i].BlzPlayer, FOG_OF_WAR_VISIBLE, Rect(-General.MapSize, 2050f, General.MapSize, General.MapSizeVertical), true, true));
            }
            if (Modes.Active)
            {
                if (!Modes.AnyModesEntered)
                {
                    Modes.ApplyDefaultModes(false);
                }
                if (Modes.AllUlti)
                {
                    Modes.RandomRaces = true;
                    Modes.NumRaceBans = 0;
                    Modes.UniqueRaces = false;
                    Modes.noulti = false;
                }
                if (Modes.ExtraPlayersEast > 0)
                {
                    int toAdd = Modes.ExtraPlayersEast;
                    for (int i = 3; i < 6; i++)
                    {
                        if (toAdd > 0 && !PlayerInfo.Players[i].Involved)
                        {
                            toAdd--;
                            PlayerInfo.Players[i].SetPlayerInvolved();
                            PlayerInfo.Players[i].UpdateAllyControl(true);
                        }
                    }
                }
                if (Modes.ExtraPlayersWest > 0)
                {
                    int toAdd = Modes.ExtraPlayersWest;
                    for (int i = 0; i < 3; i++)
                    {
                        if (toAdd > 0 && !PlayerInfo.Players[i].Involved)
                        {
                            toAdd--;
                            PlayerInfo.Players[i].SetPlayerInvolved();
                            PlayerInfo.Players[i].UpdateAllyControl(true);
                        }
                    }
                }
                DestroyTimerDialog(ModeSelectionTimerDialog);
                DestroyTimer(ModeSelectionTimer);
                Modes.Active = false;
                //Modes.CreateFloatingText();
                Round.Instance.StartNextRound();
            }
        }

        public static void turnToNight()
        {
            General.InvokeDelayedHardcoded(new Action(() => {
                SetTimeOfDay(0);
                SuspendTimeOfDay(true);
            }));
        }

        public static void turnToDay()
        {
            General.InvokeDelayedHardcoded(new Action(() => {
                SetTimeOfDay(12.1f);
                SuspendTimeOfDay(true);
            }));
        }
    }
}
