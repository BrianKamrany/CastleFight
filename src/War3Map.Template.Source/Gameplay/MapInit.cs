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
            TriggerRegisterTimerEvent(trgModeSelectionEnd, 15f, false);
            TriggerAddAction(trgModeSelectionEnd, TimeElapsedModeSelection);

            //We can do this in map init already - it must come first anyways
            General.Initialize();

            quest q = CreateQuestBJ(bj_QUESTTYPE_REQ_DISCOVERED, "", "", @"ReplaceableTextures\CommandButtons\BTNSorceressMaster.blp");
            QuestSetTitle(q, "Credits");
            QuestSetIconPath(q, @"ReplaceableTextures\CommandButtons\BTNSorceressMaster.blp");
            QuestSetDescription(q, "\n" + //<<-- Tell something about your authorship here and leave the following credits unchanged please.
                "CFC up to version 0.71 was made by |cffffcc00SirGorash|r aka |cffffcc00kleinerhauck|r, as a fork of EU 2.0.41. |cffffcc00www.christopherhauck.de|r\n" +
                "The original Castle Fight was made by |cffffcc00gex|r aka |cffffcc00gekko|r.\n" +
                "|cffffcc00Sunus|r made a different kind of unit sync system, ulti builder and some (legendary) units." +
                "|cffffcc00Natac|r made the corrupted race." +
                "|cffffcc00sushi159|r made the nature race." +
                "|cffffcc00Vam-pirrr, K_O_S, Elf_Stratigo, sushi159|r made the elemental race." +
                "|cffffcc00wTc[JediMaster]|r ported the map to Reforged.\n\n" +
                "|cffffcc00Inna-Vjuzhanina|r painted the beautiful Dragon Queen image.\n" +
                "|cffffcc00Drake53|r for enabling use of C#.\n" +
                "Sacrifice and light spear effects by |cffffcc00Vinz|r.\n" +
                "Chimaera Statue by |cffffcc00Hexus|r.\n" +
                "Thanks to the |cffffcc00www.hiveworkshop.com|r community and the host |cffffcc00Ralle|r.");

            q = CreateQuestBJ(bj_QUESTTYPE_REQ_DISCOVERED, "", "", @"ReplaceableTextures\CommandButtons\BTNSorceressMaster.blp");
            QuestSetTitle(q, "Changes CF Corrupted");
            QuestSetIconPath(q, @"ReplaceableTextures\CommandButtons\BTNSorceressMaster.blp");
            QuestSetDescription(q, "Please report bugs on hiveworkshop.com\n" +
                "I, SirGorash, made this version, because all others ones have some issues (stun totem lag and lack of balancing, in my opinion).\n" +
                "I re-implemented everything, based on the terrain and object data. Doing so, some things changed.\n" +
                "Somestimes because I didn't have the original code to look at, sometimes because I wanted a different solution.\n" +
                "This is the (incomplete?) list of changes:\n" +
                "- Added statues of gods, which can be used to buff your units by sacrificing others. The goal here is to reduce the number of units in late game and provide some interesting new choices.\n" +
                "- Sync: Unit production is not aborted. Instead trained units are stashed. Can sync to faster spawns.\n" +
                "- Stasis Totem: Fixed lag. Not 100% stun anymore, but extreme slow.\n" +
                "- Elemental Tower: Different kind of attack and spell.\n" +
                "- Linker: Life power of all allied units is distributed evenly over the whole map.\n" +
                "- Fire Elementals: Splits into lesser elemental only, uses mana.\n" +
                "- Mushroom: Damage reduced from 200 to 130.\n" +
                "- World Freezer: Spawns 5 orbs instead of 3. They usually fly through the castle entrances now.\n" +
                "- Frost Launcher: Only lvl 2 damages buildings and still only freezes one building.\n" +
                "- Goliath: Replaced by completely different unit.\n" +
                "- Master of Elements: Slightly different unit.\n" +
                "- Twins: Removed (for now).\n" +
                "- Warlock: 15sec cooldown instead of 12.\n" +
                "- Ancient Keeper: Spawns treants without trees. Dispels only single target.\n" +
                "- Naga Guardians: Have no mana.\n" +
                "- Artillery: Costs 1000 lumber instead of 360 and deals 50 less damage.\n" +
                "- Repair Rune: Available every 150sec instead of 180sec.\n" +
                "- Well of Pain: Additionally stuns for 1 second.\n" +
                "- Bear Hibernation: Becomes invulnerable, casts Howl when escaping.\n" +
                "- Removed Power of Earth and Energy Burst abilities, instead +10 damage/sec.\n" +
                "- Power plant adds 50% spell damage reduction to nearby structures instead of buff immunity.\n" +
                "- Taxes are calculated differently.\n" +
                "- You can upgrade structures with hotkeys, even if they are currently training.\n" +
                "");

            q = CreateQuestBJ(bj_QUESTTYPE_OPT_DISCOVERED, "", "", @"ReplaceableTextures\CommandButtons\BTNSorceressMaster.blp");
            QuestSetTitle(q, "Game Modes");
            QuestSetDescription(q, "When the game starts, the first active player can choose modes for the game by typing them in.\n" +
                "If no modes are typed in, the default is: -rr2 -ur -gld35 (just press ESC)\n" +
                "|cffffcc00-rrX|r: Random races, X = number of victories required.\n" +
                "|cffffcc00-prX|r: Pick races, X = number of victories required.\n" +
                "|cffffcc00-ur|r: Unique races.\n" +
                "|cffffcc00-artillery|r: Artillery, frost launcher, and shrine of destruction.\n" +
                "|cffffcc00-treasurebox|r: Treasure boxes.\n" +
                "|cffffcc00-statues|r: Sacrificial statues.\n" +
                "|cffffcc00-banX|r: Players can ban races. X bans per side.\n" +
                "|cffffcc00-gldXX|r: Round-time limit. XX = minutes.\n" +
                "|cffffcc00-itXX|r: Income interval. XX = seconds.\n" +
                "|cffffcc00-srgXX|r: Starting gold.\n" +
                "|cffffcc00-srlXX|r: Starting lumber.\n" +
                "|cffffcc00-sruXX|r: Starting legendary limit.\n" +
                "|cffffcc00-bltiX|r: All players get the ultimate builder. X = number of victories required.\n" +
                "|cffffcc00-hu|r: Ultimate builder information is hidden for enemies.\n" +
                "|cffffcc00-skip|r: Skip the remaining waiting time & begin game.\n" +
                "|cffffcc00-mp2|r: Add one player on both sides (team controlled).\n" +
                "|cffffcc00-mp3|r: Add two players on both sides (team controlled).\n" +
                "|cffffcc00-addwestX|r: Add X players on west side (team controlled).\n" +
                "|cffffcc00-addeastX|r: Add X players on east side (team controlled).\n" +
                "");

            q = CreateQuestBJ(bj_QUESTTYPE_OPT_DISCOVERED, "", "", @"ReplaceableTextures\CommandButtons\BTNSorceressMaster.blp");
            QuestSetTitle(q, "Other Commands");
            QuestSetDescription(q, "Every player can use these commands:\n" +
                "Press |cffffcc00Space|r or type |cffffcc00-cam|r: Cam reset.\n" +
                "|cffffcc00-afk|r: Allies get control over your builder until you click.\n" +
                "|cffffcc00-sync|r: Toggle sync messages (default: off).\n" +
                "|cffffcc00-xr|r: Vote for an extra round. (Still works after victory.)\n" +
                "|cffffcc00-draw|r: Vote for ending the round early (no winner).\n" +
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
        }

        public void TimeElapsedOne()
        {
            SetMapFlag(MAP_LOCK_RESOURCE_TRADING, true);
            SetGameSpeed(MAP_SPEED_FASTEST);
            EnableMinimapFilterButtons(false, false);
            SetCreepCampFilterState(false);
            SetTimeOfDay(12);
            SuspendTimeOfDay(true);
            InitDone = true;
            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                if (PlayerInfo.Players[i].Active)
                {
                    Modes.ModeSelectionPlayer = PlayerInfo.Players[i];
                    General.MsgAll(PlayerInfo.Players[i].PlayerColor + PlayerInfo.Players[i].Name + "|r may now select game modes, for example: -rr2 -na -ban1 -ur");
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
                Modes.CreateFloatingText();
                Round.Instance.StartNextRound();
            }
        }
    }
}
