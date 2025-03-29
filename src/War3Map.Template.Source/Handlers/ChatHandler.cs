using System.Collections.Generic;
using static War3Api.Common;
using static War3Api.Blizzard;
using War3Map.Template.Common.Constants;
using System;
using System.Drawing;
using System.Text.RegularExpressions;

namespace War3Map.Template.Source
{
    class ChatHandler : TriggerCollection
    {
        static protected timer t = null;


        public ChatHandler()
        {
            var trg = CreateTrigger();
            foreach (var p in PlayerInfo.Players)
            {
                TriggerRegisterPlayerChatEvent(trg, p.BlzPlayer, "", false);
            }
            TriggerAddAction(trg, PlayerChatMsg);
        }

        public void PlayerChatMsg()
        {
            string s = GetEventPlayerChatString();

            if (s == "-c" || s == "-clear")
            {
                player player = GetTriggerPlayer();
                force force = GetForceOfPlayer(player);
                ClearTextMessagesBJ(force);
                /*if (GetLocalPlayer() == player)
                {
                    ClearTextMessages();
                }*/
            }
            else if (s == "-mb" || s == "-board" || s == "-multiboard")
            {
                player player = GetTriggerPlayer();
                if (GetLocalPlayer() == player)
                {
                    MultiboardDisplay(CustomMultiboard.multiboard, false);
                }
            }
            else if (s.StartsWith("-color"))
            {
                player player = GetTriggerPlayer();
                string digits = s.Split(' ')[s.Split(' ').Length - 1];
                int colorIndex = int.Parse(digits);
                SetPlayerColorBJ(player, ID3.playerColors[colorIndex - 1], true);
            }
            else if (s == "-mode" || s == "-modes")
            {
                player player = GetTriggerPlayer();
                General.MsgPlayer(player, Modes.enteredModes);

                /*string modes = Modes.CreateFloatingTextString();
                string[] modesArray = modes.Split("|n");
                for (int i = 0; i < modesArray.Length; i++)
                {
                    string partialMode = modesArray[i];
                    General.MsgPlayer(player, partialMode);
                }*/

                /*force force = GetForceOfPlayer(player);
                ShowTextTagForceBJ(true, Modes.CreateFloatingText(), force);*/
            }
            else if (s == "-builder" || s == "-builders")
            {
                if (Modes.mp == 2 || Modes.mp == 3)
                {
                    group group = CreateGroup();
                    for (int i = 0; i < PlayerInfo.NumPlayers; i++)
                    {
                        unit unit = PlayerInfo.Players[i].BlzBuilder;
                        GroupAddUnitSimple(unit, group);
                    }
                    player player = GetTriggerPlayer();
                    SelectGroupForPlayerBJ(group, player);
                    DestroyGroup(group);
                }
            }
            else if (s == "-afk")
            {
                PlayerInfo pInfo = PlayerInfo.FromBlzPlayer(GetTriggerPlayer());
                if (!pInfo.AFK)
                {
                    pInfo.AFK = true;
                    General.MsgAll(pInfo.PlayerColor + pInfo.Name + "|r is AFK. Allies took control over his builder.", 3f);
                    if (pInfo.BlzBuilder != null)
                    {
                        UnitAddAbility(pInfo.BlzBuilder, ID2.AbilitySharedBuilderBuySpellbook);
                        UnitAddAbility(pInfo.BlzBuilder, ID2.AbilitySharedBuilderBuyMercenary);
                    }
                    pInfo.UpdateAllyControl(true);
                    CustomMultiboard.Restore();
                }
            }
            else if (s == "-sync")
            {
                PlayerInfo pInfo = PlayerInfo.FromBlzPlayer(GetTriggerPlayer());
                pInfo.DisplaySyncMsg = !pInfo.DisplaySyncMsg;
                if (pInfo.DisplaySyncMsg)
                {
                    General.MsgPlayer(pInfo.BlzPlayer, "You will see sync messages from now on.");
                }
                else
                {
                    General.MsgPlayer(pInfo.BlzPlayer, "You will no longer see sync messages.");
                }
            }
            else if (s == "-xr" || s == "-agree")
            {
                PlayerInfo pInfo = PlayerInfo.FromBlzPlayer(GetTriggerPlayer());
                if (Modes.NumRounds < 9)
                {
                    if (!pInfo.VotedXR)
                    {
                        General.MsgAll(pInfo.PlayerColor + pInfo.Name + "|r voted for an extra round. (-xr)", 7f);
                    }
                    pInfo.VotedXR = true;
                    bool applyXR = true;
                    for (int i = 0; i < PlayerInfo.NumPlayers; i++)
                    {
                        if (PlayerInfo.Players[i].Active && !PlayerInfo.Players[i].VotedXR)
                        {
                            applyXR = false;
                            break;
                        }
                    }
                    if (applyXR)
                    {
                        Round.Instance.ApplyXR();
                    }
                }
                else
                {
                    General.MsgPlayer(pInfo.BlzPlayer, "Already reached the maximum number of rounds (9).");
                }
            }
            else if (s == "-draw")
            {
                PlayerInfo pInfo = PlayerInfo.FromBlzPlayer(GetTriggerPlayer());
                if (!Round.Instance.BattleEnded)
                {
                    if (!pInfo.VotedDraw)
                    {
                        General.MsgAll(pInfo.PlayerColor + pInfo.Name + "|r voted for draw. (-draw)", 7f);
                        pInfo.VotedDraw = true;
                    }
                    bool applyDraw = true;
                    for (int i = 0; i < PlayerInfo.NumPlayers; i++)
                    {
                        if (PlayerInfo.Players[i].Active && !PlayerInfo.Players[i].VotedDraw)
                        {
                            applyDraw = false;
                            break;
                        }
                    }
                    if (applyDraw)
                    {
                        Round.Instance.ApplyDraw();
                    }
                }
                else
                {
                    General.MsgPlayer(pInfo.BlzPlayer, "No round currently active.");
                }
            }
            else if(s.StartsWith("-cam"))
            {
                PlayerInfo p = PlayerInfo.FromBlzPlayer(GetTriggerPlayer());
                string numberAsStr = s.Remove(0, 4).Trim();
                int temp;
                if (int.TryParse(numberAsStr, out temp) && temp > 0)
                {
                    if (temp > 4500)
                    {
                        temp = 4500;
                    }
                    else if (temp < 500)
                    {
                        temp = 500;
                    }
                    p.ResetCamDistance((float)temp);
                }
                else
                {
                    p.ResetCamDistance();
                }
            }
            else if (s.StartsWith("-zoom"))
            {
                PlayerInfo p = PlayerInfo.FromBlzPlayer(GetTriggerPlayer());
                string numberAsStr = s.Remove(0, 5).Trim();
                int temp;
                if (int.TryParse(numberAsStr, out temp) && temp > 0)
                {
                    if (temp > 4500)
                    {
                        temp = 4500;
                    }
                    else if (temp < 500)
                    {
                        temp = 500;
                    }
                    p.ResetCamDistance((float)temp);
                }
                else
                {
                    p.ResetCamDistance();
                }
            }
            else
            {
                if (Modes.Active && s[0] == '-' && GetTriggerPlayer() == Modes.ModeSelectionPlayer.BlzPlayer)
                {
                    var blzPlayer = GetTriggerPlayer();
                    for (int pid = 0; pid < PlayerInfo.NumPlayers; pid++)
                    {
                        PlayerInfo p = PlayerInfo.Players[pid];
                        if (p.BlzPlayer == blzPlayer)
                        {
                            Modes.ParseModes(s);
                            break;
                        }
                        else
                        {
                            if (p.Active)
                            {
                                return;
                            }
                        }
                    }
                }
            }

            if (General.DebugMode)
            {
                if (s == "-debuglogs")
                {
                    UnitLifetimeHandler.DebugLogs = !UnitLifetimeHandler.DebugLogs;
                }
                else if (s == "-debugnewround")
                {
                    Round.Instance.StartNextRound();
                }
                else if (s == "-sac0")
                {
                    Sacrifice.DebugAddCharge(0);
                }
                else if (s == "-sac1")
                {
                    Sacrifice.DebugAddCharge(1);
                }
                else if (s == "-sac2")
                {
                    Sacrifice.DebugAddCharge(2);
                    for (int i = 0; i < PlayerInfo.NumPlayers; i++)
                    {
                        SetPlayerTechResearched(PlayerInfo.Players[i].BlzPlayer, ID2.Upgrade15MinRoundTime, 1);
                    }
                }
                else if (s == "-sac3")
                {
                    Sacrifice.DebugAddCharge(3);
                }
                else if (s == "-sac4")
                {
                    Sacrifice.DebugAddCharge(4);
                }
                else if (s.StartsWith("x")) //xbri
                {
                    CreateFogModifierRect(PlayerInfo.Players[0].BlzPlayer, FOG_OF_WAR_VISIBLE, General.WholeMapRect, true, true);

                    /*General.Debug("NumPlayers " + PlayerInfo.NumPlayers, 10f);
                    General.Debug("NumActivePlayers " + PlayerInfo.NumActivePlayers, 10f);
                    General.Debug("NumInvolvedPlayers " + PlayerInfo.NumInvolvedPlayers, 10f);*/

                    string blzId = "n02R";
                    for (int i = 0; i < 1; i++)
                    {
                        General.Debug("Spawning " + blzId, 5f);
                        int unitBlzId = FourCC(blzId);
                        unit unit = CreateUnit(PlayerInfo.Players[0].BlzPlayer, unitBlzId, -3800, 1000, 0f);
                        //unit unit = CreateUnit(PlayerInfo.Players[0].BlzPlayer, unitBlzId, -3250, 450, 0f);
                        UnitInfo info = UnitInfo.registerNewAdhocUnit(unit);
                        /*General.InvokeDelayed(() =>
                        {
                            Buff.CastOnTarget(unit, ID4.AscensionBuff);
                        }, 1f);*/
                    }

                    string blzId2 = "hfoo";
                    for (int i = 0; i < 3; i++)
                    {
                        General.Debug("Spawning " + blzId2, 5f);
                        int unitBlzId = FourCC(blzId2);
                        unit unit = CreateUnit(PlayerInfo.Players[0].BlzPlayer, unitBlzId, -3800, 1000, 0f);
                        //unit unit = CreateUnit(PlayerInfo.Players[0].BlzPlayer, unitBlzId, -3250, 450, 0f);
                        UnitInfo info = UnitInfo.registerNewAdhocUnit(unit);
                        /*General.InvokeDelayed(() =>
                        {
                            Buff.CastOnTarget(unit, ID4.AscensionBuff);
                        }, 1f);*/
                    }
                    /*blzId = "h03A";
                    for (int i = 0; i < 2; i++)
                    {
                        General.Debug("Spawning " + blzId, 5f);
                        int unitBlzId = FourCC(blzId);
                        unit unit = CreateUnit(PlayerInfo.Players[0].BlzPlayer, unitBlzId, -3800, 1000, 0f);
                        //unit unit = CreateUnit(PlayerInfo.Players[0].BlzPlayer, unitBlzId, -3250, 450, 0f);
                        UnitInfo info = UnitInfo.registerNewAdhocUnit(unit);
                    }*/
                    string blzId3 = "n01Y";
                    for (int i = 0; i < 3; i++)
                    {
                        General.Debug("Spawning " + blzId3, 5f);
                        int unitBlzId = FourCC(blzId3);
                        //unit unit = CreateUnit(PlayerInfo.Players[3].BlzPlayer, unitBlzId, -2100, -450, 0f);
                        unit unit = CreateUnit(PlayerInfo.Players[3].BlzPlayer, unitBlzId, -2800, 1000, 0f);
                        UnitInfo info = UnitInfo.registerNewAdhocUnit(unit);
                    }/**/
                     string blzId4 = "h09T";
                     for (int i = 0; i < 10; i++)
                     {
                         General.Debug("Spawning " + blzId4, 5f);
                         int unitBlzId = FourCC(blzId4);
                         unit unit = CreateUnit(PlayerInfo.Players[3].BlzPlayer, unitBlzId, -2400, 1000, 0f);
                         //unit unit = CreateUnit(PlayerInfo.Players[0].BlzPlayer, unitBlzId, -3250, 450, 0f);
                         UnitInfo info = UnitInfo.registerNewAdhocUnit(unit);
                    }/**/
                    //SetPlayerColorBJ(PlayerInfo.Players[0].BlzPlayer, PLAYER_COLOR_LIGHT_GRAY, true);
                }
                else if (s.StartsWith("y"))
                {
                    CreateFogModifierRect(PlayerInfo.Players[0].BlzPlayer, FOG_OF_WAR_VISIBLE, General.WholeMapRect, true, true);

                    /*General.Debug("NumPlayers " + PlayerInfo.NumPlayers, 10f);
                    General.Debug("NumActivePlayers " + PlayerInfo.NumActivePlayers, 10f);
                    General.Debug("NumInvolvedPlayers " + PlayerInfo.NumInvolvedPlayers, 10f);*/

                    //string blzId = s.Remove(0, 3).Trim(); h09P
                    /*for (int i = 0; i < 5; i++)
                    {
                        General.Debug("Spawning " + blzId, 5f);
                        int buildingBlzId = FourCC(blzId);
                        unit building = CreateUnit(PlayerInfo.Players[0].BlzPlayer, buildingBlzId, -3800, 1000, 0f);
                        IssueImmediateOrderById(building, ID.StructureTrainUnit[buildingBlzId]);
                    }*/
                    string blzId = "h03A";
                    for (int i = 0; i < 10; i++)
                    {
                        General.Debug("Spawning " + blzId, 5f);
                        int unitBlzId = FourCC(blzId);
                        unit unit = CreateUnit(PlayerInfo.Players[0].BlzPlayer, unitBlzId, -3800, 1000, 0f);
                        UnitInfo info = UnitInfo.registerNewAdhocUnit(unit);
                    }/**/
                    string blzId2 = "h03A";
                    //string blzId2 = "h03A";
                    for (int i = 0; i < 10; i++)
                    {
                        General.Debug("Spawning " + blzId2, 5f);
                        int unitBlzId = FourCC(blzId2);
                        unit unit = CreateUnit(PlayerInfo.Players[3].BlzPlayer, unitBlzId, -2800, 1000, 0f);
                        UnitInfo info = UnitInfo.registerNewAdhocUnit(unit);
                    }/**/
                    SetPlayerColorBJ(PlayerInfo.Players[0].BlzPlayer, PLAYER_COLOR_LIGHT_GRAY, true);
                }
                else if (s == "-spawnall")
                {
                    List<float> posx = new List<float>();
                    List<float> posy = new List<float>();
                    for (int x = 2170; x < 5900; x += 128)
                    {
                        for (int y = 1900; y > -1900; y -= 128)
                        {
                            if (y < -430 || y > 430)
                            {
                                posx.Add(x);
                                posy.Add(y);
                            }
                            if (posx.Count > ID.StructureTrainUnit.Count + 20)
                            {
                                break;
                            }
                        }
                        if (posx.Count > ID.StructureTrainUnit.Count + 20)
                        {
                            break;
                        }
                    }
                    int i = 0;

                    foreach (var pair in ID.StructureTrainUnit)
                    {
                        General.Debug(i+" Spawning |r" + pair.Key + " -> " + pair.Value, 5f);
                        unit u = CreateUnit(PlayerInfo.Players[3].BlzPlayer, pair.Key, posx[i], posy[i], 0f);
                        i++;
                        IssueImmediateOrderById(u, pair.Value);
                    }

                    General.Debug(i + " Spawning extra ", 5f);
                    CreateUnit(PlayerInfo.Players[3].BlzPlayer, ID.HeroicShrine, posx[i], posy[i], 0f); i++;
                    CreateUnit(PlayerInfo.Players[3].BlzPlayer, ID.ShrineOfJustice, posx[i], posy[i], 0f); i++;
                    CreateUnit(PlayerInfo.Players[3].BlzPlayer, ID.ShrineOfDestruction, posx[i], posy[i], 0f); i++;
                    CreateUnit(PlayerInfo.Players[3].BlzPlayer, ID2.FrostLauncher1, posx[i], posy[i], 0f); i++;
                    CreateUnit(PlayerInfo.Players[3].BlzPlayer, ID2.FrostLauncher2, posx[i], posy[i], 0f); i++;
                    CreateUnit(PlayerInfo.Players[3].BlzPlayer, ID.SilverGlade, posx[i], posy[i], 0f); i++;
                    CreateUnit(PlayerInfo.Players[3].BlzPlayer, ID.SerpentRock, posx[i], posy[i], 0f); i++;

                    CreateUnit(PlayerInfo.Players[3].BlzPlayer, ID.CeremonialTotem, posx[i], posy[i], 0f); i++;
                    General.Debug(i + " Spawned extra ", 5f);
                    //CreateUnit(PlayerInfo.Players[3].BlzPlayer, ID.ObeliskOfWilderness, posx[i], posy[i], 0f); i++;
                    //CreateUnit(PlayerInfo.Players[3].BlzPlayer, ID.TowerRuin, posx[i], posy[i], 0f); i++;
                    //CreateUnit(PlayerInfo.Players[3].BlzPlayer, ID2.ForgottenOne, posx[i], posy[i], 0f); i++;
                    //CreateUnit(PlayerInfo.Players[3].BlzPlayer, ID2.WellOfPain, posx[i], posy[i], 0f); i++;
                    //CreateUnit(PlayerInfo.Players[3].BlzPlayer, ID.CityOfMagic, posx[i], posy[i], 0f); i++;
                    //CreateUnit(PlayerInfo.Players[3].BlzPlayer, ID.ObeliskOfElements, posx[i], posy[i], 0f); i++;
                    //CreateUnit(PlayerInfo.Players[3].BlzPlayer, ID.BooksConjurationMeteor, posx[i], posy[i], 0f); i++;
                    //CreateUnit(PlayerInfo.Players[3].BlzPlayer, ID.BooksConjurationRain, posx[i], posy[i], 0f); i++;

                }

            }
        }
    }
}
