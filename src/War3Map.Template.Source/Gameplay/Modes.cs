using System;
using System.Collections.Generic;
using War3Map.Template.Common.Constants;
using static War3Api.Common;
using static War3Api.Blizzard;

namespace War3Map.Template.Source
{
    class Modes
    {
        static public PlayerInfo ModeSelectionPlayer = null;
        static public bool Active = true;

        static public bool AnyModesEntered = false;

        static public bool NoArtillery = true;
        static public bool NoTreasureBox = true;
        static public bool RandomRaces = true;
        static public bool desync = false;
        static public bool noulti = true;
        static public bool noItems = false;
        static public bool UniqueRaces = false;
        //static public bool Taxes = true;
        static public bool Statues = false;
        static public bool noMercenaries = false;
        static public bool highTaxes = false;
        static public bool AllUlti = false;
        static public bool KnownUlti = true;
        static public int NumRounds = 1;
        static public int NumRaceBans = 0;
        static public int StartIncome = 5;
        static public int StartGold = 275;
        static public int StartLumber = 125;
        static public int StartFood = 1;
        static public int mp = 0;
        static public int ExtraPlayersWest = 0;
        static public int ExtraPlayersEast = 0;
        static public float IncomeInterval = 10f;
        static public float TimeLimit = 10000f;
        static public String enteredModes = "";

        public Modes()
        {

        }

        /*static public void CreateFloatingText()
        {
            string s = CreateFloatingTextString();
            texttag text = CreateTextTag();
            SetTextTagPermanent(text, true);
            SetTextTagPos(text, 220f, 2444f, 0f);
            SetTextTagVisibility(text, true);
            SetTextTagText(text, s, 0.0276f);
        }*/

        static public string CreateFloatingTextString()
        {
            string s = "";

            s += "|cffffcc00" + NumRounds + "|r rounds|n";
            if (AllUlti)
            {
                s += "Only ultimate builders" + "|n";
            }
            else
            {
                s += (RandomRaces ? "Random Races" : "Pick Races") + "|n";
            }
            if (NumRaceBans > 0) s += "|cffffcc00" + NumRaceBans + "|r race bans|n";
            if (desync) s += "Desync|n";
            if (highTaxes) s += "High taxes|n";
            if (UniqueRaces) s += "Unique races|n";
            if (noMercenaries) s += "No mercenaries|n";
            //if (Statues) s += "Sacrificial statues|n";
            if (NoArtillery) s += "No artillery|n";
            if (TimeLimit < 10000) s += "Time limit: |cffFF0303" + ((int)TimeLimit) / 60 + "|r minutes|n";
            s += "Starting resources: |cffffcc00" + StartGold + "|r / |c0000c850" + StartLumber + "|r|n";
            s += "|cff845ee5" + StartFood + "|r legendaries|n";
            s += "|cffffcc00" + StartIncome + "|r income every |cffffcc00" + IncomeInterval + "|r seconds|n";
            if (!KnownUlti) s += "Enemy ultimate builder structures hidden.|n";
            if (ExtraPlayersWest > 0) s += "|cffffcc00+" + ExtraPlayersWest + "|r players on west side.|n";
            if (ExtraPlayersEast > 0) s += "|cffffcc00+" + ExtraPlayersEast + "|r players on east side.";

            if (s.EndsWith("|n"))
                s = s.Substring(0, s.Length - 2);
            return s;
        }

        /*static public string GetShortModeString()
        {
            string s = "";
            if (AllUlti)
            {
                s += "ulti" + NumRounds;
            }
            else
            {
                s += (RandomRaces ? "rr" : "pr") + NumRounds;
            }
            if (NumRaceBans > 0) s += " ban" + NumRaceBans;
            if (UniqueRaces) s += " ur";
            if (noMercenaries) s += " nomerc";
            if (NoArtillery) s += " na";
            //if (Statues) s += " statues";
            if (!KnownUlti) s += " hu";
            if (TimeLimit < 10000) s += " gld" + ((int)TimeLimit) / 60;
            return s;
        }*/

        static public void ApplyDefaultModes(bool SkipTimer)
        {
            AnyModesEntered = true;
            NumRounds = 2;
            UniqueRaces = true;
            NumRaceBans = 0;
            TimeLimit = 2100;
            string col = "|cffffcc00";
            //General.MsgAll("Default modes: " + col + "2 rounds, Unique random races, 35min time limit.|r");
            if (SkipTimer)
            {
                MapInit.Instance.TimeElapsedModeSelection();
            }
        }

        static public void ParseModes(string s)
        {
            enteredModes = s;
            bool skip = false;
            string col = "|cffffcc00";
            List<string> tokens = new List<string>();
            int previousMinusIndex = 0;
            for (int i = 1; i < s.Length; i++)
            {
                bool last = i == s.Length - 1;
                if (s[i] == '-' || last)
                {
                    string sub = s.Substring(previousMinusIndex + 1, last ? i - previousMinusIndex : i - previousMinusIndex - 1);
                    tokens.Add(sub);
                    previousMinusIndex = i;
                }
            }
            for (int i = 0; i < tokens.Count; i++)
            {
                if (tokens[i].Length == 0) continue;

                if (tokens[i][tokens[i].Length - 1] == '-')
                {
                    tokens[i] = tokens[i].Substring(0, tokens[i].Length - 1);
                }
                tokens[i] = tokens[i].Trim();
                tokens[i] = tokens[i].ToLower();
                if (tokens[i] == "artillery")
                {
                    //NoArtillery = false;
                    //General.MsgAll("Note: " + col + "Artillery is not currently supported.|r");
                    //General.MsgAll("Mode: " + col + "Artillery|r");
                    //AnyModesEntered = true;
                }
                else if (tokens[i] == "skip" || tokens[i] == "start")
                {
                    skip = true;
                    AnyModesEntered = true;
                }
                else if (tokens[i] == "desync")
                {
                    //General.MsgAll("Mode: " + col + "buildings cannot be synced|r");
                    desync = true;
                    AnyModesEntered = true;
                }
                else if (tokens[i] == "ult")
                {
                    //General.MsgAll("Mode: " + col + "no ultimate builder|r");
                    noulti = false;
                    AnyModesEntered = true;
                }
                else if (tokens[i] == "-ni")
                {
                    noItems = true;
                    AnyModesEntered = true;
                }
                else if (tokens[i] == "ur")
                {
                    //General.MsgAll("Mode: " + col + "Unique races|r");
                    UniqueRaces = true;
                    AnyModesEntered = true;
                }
                else if (tokens[i] == "treasurebox")
                {
                    //General.MsgAll("Mode: " + col + "Treasure boxes|r");
                    NoTreasureBox = false;
                    AnyModesEntered = true;
                }
                /*else if (tokens[i] == "statues")
                {
                    General.MsgAll("Mode: " + col + "Sacrificial statues|r");
                    Statues = true;
                    AnyModesEntered = true;
                }*/
                else if (tokens[i] == "hu")
                {
                    //General.MsgAll("Mode: " + col + "Enemy ultimate builder structures hidden|r");
                    KnownUlti = false;
                    AnyModesEntered = true;
                }
                else if (tokens[i].StartsWith("rr"))
                {
                    AnyModesEntered = true;
                    RandomRaces = true;
                    AllUlti = false;
                    //General.MsgAll("Mode: "+ col + "Random races|r");
                    tokens[i] = tokens[i].Remove(0, 2).Trim();
                    int temp;
                    if (int.TryParse(tokens[i], out temp) && temp > 0)
                    {
                        if (temp > 9)
                        {
                            temp = 9;
                        }
                        NumRounds = temp;
                        //General.MsgAll(col + NumRounds + " rounds.");
                    }
                }
                else if (tokens[i].StartsWith("pr") || tokens[i].StartsWith("dr"))
                {
                    AnyModesEntered = true;
                    RandomRaces = false;
                    AllUlti = false;
                    //General.MsgAll("Mode: "+ col + "Pick races|r");
                    tokens[i] = tokens[i].Remove(0, 2).Trim();
                    int temp;
                    if (int.TryParse(tokens[i], out temp) && temp > 0)
                    {
                        if (temp > 9)
                        {
                            temp = 9;
                        }
                        NumRounds = temp;
                        //General.MsgAll(col + NumRounds + " rounds.");
                    }
                }
                else if (tokens[i].StartsWith("blti") || tokens[i].StartsWith("ulti"))
                {
                    AnyModesEntered = true;
                    AllUlti = true;
                    //General.MsgAll("Mode: " + col + "Only ultimate builders|r");
                    tokens[i] = tokens[i].Remove(0, 4).Trim();
                    int temp;
                    if (int.TryParse(tokens[i], out temp) && temp > 0)
                    {
                        if (temp > 9)
                        {
                            temp = 9;
                        }
                        NumRounds = temp;
                        //General.MsgAll(col + NumRounds + " rounds.");
                    }
                }
                else if (tokens[i].StartsWith("um"))
                {
                    AnyModesEntered = true;
                    AllUlti = true;
                    //General.MsgAll("Mode: " + col + "Only ultimate builders|r");
                    tokens[i] = tokens[i].Remove(0, 2).Trim();
                    int temp;
                    if (int.TryParse(tokens[i], out temp) && temp > 0)
                    {
                        if (temp > 9)
                        {
                            temp = 9;
                        }
                        NumRounds = temp;
                        //General.MsgAll(col + NumRounds + " rounds.");
                    }
                }
                else if (tokens[i].StartsWith("ban"))
                {
                    AnyModesEntered = true;
                    NumRaceBans = 1;
                    tokens[i] = tokens[i].Remove(0, 3);
                    int temp;
                    if (int.TryParse(tokens[i], out temp) && temp > -1)
                    {
                        if (temp > 2)
                        {
                            temp = 2;
                        }
                        NumRaceBans = temp;
                    }
                    //General.MsgAll(col + NumRaceBans + " |rraces will be banned per team.");
                }
                else if (tokens[i].StartsWith("nomerc") || tokens[i].StartsWith("nm"))
                {
                    AnyModesEntered = true;
                    noMercenaries = true;
                    //General.MsgAll("No mercenaries.");
                }
                else if (tokens[i].StartsWith("ht"))
                {
                    AnyModesEntered = true;
                    highTaxes = true;
                    //General.MsgAll("High taxes.");
                }
                else if (tokens[i].StartsWith("it"))
                {
                    tokens[i] = tokens[i].Remove(0, 2);
                    int temp;
                    if (int.TryParse(tokens[i], out temp) && temp > -1)
                    {
                        if (temp > 30)
                        {
                            temp = 30;
                        }
                        else if (temp < 3)
                        {
                            temp = 3;
                        }
                        AnyModesEntered = true;
                        IncomeInterval = temp;
                        //General.MsgAll("Income interval set to " + col + IncomeInterval + "|r");
                    }
                }
                else if (tokens[i].StartsWith("mp"))
                {
                    tokens[i] = tokens[i].Remove(0, 2);
                    int temp;
                    if (int.TryParse(tokens[i], out temp) && temp > 1)
                    {
                        if (temp > 3)
                        {
                            temp = 3;
                        }
                        AnyModesEntered = true;
                        mp = temp;
                        ExtraPlayersWest = mp - 1;
                        ExtraPlayersEast = mp - 1;
                        //General.MsgAll("Extra players added (both sides): " + col + ExtraPlayersWest + "|r");
                    }
                }
                else if (tokens[i].StartsWith("addwest"))
                {
                    tokens[i] = tokens[i].Remove(0, 7);
                    int temp;
                    if (int.TryParse(tokens[i], out temp) && temp > 0)
                    {
                        if (temp > 2)
                        {
                            temp = 2;
                        }
                        AnyModesEntered = true;
                        ExtraPlayersWest = temp;
                        //General.MsgAll("Extra players added (west side): " + col + ExtraPlayersWest + "|r");
                    }
                }
                else if (tokens[i].StartsWith("addeast"))
                {
                    tokens[i] = tokens[i].Remove(0, 7);
                    int temp;
                    if (int.TryParse(tokens[i], out temp) && temp > 0)
                    {
                        if (temp > 2)
                        {
                            temp = 2;
                        }
                        AnyModesEntered = true;
                        ExtraPlayersEast = temp;
                        //General.MsgAll("Extra players added (east side): " + col + ExtraPlayersEast + "|r");
                    }
                }
                else if (tokens[i].StartsWith("srg"))
                {
                    tokens[i] = tokens[i].Remove(0, 3);
                    int temp;
                    if (int.TryParse(tokens[i], out temp) && temp > -1)
                    {
                        AnyModesEntered = true;
                        StartGold = temp;
                        //General.MsgAll("Starting gold set to " + col + StartGold + "|r");
                    }
                }
                else if (tokens[i].StartsWith("srl"))
                {
                    tokens[i] = tokens[i].Remove(0, 3);
                    int temp;
                    if (int.TryParse(tokens[i], out temp) && temp > -1)
                    {
                        AnyModesEntered = true;
                        StartLumber = temp;
                        //General.MsgAll("Starting lumber set to " + col + StartLumber + "|r");
                    }
                }
                else if (tokens[i].StartsWith("sru"))
                {
                    tokens[i] = tokens[i].Remove(0, 3);
                    int temp;
                    if (int.TryParse(tokens[i], out temp) && temp > -1)
                    {
                        if (temp > 10)
                        {
                            temp = 10;
                        }
                        AnyModesEntered = true;
                        StartFood = temp;
                        //General.MsgAll("Starting legendary limit set to " + col + StartFood + "|r");
                    }
                }
                else if (tokens[i].StartsWith("gld"))
                {
                    AnyModesEntered = true;
                    tokens[i] = tokens[i].Remove(0, 3);
                    int temp;
                    if (int.TryParse(tokens[i], out temp) && temp > 14)
                    {
                        if (temp > 9999)
                        {
                            temp = 9999;
                        }
                        //General.MsgAll("Time limit: " + col + temp + " minutes|r");
                        TimeLimit = temp * 60f;
                    }
                    else
                    {
                        //General.MsgPlayer(ModeSelectionPlayer.BlzPlayer, "Correct format is: "+col+"-gld[15,9999]|r   for example  "+col+"-gld35|r  for max. 35 minutes per round.");
                    }
                }
            }
            if (skip)
            {
                MapInit.Instance.TimeElapsedModeSelection();
            }
        }
    }
}
