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

        public static void CreateBoard()
        {
            multiboard = CreateMultiboard();

            //MultiboardSetTitleText(multiboard, "|cFFffff80" + "Ultimate Races - " + "|r" + "|cFFffe600" + "2" + "|r" + "|cFFffff80" + " wins" + "|r");
            MultiboardSetTitleText(multiboard, "Ultimate Races - " + "|cFFffe600" + "2" + "|r" + " wins");
            MultiboardSetTitleTextColor(multiboard, 255, 255, 128, 1);
            MultiboardSetRowCount(multiboard, 3);
            MultiboardSetColumnCount(multiboard, 4);
            MultiboardSetItemsStyle(multiboard, true, false);

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    multiboarditem item = MultiboardGetItem(multiboard, i, j);
                    MultiboardSetItemWidth(item, 0.05f);
                }
            }

            MultiboardSetItemValue(MultiboardGetItem(multiboard, 0, 0), "15:48");
            MultiboardSetItemValueColor(MultiboardGetItem(multiboard, 0, 0), 255, 230, 0, 1);
            MultiboardSetItemValue(MultiboardGetItem(multiboard, 0, 1), "Strikes");
            MultiboardSetItemValue(MultiboardGetItem(multiboard, 0, 2), "Income");
            MultiboardSetItemValue(MultiboardGetItem(multiboard, 0, 3), "Wins");
            MultiboardSetItemValueColor(MultiboardGetItem(multiboard, 0, 3), 255, 255, 128, 1);
            MultiboardSetItemWidth(MultiboardGetItem(multiboard, 0, 3), 0.03f);

            MultiboardSetItemValue(MultiboardGetItem(multiboard, 1, 0), "West");
            MultiboardSetItemValueColor(MultiboardGetItem(multiboard, 1, 0), 255, 0, 0, 1);
            MultiboardSetItemValue(MultiboardGetItem(multiboard, 1, 1), "3");
            MultiboardSetItemValue(MultiboardGetItem(multiboard, 1, 2), "127");
            MultiboardSetItemValue(MultiboardGetItem(multiboard, 1, 3), "1");
            MultiboardSetItemValueColor(MultiboardGetItem(multiboard, 1, 3), 255, 230, 0, 1);
            MultiboardSetItemWidth(MultiboardGetItem(multiboard, 1, 3), 0.03f);

            MultiboardSetItemValue(MultiboardGetItem(multiboard, 2, 0), "East");
            MultiboardSetItemValueColor(MultiboardGetItem(multiboard, 2, 0), 0, 255, 0, 1);
            MultiboardSetItemValue(MultiboardGetItem(multiboard, 2, 1), "0");
            MultiboardSetItemValue(MultiboardGetItem(multiboard, 2, 2), "57");
            MultiboardSetItemValue(MultiboardGetItem(multiboard, 2, 3), "0");
            MultiboardSetItemValueColor(MultiboardGetItem(multiboard, 2, 3), 255, 230, 0, 1);
            MultiboardSetItemWidth(MultiboardGetItem(multiboard, 2, 3), 0.03f);

            for (int i = 0; i < 2; i++)
            {
                MultiboardSetRowCount(multiboard, MultiboardGetRowCount(multiboard) + 1);
                int row = 3 + i;
                PlayerInfo playerInfo = PlayerInfo.Players[i + 1];
                MultiboardSetItemValue(MultiboardGetItem(multiboard, row, 0), playerInfo.Name);
                MultiboardSetItemValueColor(MultiboardGetItem(multiboard, row, 0), playerInfo.PlayerColorR, playerInfo.PlayerColorG, playerInfo.PlayerColorB, 1);
                MultiboardSetItemWidth(MultiboardGetItem(multiboard, row, 0), 0.05f);
                MultiboardSetItemValue(MultiboardGetItem(multiboard, row, 1), "1247");
                MultiboardSetItemIcon(MultiboardGetItem(multiboard, row, 1), @"UI\Feedback\Resources\ResourceGold.blp");
                MultiboardSetItemStyle(MultiboardGetItem(multiboard, row, 1), true, true);
                MultiboardSetItemWidth(MultiboardGetItem(multiboard, row, 1), 0.05f);
                MultiboardSetItemValue(MultiboardGetItem(multiboard, row, 2), "1405");
                MultiboardSetItemIcon(MultiboardGetItem(multiboard, row, 2), @"UI\Feedback\Resources\ResourceLumber.blp");
                MultiboardSetItemStyle(MultiboardGetItem(multiboard, row, 2), true, true);
                MultiboardSetItemWidth(MultiboardGetItem(multiboard, row, 2), 0.05f);
                MultiboardSetItemValue(MultiboardGetItem(multiboard, row, 3), "0");
                MultiboardSetItemIcon(MultiboardGetItem(multiboard, row, 3), @"UI\Feedback\Resources\ResourceManaStone.blp");
                MultiboardSetItemStyle(MultiboardGetItem(multiboard, row, 3), true, true);
                MultiboardSetItemWidth(MultiboardGetItem(multiboard, row, 3), 0.03f);
            }

            MultiboardDisplay(multiboard, true);
        }
    }
}
