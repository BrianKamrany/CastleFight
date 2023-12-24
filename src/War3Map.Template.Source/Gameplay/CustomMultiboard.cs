using System;
using System.Collections.Generic;
using War3Map.Template.Common.Constants;
using System.Numerics;
using static War3Api.Common;
using static War3Api.Blizzard;
using System.Drawing;

namespace War3Map.Template.Source
{
    class CustomMultiboard
    {
        protected static multiboard multiboard;
        protected static timer secondTimer;
        protected static multiboarditem roundTimer;
        protected static int timeRoundStarted;
        protected static multiboarditem westStrikes;
        protected static multiboarditem eastStrikes;
        protected static multiboarditem westIncome;
        protected static multiboarditem eastIncome;
        protected static multiboarditem westWins;
        protected static multiboarditem eastWins;
        protected static List<multiboarditem> secondPlayerResources;
        protected static List<multiboarditem> thirdPlayerResources;

        public static void NewRound()
        {
            if (multiboard != null)
                DestroyMultiboard(multiboard);

            multiboard = CreateMultiboard();

            if (secondTimer != null)
                DestroyTimer(secondTimer);

            secondTimer = CreateTimer();
            TimerStart(secondTimer, 0.5f, true, OnSecondTimer);
            timeRoundStarted = (int) Math.Ceiling(General.GetGameTime());

            secondPlayerResources = null;
            thirdPlayerResources = null;
            initializeBoard();
            Restore();
        }

        public static void UpdateTitle()
        {
            MultiboardSetTitleText(multiboard, generateTitle());
            Restore();
        }
        
        public static void OnSecondTimer()
        {
            int timeNow = (int) Math.Ceiling(General.GetGameTime());
            int elapsedTime = timeNow - timeRoundStarted;
            int seconds = elapsedTime % 60;
            string secondsString = (seconds < 10) ? ("0" + seconds) : ("" + seconds);
            MultiboardSetItemValue(roundTimer, (elapsedTime / 60) + ":" + secondsString);

            player localplayer = GetLocalPlayer();
            int localpid = GetPlayerId(localplayer);
            int[] others = getOtherPlayers(localpid);

            if (PlayerInfo.NumInvolvedPlayers >= 4 && secondPlayerResources != null)
            {
                PlayerInfo player2 = PlayerInfo.Players[others[0]];
                MultiboardSetItemValueColor(secondPlayerResources[0], player2.PlayerColorR, player2.PlayerColorG, player2.PlayerColorB, 1);
                MultiboardSetItemValue(secondPlayerResources[0], player2.Name);
                MultiboardSetItemValue(secondPlayerResources[1], GetPlayerState(player2.BlzPlayer, PLAYER_STATE_RESOURCE_GOLD) + "");
                MultiboardSetItemValue(secondPlayerResources[2], GetPlayerState(player2.BlzPlayer, PLAYER_STATE_RESOURCE_LUMBER) + "");
                MultiboardSetItemValue(secondPlayerResources[3], GetPlayerState(player2.BlzPlayer, PLAYER_STATE_RESOURCE_FOOD_USED) + "");

            }
            if (PlayerInfo.NumInvolvedPlayers == 6 && thirdPlayerResources != null)
            {
                PlayerInfo player3 = PlayerInfo.Players[others[1]];
                MultiboardSetItemValueColor(thirdPlayerResources[0], player3.PlayerColorR, player3.PlayerColorG, player3.PlayerColorB, 1);
                MultiboardSetItemValue(thirdPlayerResources[0], player3.Name);
                MultiboardSetItemValue(thirdPlayerResources[1], GetPlayerState(player3.BlzPlayer, PLAYER_STATE_RESOURCE_GOLD) + "");
                MultiboardSetItemValue(thirdPlayerResources[2], GetPlayerState(player3.BlzPlayer, PLAYER_STATE_RESOURCE_LUMBER) + "");
                MultiboardSetItemValue(thirdPlayerResources[3], GetPlayerState(player3.BlzPlayer, PLAYER_STATE_RESOURCE_FOOD_USED) + "");

            }
            Restore();
        }

        public static int[] getOtherPlayers(int localpid)
        {
            int[] array = new int[2];
            if (localpid == 0)
            {
                array[0] = 1;
                array[1] = 2;
            }
            else if (localpid == 1)
            {
                array[0] = 0;
                array[1] = 2;
            }
            else if (localpid == 2)
            {
                array[0] = 0;
                array[1] = 1;
            }
            else if (localpid == 3)
            {
                array[0] = 4;
                array[1] = 5;
            }
            else if (localpid == 4)
            {
                array[0] = 3;
                array[1] = 5;
            }
            else if (localpid == 5)
            {
                array[0] = 3;
                array[1] = 4;
            }
            return array;
        }

        public static void UpdateRescueStrikeDisplay()
        {
            int westStrikesCounter = 0;
            int eastStrikesCounter = 0;
            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                if (PlayerInfo.Players[i].Involved && PlayerInfo.Players[i].BlzBuilder != null)
                {
                    if (GetUnitAbilityLevel(PlayerInfo.Players[i].BlzBuilder, ID.AbilityBuilderDivineStrike) > 0)
                    {
                        if (PlayerInfo.Players[i].TeamWest)
                            westStrikesCounter++;
                        else
                            eastStrikesCounter++;
                    }
                }
            }

            string RSStringEast = "";
            string RSStringWest = "";
            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                if (PlayerInfo.Players[i].Involved && PlayerInfo.Players[i].BlzBuilder != null)
                {
                    if (GetUnitAbilityLevel(PlayerInfo.Players[i].BlzBuilder, ID.AbilityBuilderDivineStrike) > 0)
                    {
                        if (i < 3)
                        {
                            RSStringWest += PlayerInfo.Players[i].PlayerColor + "O|r";
                        }
                        else
                        {
                            RSStringEast += PlayerInfo.Players[i].PlayerColor + "O|r";
                        }
                    }
                }
            }

            MultiboardSetItemValue(westStrikes, westStrikesCounter != 0 ? RSStringWest + " (" + westStrikesCounter + ")" : "");
            MultiboardSetItemValue(eastStrikes, eastStrikesCounter != 0 ? RSStringEast + " (" + eastStrikesCounter + ")" : ""); //|cFFff00000|r
            Restore();
        }

        public static void updateIncomeDisplay(int incomeWest, int incomeEast)
        {
            MultiboardSetItemValue(westIncome, incomeWest + "");
            MultiboardSetItemValue(eastIncome, incomeEast + "");
            Restore();
        }

        public static void UpdateVictoryDisplay(int VictoriesWest, int VictoriesEast)
        {
            MultiboardSetItemValue(westWins, VictoriesWest + "");
            MultiboardSetItemValue(eastWins, VictoriesEast + "");
            Restore();
        }

        private static List<multiboarditem> initializePlayerResources(int row, float width, float endWidth)
        {
            List < multiboarditem > resources = new List<multiboarditem>();

            //PlayerInfo playerInfo = PlayerInfo.Players[i + 1];

            MultiboardSetItemWidth(MultiboardGetItem(multiboard, row, 0), width);
            MultiboardSetItemWidth(MultiboardGetItem(multiboard, row, 1), width);
            MultiboardSetItemWidth(MultiboardGetItem(multiboard, row, 2), width);
            MultiboardSetItemWidth(MultiboardGetItem(multiboard, row, 3), endWidth);

            //MultiboardSetItemValueColor(MultiboardGetItem(multiboard, row, 0), playerInfo.PlayerColorR, playerInfo.PlayerColorG, playerInfo.PlayerColorB, 1);
            //MultiboardSetItemValue(MultiboardGetItem(multiboard, row, 0), playerInfo.Name);
            MultiboardSetItemIcon(MultiboardGetItem(multiboard, row, 1), @"UI\Feedback\Resources\ResourceGold.blp");
            //MultiboardSetItemValue(MultiboardGetItem(multiboard, row, 1), "1247");
            MultiboardSetItemStyle(MultiboardGetItem(multiboard, row, 1), true, true);
            MultiboardSetItemIcon(MultiboardGetItem(multiboard, row, 2), @"UI\Feedback\Resources\ResourceLumber.blp");
            //MultiboardSetItemValue(MultiboardGetItem(multiboard, row, 2), "1405");
            MultiboardSetItemStyle(MultiboardGetItem(multiboard, row, 2), true, true);
            MultiboardSetItemIcon(MultiboardGetItem(multiboard, row, 3), @"UI\Feedback\Resources\ResourceManaStone.blp");
            //MultiboardSetItemValue(MultiboardGetItem(multiboard, row, 3), "0");
            MultiboardSetItemStyle(MultiboardGetItem(multiboard, row, 3), true, true);

            resources.Add(MultiboardGetItem(multiboard, row, 0));
            resources.Add(MultiboardGetItem(multiboard, row, 1));
            resources.Add(MultiboardGetItem(multiboard, row, 2));
            resources.Add(MultiboardGetItem(multiboard, row, 3));

            return resources;
        }

        public static void Restore()
        {
            General.InvokeDelayed(() =>
            {
                if (multiboard != null)
                {
                    MultiboardDisplay(multiboard, false);
                    MultiboardDisplay(multiboard, true);
                }
            }, 0.1f);
        }

        private static void initializeBoard()
        {
            MultiboardSetTitleTextColor(multiboard, 255, 255, 128, 1);
            MultiboardSetTitleText(multiboard, generateTitle());

            MultiboardSetItemsStyle(multiboard, true, false);
            int rows = 3;
            int cols = 4;
            float width = 0.05f;
            float endWidth = 0.03f;
            MultiboardSetRowCount(multiboard, rows);
            MultiboardSetColumnCount(multiboard, cols);
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    MultiboardSetItemWidth(MultiboardGetItem(multiboard, i, j), width);
                }
            }

            roundTimer = MultiboardGetItem(multiboard, 0, 0);
            MultiboardSetItemValueColor(roundTimer, 255, 230, 0, 1);
            MultiboardSetItemValue(roundTimer, "0:00");
            MultiboardSetItemValue(MultiboardGetItem(multiboard, 0, 1), "Strikes");
            MultiboardSetItemValue(MultiboardGetItem(multiboard, 0, 2), "Income");
            MultiboardSetItemWidth(MultiboardGetItem(multiboard, 0, 3), endWidth);
            MultiboardSetItemValueColor(MultiboardGetItem(multiboard, 0, 3), 255, 255, 128, 1);
            MultiboardSetItemValue(MultiboardGetItem(multiboard, 0, 3), "Wins");

            MultiboardSetItemValueColor(MultiboardGetItem(multiboard, 1, 0), 255, 0, 0, 1);
            MultiboardSetItemValue(MultiboardGetItem(multiboard, 1, 0), "West");
            westStrikes = MultiboardGetItem(multiboard, 1, 1);
            westIncome = MultiboardGetItem(multiboard, 1, 2);
            MultiboardSetItemValue(westIncome, "15");
            MultiboardSetItemWidth(MultiboardGetItem(multiboard, 1, 3), endWidth);
            MultiboardSetItemValueColor(MultiboardGetItem(multiboard, 1, 3), 255, 230, 0, 1);
            westWins = MultiboardGetItem(multiboard, 1, 3);

            MultiboardSetItemValueColor(MultiboardGetItem(multiboard, 2, 0), 0, 255, 0, 1);
            MultiboardSetItemValue(MultiboardGetItem(multiboard, 2, 0), "East");
            eastStrikes = MultiboardGetItem(multiboard, 2, 1);
            eastIncome = MultiboardGetItem(multiboard, 2, 2);
            MultiboardSetItemValue(eastIncome, "15");
            MultiboardSetItemWidth(MultiboardGetItem(multiboard, 2, 3), endWidth);
            MultiboardSetItemValueColor(MultiboardGetItem(multiboard, 2, 3), 255, 230, 0, 1);
            eastWins = MultiboardGetItem(multiboard, 2, 3);

            player localplayer = GetLocalPlayer();
            int localpid = GetPlayerId(localplayer);
            if (PlayerInfo.NumInvolvedPlayers >= 4 && localpid < 6)
            {
                MultiboardSetRowCount(multiboard, MultiboardGetRowCount(multiboard) + 1);
                secondPlayerResources = initializePlayerResources(3, width, endWidth);
            }
            if (PlayerInfo.NumInvolvedPlayers == 6 && localpid < 6)
            {
                MultiboardSetRowCount(multiboard, MultiboardGetRowCount(multiboard) + 1);
                thirdPlayerResources = initializePlayerResources(4, width, endWidth);
            }
        }

        private static string generateTitle()
        {
            String title = "";

            if (Modes.AllUlti)
                title += "Ultimate Builders - ";
            else if (Modes.RandomRaces)
                title += "Random Races - ";
            else
                title += "Pick Races - ";

            title += "|cFFffe600" + Modes.NumRounds + "|r" + ((Modes.NumRounds != 1) ? " Wins" : " Win");
            return title;
        }
    }
}
