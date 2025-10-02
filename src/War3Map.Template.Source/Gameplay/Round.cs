using System;
using System.Collections.Generic;
using War3Map.Template.Common.Constants;
using static War3Api.Common;
using static War3Api.Blizzard;
using System.Linq;

namespace War3Map.Template.Source
{
    class Round
    {
        public Structures structures = null;

        const float SelectionDuration = 10f;
        static public Round Instance = null;
        static public bool[] BuilderBanned = new bool[ID.Builders.Length];
        static public bool[] BuilderSelected = new bool[ID.Builders.Length];

        int BuildersBanned = 0;
        int BuildersSelected = 0;
        bool ChoiceOnWestSide = true;
        float RoundStartTime = 0f;
        bool BattleActive = false;
        public bool BattleEnded = false;
        bool GameOver = false;

        timer RaceBanTimer;
        timerdialog RaceBanTimerDialog;
        timer RaceSelTimer;
        timerdialog RaceSelTimerDialog;
        unit CurrentSelector = null;
        unit CurrentSelector2 = null;
        trigger trgSelectorSell;

        timer IncomeTimer = null;
        texttag IncomeTexttag = null;
        public float CurrentTaxFactor = 0f;

        timer OrbOfLightningTimer = null;
        timer RevealUltiTimer = null;

        timer RoundMaxTime = null;

        public unit CastleWest;
        public unit CastleEast;
        public unit MercenaryCampWest;
        public unit MercenaryCampEast;

        trigger trgCastleDeath = null;
        int VictoriesEast = 0;
        int VictoriesWest = 0;

        List<item> ItemsToCleanUp = new List<item>();

        public List<fogmodifier> RoundEndVisibility = new List<fogmodifier>();
        Dictionary<unit, player> UltiBuildings = new Dictionary<unit, player>();

        public Round()
        {
            Instance = this;

            trgSelectorSell = CreateTrigger();
            TriggerRegisterAnyUnitEventBJ(trgSelectorSell, EVENT_PLAYER_UNIT_SELL);
            TriggerAddAction(trgSelectorSell, SelectorUnitSold);

            trigger trg = CreateTrigger();
            TriggerRegisterAnyUnitEventBJ(trg, EVENT_PLAYER_UNIT_DROP_ITEM);
            TriggerAddAction(trg, UnitDropsItem);
        }

        public void TimeElapsedRoundTimeLimit()
        {
            General.MsgAll("The playing time for this round is over!");
            OnDraw();
        }

        public void OnDraw()
        {
            if (BattleEnded || !BattleActive)
            {
                return;
            }
            BattleEnded = true;
            General.MsgAll("Draw! This round has no winner.");
            DisableTrigger(trgCastleDeath);
            CinematicFadeBJ(bj_CINEFADETYPE_FADEOUT, 3f, "ReplaceableTextures\\CameraMasks\\Black_mask.blp", 255f, 255f, 255f, 0f);
            CustomMultiboard.UpdateVictoryDisplay(VictoriesWest, VictoriesEast);
            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                fogmodifier temp = CreateFogModifierRect(PlayerInfo.Players[i].BlzPlayer, FOG_OF_WAR_VISIBLE, General.WholeMapRect, true, true);
                FogModifierStart(temp);
                RoundEndVisibility.Add(temp);
            }
            General.InvokeDelayed(() =>
            {
                CleanUpLastRound();
            }, 2f);
            General.InvokeDelayed(() =>
            {
                CinematicFadeBJ(bj_CINEFADETYPE_FADEIN, 0.5f, "ReplaceableTextures\\CameraMasks\\Black_mask.blp", 255f, 255f, 255f, 0f);
                StartNextRound();
            }, 5f);
        }

        public void OnCastleDeath()
        {
            General.Debug("OnCastleDeath");
            if (BattleEnded || !BattleActive)
            {
                return;
            }
            BattleEnded = true;
            unit dyingUnit = GetTriggerUnit();
            if (dyingUnit == CastleWest)
            {
                VictoriesEast++;
                effect flagEffect = AddSpecialEffect(Models.VictoryFlag, PlayerConstants.FlagEastX, PlayerConstants.FlagY - (Modes.NumRounds - VictoriesEast) * 70f);
                BlzSetSpecialEffectColor(flagEffect, 148, 0, 211);
                if (VictoriesEast >= Modes.NumRounds)
                {
                    GameOver = true;
                    General.MsgAll("Western castle was destroyed! |cffffcc00East team wins!|r Congratulations!");
                    if (Modes.NumRounds < 9)
                    {
                        General.InvokeDelayed(() =>
                        {
                            General.MsgAll("Extra round (-xr) is still possible.");
                        }, 1f);
                    }
                }
                else
                {
                    General.MsgAll("Western castle was destroyed! New score: |cffffcc00" + VictoriesWest + " West|r vs. |cffffcc00" + VictoriesEast + " East|r");
                }
            }
            else if (dyingUnit == CastleEast)
            {
                VictoriesWest++;
                effect flagEffect = AddSpecialEffect(Models.VictoryFlag, PlayerConstants.FlagWestX, PlayerConstants.FlagY - (Modes.NumRounds - VictoriesWest) * 70f);
                BlzSetSpecialEffectColor(flagEffect, 255, 15, 15);
                if (VictoriesWest >= Modes.NumRounds)
                {
                    GameOver = true;
                    General.MsgAll("Eastern castle was destroyed! |cffffcc00West team wins!|r Congratulations!");
                    if (Modes.NumRounds < 9)
                    {
                        General.InvokeDelayed(() =>
                        {
                            General.MsgAll("Extra round (-xr) is still possible.");
                        }, 1f);
                    }
                }
                else
                {
                    General.MsgAll("Eastern castle was destroyed! New score: |cffffcc00" + VictoriesWest + " West|r vs. |cffffcc00" + VictoriesEast + " East|r");
                }
            }
            DisableTrigger(trgCastleDeath);
            CinematicFadeBJ(bj_CINEFADETYPE_FADEOUT, 2.5f, "ReplaceableTextures\\CameraMasks\\Black_mask.blp", 255f, 255f, 255f, 0f);
            CustomMultiboard.UpdateVictoryDisplay(VictoriesWest, VictoriesEast);
            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                fogmodifier temp = CreateFogModifierRect(PlayerInfo.Players[i].BlzPlayer, FOG_OF_WAR_VISIBLE, General.WholeMapRect, true, true);
                FogModifierStart(temp);
                RoundEndVisibility.Add(temp);
            }
            if (!GameOver)
            {
                General.InvokeDelayed(() =>
                {
                    CleanUpLastRound();
                }, 2f);
                General.InvokeDelayed(() =>
                {
                    CinematicFadeBJ(bj_CINEFADETYPE_FADEIN, 0.5f, "ReplaceableTextures\\CameraMasks\\Black_mask.blp", 255f, 255f, 255f, 0f);
                    StartNextRound();
                }, 5f);
            }
            else
            {
                General.InvokeDelayed(() =>
                {
                    CleanUpLastRound();
                }, 2f);
                General.InvokeDelayed(() =>
                {
                    CleanUpLastRound();
                }, 5f);
            }
        }

        public void UnitDropsItem()
        {
            ItemsToCleanUp.Add(GetManipulatedItem());
        }

        public void SelectorUnitSold()
        {
            unit sellingUnit = GetSellingUnit();
            unit soldUnit = GetSoldUnit();
            int sellingUnitID = GetUnitTypeId(sellingUnit);
            int soldUnitID = GetUnitTypeId(soldUnit);
            player selectingPlayer = GetOwningPlayer(sellingUnit);
            PlayerInfo selectingPlayerInfo = PlayerInfo.FromBlzPlayer(selectingPlayer);
            if (sellingUnitID == ID.SelectorRaceBan)
            {
                BuildersBanned++;
                for (int i = 0; i < BuilderBanned.Length; i++)
                {
                    if (soldUnitID == ID.Builders[i])
                    {
                        BuilderBanned[i] = true;
                        General.MsgAll(selectingPlayerInfo.PlayerColor + selectingPlayerInfo.Name + "|r" + " banned |cffffcc00" + ID.BuildersNames[i] + "|r");
                        break;
                    }
                }
                selectingPlayerInfo.HasBannedRace = true;
                RemoveUnit(CurrentSelector);
                CurrentSelector = null;
                RemoveUnit(CurrentSelector2);
                CurrentSelector2 = null;
                RemoveUnit(soldUnit);
                TimeElapsedRaceBan();
            }
            else if (sellingUnitID == ID.SelectorRace)
            {
                BuildersSelected++;
                for (int i = 0; i < BuilderSelected.Length; i++)
                {
                    if (soldUnitID == ID.Builders[i])
                    {
                        BuilderSelected[i] = true;
                        selectingPlayerInfo.BuilderSelected = soldUnitID;
                        General.MsgAll(selectingPlayerInfo.PlayerColor + selectingPlayerInfo.Name + "|r" + " selected |cffffcc00" + ID.BuildersNames[i] + "|r");
                        break;
                    }
                }
                selectingPlayerInfo.HasSelectedRace = true;
                RemoveUnit(CurrentSelector);
                CurrentSelector = null;
                RemoveUnit(CurrentSelector2);
                CurrentSelector2 = null;
                RemoveUnit(soldUnit);
                TimeElapsedRaceSel();
            }
        }

        protected void CleanUpLastRound()
        {
            General.Debug("CleanUpLastRound");
            CleanupUltiInfo();
            Buff.CleanUpRound();
            Sync.CleanupRound();
            CorpseInfo.CleanupRound();
            Sacrifice.Instance.CleanupRound();
            if (structures != null)
            {
                structures.Cleanup();
            }
            if (IncomeTimer != null)
            {
                DestroyTimer(IncomeTimer);
                IncomeTimer = null;
            }
            if (IncomeTexttag != null)
            {
                DestroyTextTag(IncomeTexttag);
                IncomeTexttag = null;
            }
            if (OrbOfLightningTimer != null)
            {
                DestroyTimer(OrbOfLightningTimer);
                OrbOfLightningTimer = null;
            }
            if (RevealUltiTimer != null)
            {
                DestroyTimer(RevealUltiTimer);
                RevealUltiTimer = null;
            }
            if (RoundMaxTime != null)
            {
                DestroyTimer(RoundMaxTime);
                RoundMaxTime = null;
            }
            if (trgCastleDeath != null)
            {
                DestroyTrigger(trgCastleDeath);
                trgCastleDeath = null;
            }
            for (int i = ItemsToCleanUp.Count - 1; i >= 0; i--)
            {
                if (ItemsToCleanUp[i] != null)
                {
                    RemoveItem(ItemsToCleanUp[i]);
                }
            }
            ItemsToCleanUp.Clear();
            UnitInfo.RemoveAllUnits();

            //Remove additional summoned units: mines, robo goblins, ...
            group g = GetUnitsInRectAll(General.WholeMapRect);
            ForGroupBJ(g, () =>
            {
                unit u = GetEnumUnit();
                int id = GetUnitTypeId(u);
                if (id == ID2.RepairGoblin || id == ID.LandMine || id == ID2.Tentacle || General.IsUnitSummoned(u))
                {
                    RemoveUnit(u);
                }
                else
                {
                    //Make sure no trained units survive, in case they didn't receive a UnitInfo due to bug
                    foreach (var pair in ID.StructureTrainUnit)
                    {
                        if (id == pair.Value)
                        {
                            RemoveUnit(u);
                            break;
                        }
                    }
                }
            });
            DestroyGroup(g);

            Abilities.CleanupRound();
            CastleWest = null;
            CastleEast = null;
            BattleActive = false;

            for (int i = 0; i < RoundEndVisibility.Count; i++)
            {
                FogModifierStop(RoundEndVisibility[i]);
                DestroyFogModifier(RoundEndVisibility[i]);
            }
            RoundEndVisibility.Clear();

            MapInit.turnToDay();
        }

        public void StartNextRound()
        {
            if (Modes.mp == 2)
            {
                PlayerInfo.Players[1].Name = PlayerInfo.Players[0].Name;
                SetPlayerName(PlayerInfo.Players[1].BlzPlayer, PlayerInfo.Players[0].Name);
                PlayerInfo.Players[4].Name = PlayerInfo.Players[3].Name;
                SetPlayerName(PlayerInfo.Players[4].BlzPlayer, PlayerInfo.Players[3].Name);
            }
            if (Modes.mp == 3)
            {
                PlayerInfo.Players[1].Name = PlayerInfo.Players[0].Name;
                SetPlayerName(PlayerInfo.Players[1].BlzPlayer, PlayerInfo.Players[0].Name);
                PlayerInfo.Players[2].Name = PlayerInfo.Players[0].Name;
                SetPlayerName(PlayerInfo.Players[2].BlzPlayer, PlayerInfo.Players[0].Name);
                PlayerInfo.Players[4].Name = PlayerInfo.Players[3].Name;
                SetPlayerName(PlayerInfo.Players[4].BlzPlayer, PlayerInfo.Players[3].Name);
                PlayerInfo.Players[5].Name = PlayerInfo.Players[3].Name;
                SetPlayerName(PlayerInfo.Players[5].BlzPlayer, PlayerInfo.Players[3].Name);
            }
            CleanUpLastRound(); //Call again because trained units can survive due to race condition or something.  Note: it's golden shrine of justice
            
            BattleEnded = false;
            UnitLifetimeHandler.RegisterUnitsEnabled = false;
            BuildersBanned = 0;
            BuildersSelected = 0;
            EnableTrigger(trgSelectorSell);
            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                PlayerInfo.Players[i].BuilderSelected = 0;
                PlayerInfo.Players[i].HasBannedRace = false;
                PlayerInfo.Players[i].HasSelectedRace = false;
            }
            for (int i = 0; i < BuilderBanned.Length; i++)
            {
                BuilderBanned[i] = false;
            }
            if (Modes.noulti)
                Round.BuilderBanned[ID.Builders.Length - 1] = true;
            for (int i = 0; i < BuilderSelected.Length; i++)
            {
                BuilderSelected[i] = false;
            }
            ChoiceOnWestSide = GetRandomInt(0, 1) == 0;
            if (Modes.NumRaceBans > 0)
            {
                General.MsgAll("It is now time to ban builders. " + (ChoiceOnWestSide ? "West" : "East") + " side begins.");
                RaceBanTimer = CreateTimer();
                TimerStart(RaceBanTimer, SelectionDuration, false, () => { TimeElapsedRaceBan(); });
                RaceBanTimerDialog = CreateTimerDialog(RaceBanTimer);
                TimerDialogSetTitle(RaceBanTimerDialog, "Builder ban");
                TimerDialogDisplay(RaceBanTimerDialog, true);
                CreateBanSelector();
            }
            else
            {
                TimeElapsedRaceBan();
            }
        }

        protected void CreateBanSelector()
        {
            bool foundAnyPlayer = false;
            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                if (PlayerInfo.Players[i].Involved && PlayerInfo.Players[i].HasBannedRace == false && PlayerInfo.Players[i].TeamWest == ChoiceOnWestSide)
                {
                    General.Debug(PlayerInfo.Players[i].Name + " bans race now.");
                    foundAnyPlayer = true;
                    PlayerInfo.Players[i].HasBannedRace = true;
                    CurrentSelector = CreateUnit(PlayerInfo.Players[i].BlzPlayer, ID.SelectorRaceBan,
                        ChoiceOnWestSide ? PlayerConstants.SpawnWest.X : PlayerConstants.SpawnEast.X,
                        ChoiceOnWestSide ? PlayerConstants.SpawnWest.Y + 100f : PlayerConstants.SpawnEast.Y + 100f, 0f);
                    CurrentSelector2 = CreateUnit(PlayerInfo.Players[i].BlzPlayer, ID.SelectorRaceBan,
                        ChoiceOnWestSide ? PlayerConstants.SpawnWest.X : PlayerConstants.SpawnEast.X,
                        ChoiceOnWestSide ? PlayerConstants.SpawnWest.Y - 100f : PlayerConstants.SpawnEast.Y - 100f, 0f);
                    for (int k = 0; k < BuilderBanned.Length; k++)
                    {
                        if (!BuilderBanned[k])
                        {
                            AddUnitToStock(k < BuilderBanned.Length / 2 ? CurrentSelector : CurrentSelector2, ID.Builders[k], 1, 1);
                        }
                    }
                    break;
                }
            }
            if (!foundAnyPlayer)
            {
                //Try again, this time let the same player ban again
                for (int i = 0; i < PlayerInfo.NumPlayers; i++)
                {
                    if (PlayerInfo.Players[i].Involved && PlayerInfo.Players[i].TeamWest == ChoiceOnWestSide)
                    {
                        General.Debug(PlayerInfo.Players[i].Name + " bans race now.");
                        foundAnyPlayer = true;
                        PlayerInfo.Players[i].HasBannedRace = true;
                        CurrentSelector = CreateUnit(PlayerInfo.Players[i].BlzPlayer, ID.SelectorRaceBan,
                            ChoiceOnWestSide ? PlayerConstants.SpawnWest.X : PlayerConstants.SpawnEast.X,
                            ChoiceOnWestSide ? PlayerConstants.SpawnWest.Y + 100f : PlayerConstants.SpawnEast.Y + 100f, 0f);
                        CurrentSelector2 = CreateUnit(PlayerInfo.Players[i].BlzPlayer, ID.SelectorRaceBan,
                            ChoiceOnWestSide ? PlayerConstants.SpawnWest.X : PlayerConstants.SpawnEast.X,
                            ChoiceOnWestSide ? PlayerConstants.SpawnWest.Y - 100f : PlayerConstants.SpawnEast.Y - 100f, 0f);
                        for (int k = 0; k < BuilderBanned.Length; k++)
                        {
                            if (!BuilderBanned[k])
                            {
                                AddUnitToStock(k < BuilderBanned.Length / 2 ? CurrentSelector : CurrentSelector2, ID.Builders[k], 1, 1);
                            }
                        }
                        break;
                    }
                }
            }
            ChoiceOnWestSide = !ChoiceOnWestSide;
            if (!foundAnyPlayer)
            {
                General.InvokeDelayed(CreateBanSelector, 1f);
            }
        }

        protected void TimeElapsedRaceBan()
        {
            if (CurrentSelector != null)
            {
                BanRandomRace();
                RemoveUnit(CurrentSelector);
                CurrentSelector = null;
                RemoveUnit(CurrentSelector2);
                CurrentSelector2 = null;
            }
            if (BuildersBanned < Modes.NumRaceBans * 2)
            {
                CreateBanSelector();
            }
            if (BuildersBanned == Modes.NumRaceBans * 2)
            {
                DestroyTimerDialog(RaceBanTimerDialog);
                DestroyTimer(RaceBanTimer);
                if (Modes.RandomRaces)
                {
                    for (int i = 0; i < PlayerInfo.NumPlayers; i++)
                    {
                        if (PlayerInfo.Players[i].Involved)
                        {
                            PlayerInfo.Players[i].HasSelectedRace = true;
                            SelRandomRaceForPlayer(PlayerInfo.Players[i]);
                        }
                    }
                    BuildersSelected = PlayerInfo.NumInvolvedPlayers;
                    InitializeBattle();
                }
                else
                {
                    General.MsgAll("It is now time to choose your own builders. " + (ChoiceOnWestSide ? "West" : "East") + " side begins.");
                    RaceSelTimer = CreateTimer();
                    TimerStart(RaceSelTimer, SelectionDuration, false, () => { TimeElapsedRaceSel(); });
                    RaceSelTimerDialog = CreateTimerDialog(RaceSelTimer);
                    TimerDialogSetTitle(RaceSelTimerDialog, "Builder selection");
                    TimerDialogDisplay(RaceSelTimerDialog, true);
                    CreateSelector();
                }
            }
            else
            {
                TimerStart(RaceBanTimer, SelectionDuration, false, () => { TimeElapsedRaceBan(); });
            }
        }

        protected void CreateSelector()
        {
            bool foundAnyPlayer = false;
            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                if (PlayerInfo.Players[i].Involved && PlayerInfo.Players[i].HasSelectedRace == false && PlayerInfo.Players[i].TeamWest == ChoiceOnWestSide)
                {
                    General.Debug(PlayerInfo.Players[i].Name + " selects race now.");
                    foundAnyPlayer = true;
                    PlayerInfo.Players[i].HasSelectedRace = true;
                    CurrentSelector = CreateUnit(PlayerInfo.Players[i].BlzPlayer, ID.SelectorRace,
                        ChoiceOnWestSide ? PlayerConstants.SpawnWest.X : PlayerConstants.SpawnEast.X,
                        ChoiceOnWestSide ? PlayerConstants.SpawnWest.Y + 100f : PlayerConstants.SpawnEast.Y + 100f, 0f);
                    CurrentSelector2 = CreateUnit(PlayerInfo.Players[i].BlzPlayer, ID.SelectorRace,
                        ChoiceOnWestSide ? PlayerConstants.SpawnWest.X : PlayerConstants.SpawnEast.X,
                        ChoiceOnWestSide ? PlayerConstants.SpawnWest.Y - 100f : PlayerConstants.SpawnEast.Y - 100f, 0f);
                    for (int k = 0; k < BuilderSelected.Length; k++)
                    {
                        if (!BuilderBanned[k] && (!Modes.UniqueRaces || !BuilderSelected[k]))
                        {
                            AddUnitToStock(k < BuilderSelected.Length / 2 ? CurrentSelector : CurrentSelector2, ID.Builders[k], 1, 1);
                        }
                    }
                    break;
                }
            }
            ChoiceOnWestSide = !ChoiceOnWestSide;
            if (!foundAnyPlayer)
            {
                General.InvokeDelayed(CreateSelector, 1f);
            }
        }

        protected void TimeElapsedRaceSel()
        {
            if (CurrentSelector != null)
            {
                player selectingPlayer = GetOwningPlayer(CurrentSelector);
                PlayerInfo selectingPlayerInfo = PlayerInfo.FromBlzPlayer(selectingPlayer);
                int index = SelRandomRaceForPlayer(selectingPlayerInfo);
                General.MsgAll(selectingPlayerInfo.PlayerColor + selectingPlayerInfo.Name + "|r" + " randomed |cffffcc00" + ID.BuildersNames[index] + "|r");
                RemoveUnit(CurrentSelector);
                CurrentSelector = null;
                RemoveUnit(CurrentSelector2);
                CurrentSelector2 = null;
            }
            if (BuildersSelected < PlayerInfo.NumInvolvedPlayers)
            {
                CreateSelector();
            }
            if (BuildersSelected == PlayerInfo.NumInvolvedPlayers)
            {
                DestroyTimerDialog(RaceSelTimerDialog);
                DestroyTimer(RaceSelTimer);
                InitializeBattle();
            }
            else
            {
                TimerStart(RaceSelTimer, SelectionDuration, false, () => { TimeElapsedRaceSel(); });
            }
        }

        protected int BanRandomRace()
        {
            BuildersBanned++;
            int rndOffset = GetRandomInt(0, BuilderBanned.Length - 1);
            for (int i = 0; i < BuilderBanned.Length; i++)
            {
                int index = (i + rndOffset) % BuilderBanned.Length;
                if (!BuilderBanned[index])
                {
                    BuilderBanned[index] = true;
                    General.MsgAll("Randomly banned |cffffcc00" + ID.BuildersNames[index] + "|r");
                    return index;
                }
            }
            return -1;
        }

        protected int SelRandomRaceForPlayer(PlayerInfo p)
        {
            BuildersSelected++;
            if (Modes.AllUlti)
            {
                p.BuilderSelected = ID.Builders[ID.Builders.Length - 1];
                return ID.Builders.Length - 1;
            }
            else
            {
                int rndOffset = GetRandomInt(0, BuilderSelected.Length - 1);
                for (int i = 0; i < BuilderSelected.Length; i++)
                {
                    int index = (i + rndOffset) % BuilderSelected.Length;
                    if (!BuilderSelected[index] && !BuilderBanned[index] && p.lastBuilderSelected != ID.Builders[index])
                    {
                        BuilderSelected[index] = true;
                        p.BuilderSelected = ID.Builders[index];
                        p.lastBuilderSelected = ID.Builders[index];
                        return index;
                    }
                }
            }
            return -1;
        }

        public float GetRoundTime()
        {
            return General.GetGameTime() - RoundStartTime;
        }

        protected void InitializeBattle()
        {
            if (BattleActive || BattleEnded)
            {
                return;
            }
            if (CurrentSelector != null)
            {
                RemoveUnit(CurrentSelector);
                CurrentSelector = null;
                RemoveUnit(CurrentSelector2);
                CurrentSelector2 = null;
            }
            DisableTrigger(trgSelectorSell);

            RoundStartTime = General.GetGameTime();

            UnitLifetimeHandler.RegisterUnitsEnabled = true;

            //Orb of lightning
            OrbOfLightningTimer = CreateTimer();
            TimerStart(OrbOfLightningTimer, 900f, false, () => { On15MinRoundTime(); });
            RevealUltiTimer = CreateTimer();
            General.InvokeDelayed(() => { DisplayUltiInfo(true); }, 1f);
            TimerStart(RevealUltiTimer, 60f, false, () => { CleanupUltiInfo(); DisplayUltiInfo(false); });
            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                PlayerInfo.Players[i].VotedDraw = false;
                SetPlayerTechResearched(PlayerInfo.Players[i].BlzPlayer, ID2.Upgrade15MinRoundTime, 0);
                SetPlayerTechResearched(PlayerInfo.Players[i].BlzPlayer, ID2.UpgradeSacrificialStatues, 0);
            }

            //Spawn castles
            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                if (PlayerInfo.Players[i].Involved && PlayerInfo.Players[i].TeamWest)
                {
                    if (!Modes.noItems)
                        CastleWest = CreateUnit(PlayerInfo.Players[i].BlzPlayer, ID.Castle, PlayerConstants.CastleWest.X, PlayerConstants.CastleWest.Y, 270f);
                    else
                        CastleWest = CreateUnit(PlayerInfo.Players[i].BlzPlayer, ID.CastleNI, PlayerConstants.CastleWest.X, PlayerConstants.CastleWest.Y, 270f);
                    
                    if (!Modes.noMercenaries)
                        MercenaryCampWest = CreateUnit(Player(GetPlayerNeutralPassive()), ID.MercenaryCamp, PlayerConstants.MercenaryCampWest.X, PlayerConstants.MercenaryCampWest.Y, 270f);
                    break;
                }
            }
            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                if (PlayerInfo.Players[i].Involved && !PlayerInfo.Players[i].TeamWest)
                {
                    if (!Modes.noItems)
                        CastleEast = CreateUnit(PlayerInfo.Players[i].BlzPlayer, ID.Castle, PlayerConstants.CastleEast.X, PlayerConstants.CastleEast.Y, 270f);
                    else
                        CastleEast = CreateUnit(PlayerInfo.Players[i].BlzPlayer, ID.CastleNI, PlayerConstants.CastleEast.X, PlayerConstants.CastleEast.Y, 270f);

                    if (!Modes.noMercenaries)
                        MercenaryCampEast = CreateUnit(Player(GetPlayerNeutralPassive()), ID.MercenaryCamp, PlayerConstants.MercenaryCampEast.X, PlayerConstants.MercenaryCampEast.Y, 270f);
                    break;
                }
            }
            if (CastleWest == null || CastleEast == null)
            {
                General.MsgAll("Only one castle remains. The game is over.");
                if (!General.DebugMode)
                {
                    return;
                }
            }

            trgCastleDeath = CreateTrigger();
            TriggerAddAction(trgCastleDeath, OnCastleDeath);
            TriggerRegisterDeathEvent(trgCastleDeath, CastleWest);
            TriggerRegisterDeathEvent(trgCastleDeath, CastleEast);

            //Spawn builders
            ID.ultimateBuilderUniqueBuildings.Clear();
            ID2.itemLightningOrbAcquired.Clear();
            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                if (PlayerInfo.Players[i].Involved)
                {
                    float x = PlayerInfo.Players[i].TeamWest ? PlayerConstants.SpawnWest.X : PlayerConstants.SpawnEast.X;
                    float yMiddle = PlayerInfo.Players[i].TeamWest ? PlayerConstants.SpawnWest.Y : PlayerConstants.SpawnEast.Y;

                    float y = yMiddle + 250 - 125 * (i % 3);
                    PlayerInfo.Players[i].BlzBuilder = CreateUnit(PlayerInfo.Players[i].BlzPlayer, PlayerInfo.Players[i].BuilderSelected, x, y, 0f);
                    SelectUnitForPlayerSingle(PlayerInfo.Players[i].BlzBuilder, PlayerInfo.Players[i].BlzPlayer);
                    SetCameraPositionForPlayer(PlayerInfo.Players[i].BlzPlayer, x, y);
                    if (!PlayerInfo.Players[i].Active || PlayerInfo.Players[i].AFK)
                    {
                        if (!Modes.noItems)
                            UnitAddAbility(PlayerInfo.Players[i].BlzBuilder, ID2.AbilitySharedBuilderBuySpellbook);
                        UnitAddAbility(PlayerInfo.Players[i].BlzBuilder, ID2.AbilitySharedBuilderBuyMercenary);
                    }
                    if (!General.DebugMode)
                    {
                        UnitRemoveAbility(PlayerInfo.Players[i].BlzBuilder, ID.AbilityRangeCheck);
                    }

                    //Allowed buildings
                    PlayerInfo.Players[i].UltiIdsAvailToBuild.Clear();
                    //ultimate builder
                    if (PlayerInfo.Players[i].BuilderSelected == ID.Builders[ID.Builders.Length - 1])
                    {
                        string debugUnitsAvail = "ulti avail: ";
                        for (int s = 0; s < ID.StructuresBase.Length; s++)
                        {
                            for (int s2 = 0; s2 < ID.StructuresBase[s].Length; s2++)
                            {
                                SetPlayerUnitAvailableBJ(ID.StructuresBase[s][s2], false, PlayerInfo.Players[i].BlzPlayer);
                            }
                        }
                        List<int> UltiIdsAvailToBuild = new List<int>();
                        for (int col = 0; col < ID.BuildingsForUltimateBuilder[0].Length; col++)
                        {
                            int raceIndex = -1;
                            string building = null;
                            while (true)
                            {
                                raceIndex = GetRandomInt(0, ID.BuildingsForUltimateBuilder.Length - 1);
                                building = ID.BuildingsForUltimateBuilder[raceIndex][col];
                                if (building != null)
                                {
                                    bool legendaryStarter = false;
                                    for (int j = 0; j < ID.StartersForUltimateBuilder.Length; j++)
                                    {
                                        string[] legendaryList = ID.StartersForUltimateBuilder[j];
                                        if (legendaryList.Contains(building))
                                        {
                                            legendaryStarter = true;
                                            break;
                                        }
                                    }

                                    if (!legendaryStarter && !ID.ultimateBuilderUniqueBuildings.Contains(building))
                                    {
                                        ID.ultimateBuilderUniqueBuildings.Add(building);
                                        break;
                                    }
                                }
                            }
                            debugUnitsAvail += ", " + raceIndex + "(" + col + ")";
                            int cc = FourCC(building);
                            UltiIdsAvailToBuild.Add(cc);
                            //SetPlayerUnitAvailableBJ(cc, true, PlayerInfo.Players[i].BlzPlayer);
                        }

                        while (true)
                        {
                            int hotkeyIndex = GetRandomInt(0, ID.StartersForUltimateBuilder.Length - 1);
                            int buildingIndex = GetRandomInt(0, ID.StartersForUltimateBuilder[hotkeyIndex].Length - 1);
                            string building = ID.StartersForUltimateBuilder[hotkeyIndex][buildingIndex];
                            if (building != null && !ID.ultimateBuilderUniqueBuildings.Contains(building))
                            {
                                UltiIdsAvailToBuild.RemoveAt(hotkeyIndex);
                                debugUnitsAvail += ", leg " + hotkeyIndex + "(" + buildingIndex + ")";
                                int cc = FourCC(building);
                                UltiIdsAvailToBuild.Add(cc);
                                ID.ultimateBuilderUniqueBuildings.Add(building);
                                //SetPlayerUnitAvailableBJ(cc, true, PlayerInfo.Players[i].BlzPlayer);
                                break;
                            }
                        }
                        foreach (var cc in UltiIdsAvailToBuild)
                        {
                            PlayerInfo.Players[i].UltiIdsAvailToBuild.Add(cc);
                            SetPlayerUnitAvailableBJ(cc, true, PlayerInfo.Players[i].BlzPlayer);
                        }
                        
                        General.Debug(debugUnitsAvail);
                    }
                    else
                    {
                        for (int s = 0; s < ID.StructuresBase.Length; s++)
                        {
                            for (int s2 = 0; s2 < ID.StructuresBase[s].Length; s2++)
                            {
                                SetPlayerUnitAvailableBJ(ID.StructuresBase[s][s2], true, PlayerInfo.Players[i].BlzPlayer);
                            }
                        }
                    }
                    if (Modes.NoArtillery)
                    {
                        for (int s = 0; s < ID.StructuresArtillery.Length; s++)
                        {
                            SetPlayerUnitAvailableBJ(ID.StructuresArtillery[s], false, PlayerInfo.Players[i].BlzPlayer);
                        }
                    }
                    if (Modes.NoTreasureBox)
                    {
                        SetPlayerUnitAvailableBJ(ID.TreasureBox, false, PlayerInfo.Players[i].BlzPlayer);
                    }
                }
            }

            //Start income +timer
            //PlayerInfo.TaxCurrentlyActive = false;
            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                PlayerInfo.Players[i].income = 5f;
                PlayerInfo.Players[i].NumTreasureBoxes = 0;
                SetPlayerState(PlayerInfo.Players[i].BlzPlayer, PLAYER_STATE_RESOURCE_GOLD, Modes.StartGold);
                SetPlayerState(PlayerInfo.Players[i].BlzPlayer, PLAYER_STATE_RESOURCE_LUMBER, Modes.StartLumber);
                SetPlayerState(PlayerInfo.Players[i].BlzPlayer, PLAYER_STATE_RESOURCE_FOOD_USED, 0);
                SetPlayerState(PlayerInfo.Players[i].BlzPlayer, PLAYER_STATE_FOOD_CAP_CEILING, 9);
                SetPlayerState(PlayerInfo.Players[i].BlzPlayer, PLAYER_STATE_RESOURCE_FOOD_CAP, Modes.StartFood);
            }
            //PlayerInfo.TaxCurrentlyActive = true;
            IncomeTimer = CreateTimer();
            TimerStart(IncomeTimer, Modes.IncomeInterval, true, () => { Income(); });

            if (Modes.TimeLimit > 1f)
            {
                RoundMaxTime = CreateTimer();
                TimerStart(RoundMaxTime, Modes.TimeLimit, false, () => { TimeElapsedRoundTimeLimit(); });
            }
            structures = new Structures();

            General.MsgAll(" ");
            General.MsgAll(Modes.enteredModes);
            General.MsgAll(" ");
            General.MsgAll("May the battle begin!");
            BattleActive = true;

            //CustomMultiboard.CreateBoard();

            CustomMultiboard.NewRound();
            CustomMultiboard.UpdateVictoryDisplay(VictoriesWest, VictoriesEast);
            CustomMultiboard.UpdateRescueStrikeDisplay();
            CustomMultiboard.Restore(); //Just in case it was missing for some reason...
        }

        protected void Income()
        {
            //PlayerInfo.CurrentlyReceivingIncome = true;
            float gameTime = General.GetGameTime();
            /*CurrentTaxFactor = 2.5f * Round.Instance.GetRoundTime() / 60f;
            if (CurrentTaxFactor > 95f)
            {
                CurrentTaxFactor = 95f;
            }*/
            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                float finalIncome = PlayerInfo.Players[i].income;
                int relevantTreasureBoxes = PlayerInfo.Players[i].NumTreasureBoxes;
                if (relevantTreasureBoxes > 0)
                {
                    if (relevantTreasureBoxes > Structures.TreasureBoxIncreasedIncome.Length)
                    {
                        relevantTreasureBoxes = Structures.TreasureBoxIncreasedIncome.Length;
                    }
                    finalIncome *= 1f + Structures.TreasureBoxIncreasedIncome[relevantTreasureBoxes - 1];
                }
                //int incomeInt = R2I(finalIncome);
                int incomeTaxed = Modes.highTaxes ? CalculateProgressiveHighTax(finalIncome) : CalculateProgressiveTax(finalIncome);
                //int taxToPayInt = R2I(incomeInt * Round.Instance.CurrentTaxFactor / 100f);
                //incomeTaxed -= taxToPayInt;
                AdjustPlayerStateBJ(incomeTaxed, PlayerInfo.Players[i].BlzPlayer, PLAYER_STATE_RESOURCE_GOLD);
                //PlayerInfo.Players[i].LastIncomeUntaxed = incomeInt;
                PlayerInfo.Players[i].LastIncomeTaxed = incomeTaxed;
                General.MsgPlayer(PlayerInfo.Players[i].BlzPlayer, "Income: |cffffcc00" + incomeTaxed + "|r");

                //AFK handling
                if (PlayerInfo.Players[i].Active && !PlayerInfo.Players[i].AFK)
                {
                    if (gameTime - PlayerInfo.Players[i].LastClickGameTime > PlayerInfo.AFKTimeoutSeconds)
                    {
                        PlayerInfo.Players[i].AFK = true;
                        General.MsgAll(PlayerInfo.Players[i].PlayerColor + PlayerInfo.Players[i].Name + "|r is AFK. Allies took control over his builder.", 3f);
                        if (PlayerInfo.Players[i].BlzBuilder != null)
                        {
                            if (!Modes.noItems)
                                UnitAddAbility(PlayerInfo.Players[i].BlzBuilder, ID2.AbilitySharedBuilderBuySpellbook);
                            UnitAddAbility(PlayerInfo.Players[i].BlzBuilder, ID2.AbilitySharedBuilderBuyMercenary);
                        }
                        PlayerInfo.Players[i].UpdateAllyControl(true);
                        CustomMultiboard.Restore();
                    }
                }
            }
            //PlayerInfo.CurrentlyReceivingIncome = false;
            UpdateIncomeText();
        }

        /*private static int calculateHighTax(double income)
        {
            if (income < 25)
                return (int)Math.Round(income);

            double taxRate = 10.0d;
            int multiplier = (int)(income / 25);
            if (multiplier > 10)
                multiplier = 10;

            double tax = income * (taxRate / 100 * multiplier);

            return (int)Math.Round(income - tax);
        }*/

        private static int CalculateProgressiveHighTax(double income)
        {
            if (income == 5)
                return 5;

            double[] max = { 0, 12.5, 25, 37.5, 50, 62.5, 75, 87.5, 100, 112.5, 125, 137.5, 9000 };
            double[] rate = { 0, 0, .10, .20, .30, .40, .50, .60, .70, .74, .78, .80, .90 };
            double left = income;
            double tax = 0.0d;
            for (int i = 1; i < max.Length && left > 0; i++)
            {
                double df = Math.Min(max[i] - max[i - 1], left);
                tax += rate[i] * df;
                left -= df;
            }

            return (int)Math.Round(income - tax);
        }

        // https://stackoverflow.com/questions/29322416/basic-java-income-tax
        private static int CalculateProgressiveTax(double income)
        {
            if (income == 5)
                return 5;

            double[] max = { 0, 15, 30, 50, 75, 110, 175, 275, 425, 675, 9000 };
            double[] rate = { 0, -.10, .05, .23, .30, .45, .50, .80, .89, .94, .95 };
            double left = income;
            double tax = 0.0d;
            for (int i = 1; i < max.Length && left > 0; i++)
            {
                double df = Math.Min(max[i] - max[i - 1], left);
                tax += rate[i] * df;
                left -= df;
            }

            return (int)Math.Round(income - tax);
        }

        public static int CalculateReverseBountyTax(int bounty)
        {
            if (bounty == 1)
                return 1;

            double taxedBounty;
            if (bounty <= 9)
                taxedBounty = (1 - 0.6) * bounty;
            else if (bounty <= 16)
                taxedBounty = (1 - 0.2) * bounty;
            else
                taxedBounty = bounty;

            if (Modes.highTaxes)
            {
                taxedBounty = (1 - 0.2) * taxedBounty;
            }
            return (int) Math.Round(taxedBounty);
        }

        public void On15MinRoundTime()
        {
            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                SetPlayerTechResearched(PlayerInfo.Players[i].BlzPlayer, ID2.Upgrade15MinRoundTime, 1);
                if (Modes.Statues)
                {
                    SetPlayerTechResearched(PlayerInfo.Players[i].BlzPlayer, ID2.UpgradeSacrificialStatues, 1);
                }
            }
        }

        public void ApplyDraw()
        {
            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                PlayerInfo.Players[i].VotedDraw = false;
            }
            General.MsgAll("The players decided to end this round early.");
            OnDraw();
        }

        public void ApplyXR()
        {
            Modes.NumRounds += 1;
            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                PlayerInfo.Players[i].VotedXR = false;
            }
            if (GameOver)
            {
                General.MsgAll("Number of victories required increased to |cffffcc00" + Modes.NumRounds + "|r. This game will continue!", 7f);
                GameOver = false;
                //Wait for already sheduled cleanup to finish
                General.InvokeDelayed(() =>
                {
                    CinematicFadeBJ(bj_CINEFADETYPE_FADEIN, 0.5f, "ReplaceableTextures\\CameraMasks\\Black_mask.blp", 255f, 255f, 255f, 0f);
                    StartNextRound();
                }, 3.1f);
            }
            else
            {
                General.MsgAll("Number of victories required increased to |cffffcc00" + Modes.NumRounds + "|r", 7f);
            }
            CustomMultiboard.UpdateTitle();
        }

        public void UpdateIncomeText()
        {
            /*if (IncomeTexttag == null)
            {
                IncomeTexttag = CreateTextTag();
                SetTextTagPermanent(IncomeTexttag, true);
                SetTextTagPos(IncomeTexttag, 220f, 1900f, 0f);
                SetTextTagVisibility(IncomeTexttag, true);
            }*/
            int playersWest = 0;
            int playersEast = 0;
            int avgWest = 0;
            int avgEast = 0;
            //int tax = R2I(CurrentTaxFactor);
            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                if (PlayerInfo.Players[i].Involved)
                {
                    if (i < 3)
                    {
                        playersWest++;
                        avgWest += PlayerInfo.Players[i].LastIncomeTaxed;
                    }
                    else
                    {
                        playersEast++;
                        avgEast += PlayerInfo.Players[i].LastIncomeTaxed;
                    }
                }
            }
            CustomMultiboard.updateIncomeDisplay(avgWest, avgEast);
            /*if (playersWest > 0)
            {
                avgWest /= playersWest;
            }
            if (playersEast > 0)
            {
                avgEast /= playersEast;
            }
            string s = "Avg. inc. West: |cffffcc00" + avgWest + "|r   East: |cffffcc00" + avgEast + "|r|nr%";
            SetTextTagText(IncomeTexttag, s, 0.0276f);*/

        }

        public void CleanupUltiInfo()
        {
            foreach (var pair in UltiBuildings)
            {
                RemoveUnit(pair.Key);
            }
            UltiBuildings.Clear();

            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                foreach (var img in PlayerInfo.Players[i].UltiInfoImages)
                {
                    DestroyImage(img);
                }
                PlayerInfo.Players[i].UltiInfoImages.Clear();
                if (PlayerInfo.Players[i].UltiInfoText != null)
                {
                    DestroyTextTag(PlayerInfo.Players[i].UltiInfoText);
                    PlayerInfo.Players[i].UltiInfoText = null;
                }
                if (PlayerInfo.Players[i].UltiVisibility != null)
                {
                    FogModifierStop(PlayerInfo.Players[i].UltiVisibility);
                    DestroyFogModifier(PlayerInfo.Players[i].UltiVisibility);
                    PlayerInfo.Players[i].UltiVisibility = null;
                }
            }
        }

        public void DisplayUltiInfo(bool AlliesOnlyOverride)
        {
            player PassivePlayer = Player(PLAYER_NEUTRAL_PASSIVE);
            player localplayer = GetLocalPlayer();
            int localplayerID = GetPlayerId(localplayer);
            bool anyUlti = false;
            //Dictionary<unit, player> UltiBuildings = new Dictionary<unit, player>();

            unit tmpUnitForSkinId = CreateUnit(Player(PLAYER_NEUTRAL_PASSIVE), ID.CastTargetDummy, 0, 0, 0);
            int invisibleSkinId = BlzGetUnitSkin(tmpUnitForSkinId);
            RemoveUnit(tmpUnitForSkinId);

            //float z = 300f;
            //for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            int[] playerDisplayOrder = { 2, 1, 0, 5, 4, 3 };
            for (int k = 0; k < playerDisplayOrder.Length; k++)
            {
                int i = playerDisplayOrder[k];
                if (PlayerInfo.Players[i].Involved)
                {
                    bool isUlti = PlayerInfo.Players[i].BuilderSelected == ID.Builders[ID.Builders.Length - 1];
                    if (isUlti)
                    {
                        anyUlti = true;
                        bool visible = (Modes.KnownUlti && !AlliesOnlyOverride) || (localplayerID < 3 && i < 3) || (localplayerID >= 3 && i >= 3);
                        float x = (i < 3) ? -1284f : 74f;
                        float y = (i % 3) * -200f - 1476f;

                        texttag text = CreateTextTag();
                        PlayerInfo.Players[i].UltiInfoText = text;
                        SetTextTagPermanent(text, true);
                        SetTextTagPos(text, x, y, 0f);
                        SetTextTagVisibility(text, visible);
                        SetTextTagText(text, PlayerInfo.Players[i].PlayerColor + PlayerInfo.Players[i].Name + "|r structures: ", 0.0138f);
                        y -= 128f;

                        foreach (var id in PlayerInfo.Players[i].UltiIdsAvailToBuild)
                        {
                            //Image has image border bug so I used units instead.

                            unit u = CreateUnit(PassivePlayer, id, x, y, 270f);
                            UnitAddAbility(u, ID2.AbilityRoot);
                            IssueImmediateOrder(u, "unroot");
                            BlzSetUnitRealField(u, UNIT_RF_SIGHT_RADIUS, 0f);
                            UnitAddAbility(u, ID2.AbilityCargoHold); //Prevents attack
                            UnitAddAbility(u, ID.AbilityLocust);
                            SetUnitInvulnerable(u, true);
                            //UnitAddAbility(u, ID2.AbilityPermanentInvisibility);
                            //UnitAddAbility(u, ID2.AbilityGhost);
                            ResetUnitAnimation(u);
                            SetUnitUseFood(u, false);
                            BlzSetUnitMaxMana(u, 0);
                            foreach (var abilID in ID2.AllBuildingAuras)
                            {
                                UnitRemoveAbility(u, abilID);
                            }
                            UltiBuildings.Add(u, PlayerInfo.Players[i].BlzPlayer);

                            if (!visible) BlzSetUnitSkin(u, invisibleSkinId);

                            x += 128f;
                        }
                    }
                }
            }
            if (anyUlti)
            {
                if (!Modes.KnownUlti)
                {
                    General.InvokeDelayed(() =>
                    {
                        foreach (var pair in UltiBuildings)
                        {
                            BlzSetUnitRealField(pair.Key, UNIT_RF_SIGHT_RADIUS, 0f); //Doesn't work the first time, sometimes.
                            //UnitAddAbility(pair.Key, ID2.AbilityPermanentInvisibility);
                            //UnitAddAbility(pair.Key, ID2.AbilityGhost);
                        }
                    }, 5f);
                }
                //if (!Modes.KnownUlti)
                //{
                //    General.InvokeDelayed(() =>
                //    {
                //        foreach (var pair in UltiBuildings)
                //        {
                //            SetUnitOwner(pair.Key, pair.Value, true);
                //            UnitAddAbility(pair.Key, ID2.AbilityPermanentInvisibility);
                //            UnitAddAbility(pair.Key, ID2.AbilityGhost);
                //        }
                //    }, 15f);
                //}
                //General.InvokeDelayed(() =>
                //{
                    if (Modes.KnownUlti && !AlliesOnlyOverride)
                    {
                        General.MsgAll("Ultimate builder information has been revealed in the south of the map |cffffcc00for all players|r.");
                    }
                    else
                    {
                        if (AlliesOnlyOverride)
                        {
                            General.MsgAll("Ultimate builder information has been revealed in the south of the map |cffffcc00for allies only|r.");
                            if (Modes.KnownUlti)
                            {
                                General.MsgAll("(For other players it will be revealed soon.)");
                            }
                        }
                    }
                    rect r = Rect(-1284, -2100f, 1284f, -1500f);
                    for (int i = 0; i < PlayerInfo.NumPlayers; i++)
                    {
                        PlayerInfo.Players[i].UltiVisibility = CreateFogModifierRect(PlayerInfo.Players[i].BlzPlayer, FOG_OF_WAR_VISIBLE, r, true, true);
                        FogModifierStart(PlayerInfo.Players[i].UltiVisibility);
                    }
                    RemoveRect(r);
                //}, 30f);
            }
        }
    }
}
