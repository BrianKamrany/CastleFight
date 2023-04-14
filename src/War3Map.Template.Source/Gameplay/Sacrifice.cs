using System;
using System.Collections.Generic;
using War3Map.Template.Common.Constants;
using static War3Api.Common;
using static War3Api.Blizzard;

namespace War3Map.Template.Source
{
    class Sacrifice
    {
        public static Sacrifice Instance;
        public static readonly int SacrificeThresholdLife = 1000;
        public static readonly int MassConfusionCount = 5;

        protected bool[] PlayerSacrificing;
        protected int[] SacrificedLife;
        protected int[] SacrificeEffect;
        protected effect[] StatueEffect;
        protected timer[] SacrificeTimer;
        protected unit[] StatueBlzUnit;
        protected unit[] RakanishuBlzUnit;

        protected int[] LightningCharges;
        public bool AnyLightningChargesActive = false;

        public Sacrifice()
        {
            Instance = this;
            PlayerSacrificing = new bool[PlayerInfo.NumPlayers];
            StatueEffect = new effect[PlayerInfo.NumPlayers];
            SacrificeTimer = new timer[PlayerInfo.NumPlayers];
            StatueBlzUnit = new unit[PlayerInfo.NumPlayers];
            SacrificedLife = new int[PlayerInfo.NumPlayers];
            SacrificeEffect = new int[PlayerInfo.NumPlayers];
            LightningCharges = new int[PlayerInfo.NumPlayers];
            RakanishuBlzUnit = new unit[PlayerInfo.NumPlayers];
            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                PlayerSacrificing[i] = false;
                StatueEffect[i] = null;
                SacrificeTimer[i] = null;
                SacrificedLife[i] = 0;
                LightningCharges[i] = 0;
                RakanishuBlzUnit[i] = null;
            }

            var trgSpell = CreateTrigger();
            TriggerRegisterAnyUnitEventBJ(trgSpell, EVENT_PLAYER_UNIT_SPELL_CAST);
            TriggerAddAction(trgSpell, OnSpell);

            group g = GetUnitsInRectAll(General.WholeMapRect);
            ForGroupBJ(g, () =>
            {
                unit u = GetEnumUnit();
                int id = GetUnitTypeId(u);
                if (id == ID2.SacrificialStatue)
                {
                    player p = GetOwningPlayer(u);
                    int pid = GetPlayerId(p);
                    StatueBlzUnit[pid] = u;
                }
            });
            DestroyGroup(g);
        }

        static public bool SacrificeUnit(unit uTrained, player owner)
        {
            int pid = GetPlayerId(owner);
            if (pid >= Instance.PlayerSacrificing.Length || !Instance.PlayerSacrificing[pid])
            {
                return false;
            }
            int life = R2I(GetUnitStateSwap(UNIT_STATE_MAX_LIFE, uTrained));
            for (int i = ID.UnitsDoubleSpawn.Length - 1; i >= 0; i--)
            {
                if (ID.UnitsDoubleSpawn[i] == GetUnitTypeId(uTrained))
                {
                    life = life + life;
                    break;
                }
            }
            Instance.SacrificedLife[pid] += life;
            UnitInfo.RemoveUnitInfo(uTrained, true);
            DestroyEffect(AddSpecialEffect(Models.SoulDischarge, GetUnitX(uTrained), GetUnitY(uTrained)));
            if (Instance.SacrificedLife[pid] > SacrificeThresholdLife)
            {
                Instance.SacrificedLife[pid] -= SacrificeThresholdLife;
                Instance.CastEffect(PlayerInfo.Players[pid], owner, pid);
            }
            return true;
        }

        public void StopSacrificeForPlayer(int pid)
        {
            PlayerSacrificing[pid] = false;
            if (StatueEffect[pid] != null)
            {
                DestroyEffect(StatueEffect[pid]);
            }
            if (SacrificeTimer[pid] != null)
            {
                DestroyTimer(SacrificeTimer[pid]);
            }
            StatueEffect[pid] = null;
            SacrificeTimer[pid] = null;
            RakanishuBlzUnit[pid] = null;
            SacrificedLife[pid] = 0;
        }

        public void CleanupRound()
        {
            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                StopSacrificeForPlayer(i);
            }
        }

        public void OnSpell()
        {
            unit u = GetTriggerUnit();
            int id = GetUnitTypeId(u);
            if (id != ID2.SacrificialStatue)
            {
                if (AnyLightningChargesActive && !IsUnitType(u, UNIT_TYPE_STRUCTURE))
                {
                    Instance.TryStrikeCasterWithLightningCharge(u);
                }
                return;
            }

            //Sacrifice dummy spells; start sacrificing.
            int abilID = GetSpellAbilityId();
            player p = GetOwningPlayer(u);
            int pid = GetPlayerId(p);
            PlayerInfo pInfo = PlayerInfo.FromBlzPlayer(p);
            StopSacrificeForPlayer(pid);
            SacrificeTimer[pid] = CreateTimer();
            TimerStart(SacrificeTimer[pid], 30f, false, () =>
            {
                StopSacrificeForPlayer(pid);
            });
            PlayerSacrificing[pid] = true;
            float statueX = GetUnitX(StatueBlzUnit[pid]);
            float statueY = GetUnitY(StatueBlzUnit[pid]);
            StatueEffect[pid] = AddSpecialEffect(Models.FountainSouls, statueX, statueY);
            string enemyCastleString = pInfo.TeamWest ? "|cffff3333Eastern Castle|r" : "|cffff3333Western Castle|r";
            for (int i = ID2.AbilitiesSacrifice.Length - 1; i >= 0; i--)
            {
                if (ID2.AbilitiesSacrifice[i] == abilID)
                {
                    General.MsgAll(pInfo.PlayerColor + pInfo.Name + "|r: " + ID2.TextsSacrifice[i].Replace("_", enemyCastleString));
                    SacrificeEffect[pid] = i;
                    break;
                }
            }
        }

        static public void DebugAddCharge(int SacrificeType)
        {
            if (SacrificeType == 1)
            {
                Instance.SacrificeEffect[3] = SacrificeType;
                Instance.CastEffect(PlayerInfo.Players[3], PlayerInfo.Players[3].BlzPlayer, 3);
            }
            else
            {
                Instance.SacrificeEffect[0] = SacrificeType;
                Instance.CastEffect(PlayerInfo.Players[0], PlayerInfo.Players[0].BlzPlayer, 0);
            }
        }

        public void CastEffect(PlayerInfo pInfo, player p, int pid)
        {
            unit uTarget;
            effect e;
            switch (SacrificeEffect[pid])
            {
                case 0:
                    uTarget = Buff.FindTargetUnit(ID2.AbilityCFC1UnholyFury, relativeTo: p, allowDoubleBuff: false, allied: true, retriesIfHasBuffAlready: 20);
                    if (uTarget != null)
                    {
                        e = AddSpecialEffectTarget(Models.HolyLight, uTarget, "chest");
                        BlzSetSpecialEffectColor(e, 255, 0, 0);
                        DestroyEffect(e);
                        UnitAddAbility(uTarget, ID2.AbilityCFC1UnholyFury);
                    }
                    break;
                case 1:
                    LightningCharges[pid] = LightningCharges[pid]+1;
                    AnyLightningChargesActive = true;
                    break;
                case 2:
                    if (UnitInfo.Units.Count > 250)
                    {
                        float x = General.RandomFloat(-700f, 700f);
                        float y = General.RandomFloat(-750f, 750f);
                        unit spawnedUnit = CreateUnit(p, ID2.CFC3WaterElemental, x, y, 0f);
                        DestroyEffect(AddSpecialEffectTarget(Models.NagaDeath, spawnedUnit, "origin"));
                        UnitApplyTimedLife(spawnedUnit, ID2.BuffTimedLife, 20f);
                        SetUnitAbilityLevel(spawnedUnit, ID2.AbilityCFC3CrushingWave, 2);
                    }
                    else
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            float x = General.RandomFloat(-700f, 700f);
                            float y = General.RandomFloat(-750f, 750f);
                            unit spawnedUnit = CreateUnit(p, ID2.CFC3WaterElemental, x, y, 0f);
                            DestroyEffect(AddSpecialEffectTarget(Models.NagaDeath, spawnedUnit, "origin"));
                            UnitApplyTimedLife(spawnedUnit, ID2.BuffTimedLife, 20f);
                        }
                    }
                    break;
                case 3:
                    List<UnitInfo> confusedUnits = new List<UnitInfo>(MassConfusionCount);
                    List<player> confusedUnitsOriginalOwners = new List<player>(MassConfusionCount);
                    for (int i = 0; i < MassConfusionCount; i++)
                    {
                        uTarget = Buff.FindTargetUnit(ID2.AbilityMassConfusionDummy, relativeTo: p, allowDoubleBuff: false, allied: false);
                        if (uTarget != null)
                        {
                            UnitInfo info = UnitInfo.GetUnitInfo(uTarget);
                            if (info != null)
                            {
                                confusedUnits.Add(info);
                                confusedUnitsOriginalOwners.Add(GetOwningPlayer(uTarget));
                                DestroyEffect(AddSpecialEffectTarget(Models.FeralSpirit, uTarget, "chest"));
                                info.ChangeOwner(p);
                                IssueImmediateOrder(uTarget, "stop");
                                Buff.CastOnTarget(uTarget, ID2.AbilityMassConfusionDummy);
                            }
                            else
                            {
                                General.Error("MassConfusion target has no UnitInfo: " + GetUnitName(uTarget) + " aka " + uTarget);
                            }
                        }
                    }
                    if (confusedUnits.Count > 0)
                    {
                        General.InvokeDelayed(() => 
                        {
                            for (int i = confusedUnits.Count-1; i >= 0; i--)
                            {
                                if (UnitInfo.GetUnitInfo(confusedUnits[i].BlzUnit) != null)
                                {
                                    confusedUnits[i].ChangeOwner(confusedUnitsOriginalOwners[i]);
                                    Buff.CastOnTarget(confusedUnits[i].BlzUnit, ID2.AbilityCFC4Stun);
                                }
                            }
                        }, 3f);
                    }
                    break;
                case 4:
                    uTarget = Buff.FindTargetUnit(0, relativeTo: p, allowDoubleBuff: true, allied: false);
                    if (uTarget != null)
                    {
                        Explosion.Spawn(pInfo.BlzBuilder, 0f, GetUnitX(uTarget), GetUnitY(uTarget), 200f, TargetFunc: (unit targ, unit dmger) =>
                        {
                            Buff.CastOnTarget(targ, ID2.AbilityCFC5Freeze, p);
                        });
                    }
                    break;
                case 5:
                    if (RakanishuBlzUnit[pid] == null)
                    {
                        float x = pid < 3 ? PlayerConstants.SpawnWest.X : PlayerConstants.SpawnEast.X;
                        float y = pid < 3 ? PlayerConstants.SpawnWest.Y : PlayerConstants.SpawnEast.Y;
                        RakanishuBlzUnit[pid] = CreateUnit(p, ID2.Rakanishu, x, y, 0f);
                        UnitApplyTimedLife(RakanishuBlzUnit[pid], ID2.BuffTimedLife, 180f);
                        SelectUnitForPlayerSingle(RakanishuBlzUnit[pid], p);
                        SetCameraPositionForPlayer(p, x, y);
                        //UnitInfo info = UnitInfo.RegisterNewUnit(RakanishuBlzUnit[pid]);
                        //UnitInfo.AddUnitToTargetingLists(info); //Better not, then it is not reordered.
                        Rakanishu.RegisterRakanishu(RakanishuBlzUnit[pid]);
                    }
                    if (RakanishuBlzUnit[pid] != null && UnitAlive(RakanishuBlzUnit[pid]))
                    {
                        SetUnitLifePercentBJ(RakanishuBlzUnit[pid], 100f);
                        int newlevel = GetUnitAbilityLevel(RakanishuBlzUnit[pid], ID2.AbilityCFC6RakanishuBash) + 1;
                        if (newlevel > 20) newlevel = 20;
                        SetUnitAbilityLevel(RakanishuBlzUnit[pid], ID2.AbilityCFC6RakanishuBash, newlevel);
                        SetUnitAbilityLevel(RakanishuBlzUnit[pid], ID2.AbilityCFC6RakanishuEvasion, newlevel);
                    }
                    break;
            }
        }

        public void TryStrikeCasterWithLightningCharge(unit caster)
        {
            player casterOwner = GetOwningPlayer(caster);
            bool teamWest = GetPlayerId(casterOwner) < 3;
            int startIndex;
            int stopIndex;
            if (teamWest)
            {
                startIndex = 3;
                stopIndex = PlayerInfo.NumPlayers;
            }
            else
            {
                startIndex = 0;
                stopIndex = 3;
            }
            for (int i = startIndex; i < stopIndex; i++)
            {
                if (LightningCharges[i] > 0)
                {
                    LightningCharges[i] = LightningCharges[i] - 1;
                    Buff.CastOnTarget(caster, ID2.AbilityCFC4Stun);
                    Buff.CastOnTarget(caster, ID2.AbilityCFC2ForkedLightning, PlayerInfo.Players[i].BlzPlayer);

                    //Check if any charges remaining for any player
                    if (LightningCharges[i] == 0)
                    {
                        for (int k = 0; k < PlayerInfo.NumPlayers; k++)
                        {
                            if (LightningCharges[i] > 0)
                            {
                                break;
                            }
                            else if (k == PlayerInfo.NumPlayers - 1)
                            {
                                AnyLightningChargesActive = false;
                            }
                        }
                    }
                    break;
                }
            }
        }
    }
}
