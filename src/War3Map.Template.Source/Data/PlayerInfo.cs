using static War3Api.Common;
using static War3Api.Blizzard;
using War3Map.Template.Common.Constants;
using System.Collections.Generic;

namespace War3Map.Template.Source
{
    class PlayerInfo
    {
        static public int NumPlayers = 0;
        static public int NumActivePlayers = 0;
        static public int NumInvolvedPlayers = 0;
        static public PlayerInfo[] Players;
        //static public bool TaxCurrentlyActive = false;
        //static public bool CurrentlyReceivingIncome = false;
        static protected trigger TriggerGoldChanged;
        static public float AFKTimeoutSeconds = 120f;

        public string Name;
        public bool Active; //Not true if player left the game.
        public bool Involved; //True if player left, but still has a builder, which is controlled by allies.
        public bool AFK = false; //When mouse wasn't clicked for a while.
        public bool DisplaySyncMsg = true;
        public bool VotedXR = false;
        public bool VotedDraw = false;
        public float LastClickGameTime = 0f;
        public bool HasBannedRace;
        public bool HasSelectedRace;
        public bool TeamWest;
        public player BlzPlayer;
        public string PlayerColor;
        public int PlayerColorR;
        public int PlayerColorG;
        public int PlayerColorB;
        //public int LastIncomeUntaxed = 0;
        public int LastIncomeTaxed = 0;
        //protected int PreviousGoldState = 0;

        public int BuilderSelected = 0;
        public int lastBuilderSelected = -1;
        public unit BlzBuilder = null;
        public float income;
        public int NumTreasureBoxes = 0;

        public List<int> UltiIdsAvailToBuild = new List<int>();
        public List<image> UltiInfoImages = new List<image>();
        public texttag UltiInfoText = null;
        public fogmodifier UltiVisibility = null;

        static public void Initialize()
        {
            NumPlayers = PlayerConstants.PlayerSlotCount; //GetPlayers();
            Players = new PlayerInfo[NumPlayers];
            NumInvolvedPlayers = 0;
            TriggerGoldChanged = CreateTrigger();
            for (int pid = 0; pid < NumPlayers; pid++)
            {
                Players[pid] = new PlayerInfo(Player(pid));
                Players[pid].Active = GetPlayerSlotState(Players[pid].BlzPlayer) == PLAYER_SLOT_STATE_PLAYING && GetPlayerController(Players[pid].BlzPlayer) == MAP_CONTROL_USER;
                Players[pid].Involved = GetPlayerSlotState(Players[pid].BlzPlayer) != PLAYER_SLOT_STATE_EMPTY && (GetPlayerController(Players[pid].BlzPlayer) == MAP_CONTROL_USER || GetPlayerController(Players[pid].BlzPlayer) == MAP_CONTROL_COMPUTER);
                if (Players[pid].Involved)
                {
                    NumInvolvedPlayers++;
                    TriggerRegisterPlayerStateEvent(TriggerGoldChanged, Players[pid].BlzPlayer, PLAYER_STATE_RESOURCE_GOLD, GREATER_THAN, 0f);
                }
                Players[pid].TeamWest = pid < NumPlayers / 2;
                Players[pid].ResetCamDistance();
                BlzSetMousePos(960, 540);
                //Doesn't work (in order to disable AI control), as everything else doesn't:
                //if (GetPlayerController(Players[pid].BlzPlayer) == MAP_CONTROL_COMPUTER)
                //{
                //    SetPlayerController(Players[pid].BlzPlayer, MAP_CONTROL_USER);
                //}
            }
            //TriggerAddAction(TriggerGoldChanged, OnPlayerReceivedGold);

            Players[0].PlayerColor = "|cffFF0303";
            Players[1].PlayerColor = "|c005555FF";
            Players[2].PlayerColor = "|cff00ebff";
            Players[3].PlayerColor = "|c00700081";
            Players[4].PlayerColor = "|c00FFFC01";
            Players[5].PlayerColor = "|c00fEBA0E";

            Players[0].PlayerColorR = 255;
            Players[1].PlayerColorR = 5;
            Players[2].PlayerColorR = 0;
            Players[3].PlayerColorR = 112;
            Players[4].PlayerColorR = 255;
            Players[5].PlayerColorR = 254;

            Players[0].PlayerColorG = 3;
            Players[1].PlayerColorG = 5;
            Players[2].PlayerColorG = 235;
            Players[3].PlayerColorG = 0;
            Players[4].PlayerColorG = 252;
            Players[5].PlayerColorG = 186;

            Players[0].PlayerColorB = 3;
            Players[1].PlayerColorB = 255;
            Players[2].PlayerColorB = 255;
            Players[3].PlayerColorB = 129;
            Players[4].PlayerColorB = 1;
            Players[5].PlayerColorB = 14;

            UpdateNumActivePlayers();

            for (int pid = 0; pid < NumPlayers; pid++)
            {
                if (Players[pid].Involved && !Players[pid].Active)
                {
                    Players[pid].UpdateAllyControl(true);
                }
            }
        }

        //Call only before the first round/race selection started! (mp2)
        public void SetPlayerInvolved()
        {
            if (!Involved)
            {
                Involved = true;
                NumInvolvedPlayers++;
                TriggerRegisterPlayerStateEvent(TriggerGoldChanged, BlzPlayer, PLAYER_STATE_RESOURCE_GOLD, GREATER_THAN, 0f);
            }
        }

        public PlayerInfo(player BlzPlayer)
        {
            this.BlzPlayer = BlzPlayer;
            this.Name = GetPlayerName(BlzPlayer);
        }

        /*static public void ResetCamForAllPlayers(float? OverrideX = null, float? OverrideY = null)
        {
            if (OverrideX.HasValue && OverrideY.HasValue)
            {
                SetCameraPosition(OverrideX.Value, OverrideY.Value);
            }
            SetCameraField(CAMERA_FIELD_TARGET_DISTANCE, 2000f, 0f);
        }*/

        public void ResetCamDistance(float distance = 2000f)
        {
            SetCameraFieldForPlayer(BlzPlayer, CAMERA_FIELD_TARGET_DISTANCE, distance, 0f);
        }

        static public PlayerInfo FromBlzPlayer(player BlzPlayer)
        {
            for (int pid = 0; pid < PlayerInfo.NumPlayers; pid++)
            {
                PlayerInfo p = PlayerInfo.Players[pid];
                if (p.BlzPlayer == BlzPlayer)
                {
                    return p;
                }
            }
            return null;
        }

        static public void UpdateNumActivePlayers()
        {
            NumActivePlayers = 0;
            for (int pid = 0; pid < PlayerInfo.NumPlayers; pid++)
            {
                PlayerInfo p = PlayerInfo.Players[pid];
                if (!p.Active)
                {
                    continue;
                }
                NumActivePlayers++;
            }
        }

        public void UpdateAllyControl(bool EnableFullControl)
        {
            if (EnableFullControl)
            {
                foreach (var pOther in PlayerInfo.Players)
                {
                    if (this != pOther && pOther.Active && GetPlayerAlliance(this.BlzPlayer, pOther.BlzPlayer, ALLIANCE_SHARED_VISION))
                    {
                        SetPlayerAlliance(this.BlzPlayer, pOther.BlzPlayer, ALLIANCE_SHARED_CONTROL, true);
                        SetPlayerAlliance(pOther.BlzPlayer, this.BlzPlayer, ALLIANCE_SHARED_CONTROL, true);
                        SetPlayerAlliance(this.BlzPlayer, pOther.BlzPlayer, ALLIANCE_SHARED_ADVANCED_CONTROL, true);
                        SetPlayerAlliance(pOther.BlzPlayer, this.BlzPlayer, ALLIANCE_SHARED_ADVANCED_CONTROL, true);
                    }
                }
            }
            else
            {
                foreach (var pOther in PlayerInfo.Players)
                {
                    if (this != pOther && pOther.Active && GetPlayerAlliance(this.BlzPlayer, pOther.BlzPlayer, ALLIANCE_SHARED_VISION))
                    {
                        SetPlayerAlliance(this.BlzPlayer, pOther.BlzPlayer, ALLIANCE_SHARED_CONTROL, false);
                        SetPlayerAlliance(pOther.BlzPlayer, this.BlzPlayer, ALLIANCE_SHARED_CONTROL, false);
                        SetPlayerAlliance(this.BlzPlayer, pOther.BlzPlayer, ALLIANCE_SHARED_ADVANCED_CONTROL, false);
                        SetPlayerAlliance(pOther.BlzPlayer, this.BlzPlayer, ALLIANCE_SHARED_ADVANCED_CONTROL, false);
                        SetPlayerAlliance(this.BlzPlayer, pOther.BlzPlayer, ALLIANCE_SHARED_VISION, true);
                        SetPlayerAlliance(pOther.BlzPlayer, this.BlzPlayer, ALLIANCE_SHARED_VISION, true);
                    }
                }
            }
        }

        /*static public void OnPlayerReceivedGold()
        {
            DisableTrigger(TriggerGoldChanged);
            player blzp = GetTriggerPlayer();
            PlayerInfo p = FromBlzPlayer(blzp);
            int newGoldState = GetPlayerState(blzp, PLAYER_STATE_RESOURCE_GOLD);
            //int diff = newGoldState - p.PreviousGoldState;
            //When diff is >= 10, construction was aborted, which should not be taxed!
            //TODO: Rescue strike can also provide more than 10 bounty - add temporary exception during RS cast
            if (TaxCurrentlyActive && diff > 0 && Modes.Taxes && (diff < 10 || CurrentlyReceivingIncome))
            {
                int taxToPayInt = R2I(diff * Round.Instance.CurrentTaxFactor / 100f);
                //General.Debug("tax paid: |cffffcc00" + taxToPayInt + "|r on income of |cffffcc00" + diff, 3f);
                AdjustPlayerStateBJ(-taxToPayInt, blzp, PLAYER_STATE_RESOURCE_GOLD);
            }
            p.PreviousGoldState = newGoldState;
            EnableTrigger(TriggerGoldChanged);
        }*/
    }
}
