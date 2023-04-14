using System;
using System.Collections.Generic;
using War3Map.Template.Common.Constants;
using System.Numerics;
using static War3Api.Common;
using static War3Api.Blizzard;

namespace War3Map.Template.Source
{
    class Board
    {
        
        static protected multiboard mb = null;
        static protected timer SecondTimer = null;
        static protected int TimeElapsed = 0;

        static protected multiboarditem iTimer = null;
        static protected multiboarditem iVictories = null;
        static protected multiboarditem iRSWest = null;
        static protected multiboarditem iRSEast = null;
        static protected multiboarditem iPlGold1 = null;
        static protected multiboarditem iPlWood1 = null;
        static protected multiboarditem iPlGold2 = null;
        static protected multiboarditem iPlWood2 = null;
        static protected string RSStringWest = "";
        static protected string RSStringEast = "";
        
        static public void NewRound()
        {
            if (mb == null)
            {
                CreateBoard();
            }
            TimeElapsed = 0;
        }

        static public void UpdateVictoryDisplay(int VictoriesEast, int VictoriesWest)
        {
            if (iVictories == null) return;
            string colorWest = (VictoriesWest >= Modes.NumRounds - 1) ? "|cffff0000" : "|cffffcc00";
            string colorEast = (VictoriesEast >= Modes.NumRounds - 1) ? "|cffff0000" : "|cffffcc00";
            MultiboardSetItemValue(iVictories, "West: "+ colorWest + VictoriesWest+ "|r vs. East: "+ colorEast + VictoriesEast+"|r");
        }
        
        static public void UpdateRescueStrikeDisplay()
        {
            if (iRSWest == null || iRSEast == null) return;
            RSStringEast = "";
            RSStringWest = "";
            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                if (PlayerInfo.Players[i].Involved && PlayerInfo.Players[i].BlzBuilder != null)
                {
                    if (GetUnitAbilityLevel(PlayerInfo.Players[i].BlzBuilder, ID.AbilityBuilderRescueStrike) > 0)
                    {
                        if (i < 3)
                        {
                            RSStringWest += PlayerInfo.Players[i].PlayerColor + "R|r";
                        }
                        else
                        {
                            RSStringEast += PlayerInfo.Players[i].PlayerColor + "R|r";
                        }
                    }
                }
            }
            MultiboardSetItemValue(iRSWest, "Strikes: ");
            MultiboardSetItemValue(iRSEast, "West: " + RSStringWest + "   East: " + RSStringEast);
        }

        static public void Restore()
        {
            General.InvokeDelayed(() =>
            {
                if (mb != null)
                {
                    MultiboardDisplay(mb, false);
                    MultiboardDisplay(mb, true);
                }
            }, 0.1f);
        }
        
        static public void OnSecondTimer()
        {
            TimeElapsed++;
            if (iTimer == null) return;
            int sec = TimeElapsed % 60;
            string secstr = sec < 10 ? ("0" + sec) : ("" + sec);
            MultiboardSetItemValue(iTimer, (TimeElapsed / 60) + ":" + secstr);

            //Update ally resources
            player localplayer = GetLocalPlayer();
            int localpid = GetPlayerId(localplayer);
            int startIndex;
            int stopIndex;
            if (localpid < 3)
            {
                startIndex = 0;
                stopIndex = 3;
            }
            else
            {
                startIndex = 3;
                stopIndex = PlayerInfo.NumPlayers;
            }
            int allyIndex = 0;
            for (int i = startIndex; i < stopIndex; i++)
            {
                if (i != localpid && PlayerInfo.Players[i].Involved)
                {
                    string controlText = (PlayerInfo.Players[i].Active && !PlayerInfo.Players[i].AFK) ? ("|r  " + PlayerInfo.Players[i].PlayerColor + PlayerInfo.Players[i].Name.Substring(0, 9) + "|r") : ("|r  |cff00ff00CONTROL|r " + PlayerInfo.Players[i].PlayerColor + PlayerInfo.Players[i].Name.Substring(0, 1) + "|r");
                    MultiboardSetItemValue(allyIndex == 0 ? iPlGold1 : iPlGold2, "|cffffcc00" + GetPlayerState(PlayerInfo.Players[i].BlzPlayer, PLAYER_STATE_RESOURCE_GOLD) + "|r");
                    MultiboardSetItemValue(allyIndex == 0 ? iPlWood1 : iPlWood2, "|c0000c850" + GetPlayerState(PlayerInfo.Players[i].BlzPlayer, PLAYER_STATE_RESOURCE_LUMBER) + controlText);
                    allyIndex++;
                }
            }
        }

        static public void UpdateTitle()
        {
            if (mb != null)
            {
                MultiboardSetTitleText(mb, Modes.GetShortModeString());
                MultiboardDisplay(mb, false);
                MultiboardDisplay(mb, true);
            }
        }

        static public void CreateBoard()
        {
            if (mb != null)
            {
                DestroyMultiboard(mb);
            }
            if (SecondTimer != null)
            {
                DestroyTimer(SecondTimer);
            }
            mb = CreateMultiboard();
            //MultiboardSetTitleText(mb, "|cfffc7500Castle Fight Corrupted 0.08|r");
            MultiboardSetTitleText(mb, Modes.GetShortModeString());
            MultiboardSetRowCount(mb, 4);
            MultiboardSetColumnCount(mb, 2);
            MultiboardSetItemsStyle(mb, true, false);
            SecondTimer = CreateTimer();
            TimerStart(SecondTimer, 1f, true, OnSecondTimer);
            iVictories = MultiboardGetItem(mb, 0, 1);
            iTimer = MultiboardGetItem(mb, 0, 0);
            iRSWest = MultiboardGetItem(mb, 1, 0);
            iRSEast = MultiboardGetItem(mb, 1, 1);

            iPlGold1 = MultiboardGetItem(mb, 2, 0);
            iPlWood1 = MultiboardGetItem(mb, 2, 1);
            iPlGold2 = MultiboardGetItem(mb, 3, 0);
            iPlWood2 = MultiboardGetItem(mb, 3, 1);
            MultiboardSetItemWidth(iTimer, 0.05f);
            MultiboardSetItemWidth(iRSWest, 0.05f);
            MultiboardSetItemWidth(iVictories, 0.12f);
            MultiboardSetItemWidth(iRSEast, 0.12f);
            MultiboardSetItemWidth(iPlGold1, 0.05f);
            MultiboardSetItemWidth(iPlWood1, 0.12f);
            MultiboardSetItemWidth(iPlGold2, 0.05f);
            MultiboardSetItemWidth(iPlWood2, 0.12f);
            MultiboardSetItemStyle(iPlGold1, true, true);
            MultiboardSetItemStyle(iPlWood1, true, true);
            MultiboardSetItemStyle(iPlGold2, true, true);
            MultiboardSetItemStyle(iPlWood2, true, true);
            MultiboardSetItemIcon(iPlGold1, @"UI\Feedback\Resources\ResourceGold.blp");
            MultiboardSetItemIcon(iPlGold2, @"UI\Feedback\Resources\ResourceGold.blp");
            MultiboardSetItemIcon(iPlWood1, @"UI\Feedback\Resources\ResourceLumber.blp");
            MultiboardSetItemIcon(iPlWood2, @"UI\Feedback\Resources\ResourceLumber.blp");

            MultiboardDisplay(mb, false);
            MultiboardDisplay(mb, true);
            UpdateRescueStrikeDisplay();
        }
    }
}
