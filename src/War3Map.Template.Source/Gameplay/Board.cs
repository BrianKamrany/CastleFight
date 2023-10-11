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
        { }//

        static public void UpdateVictoryDisplay(int VictoriesEast, int VictoriesWest)
        { }//

        static public void UpdateRescueStrikeDisplay()
        { }//

        static public void Restore()
        { }//

        static public void OnSecondTimer()
        { }//ally resources

        static public void UpdateTitle()
        { }//

        static public void CreateBoard()
        { }//
    }
}
