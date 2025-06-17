using System;
using System.Collections.Generic;
using War3Map.Template.Common.Constants;
using static War3Api.Common;
using static War3Api.Blizzard;

namespace War3Map.Template.Source
{
    class Abilities
    {
        static public Abilities Instance;
        static protected timer PeriodicTimer = null;
        protected List<unit> ArtilleriesEast = new List<unit>();
        protected List<unit> ArtilleriesWest = new List<unit>();
        public List<unit> ActiveAssassins = new List<unit>();
        public List<unit> AssassinsWithoutMana = new List<unit>();
        public Dictionary<unit, int> UniqueCastDummies = new Dictionary<unit, int>(); //Filled by Buff class
        public Dictionary<unit, int> RescueStrikeUnitsKilled = new Dictionary<unit, int>(); //Cleared by Round cleanup
        protected Dictionary<unit, int> ElementalTowerAttacksOnUnit = new Dictionary<unit, int>();
        protected Dictionary<unit, unit> ElementalTowerAttackingUnit = new Dictionary<unit, unit>();
        protected Dictionary<unit, float> ElementalTowerAttackingTime = new Dictionary<unit, float>();
        protected Dictionary<unit, unit> ElectrifiedWeaponTargetPerAttacker = new Dictionary<unit, unit>();
        protected List<unit> ManaGenerators = new List<unit>();
        protected List<unit> ManaGeneratorTargets = new List<unit>();
        protected List<unit> FrostOrbs = new List<unit>();
        protected List<lightning> ManaGeneratorLightnings = new List<lightning>();
        protected int LinkerGatheredLifeWest = 0;
        protected int LinkerGatheredLifeEast = 0;

        static public readonly int[] JusticeShrineReviveChances = { 16, 28, 37, 44, 50 };
        static public readonly float WarlockCooldown = 12f;
        static public readonly float WarlockDmg = 270f;
        static public readonly float WarlockAoe = 370f;
        static public readonly float GjallarhornAoe = 600f;
        static public readonly float MassEnsnareAoe = 400f;
        static public readonly float PeriodicTimerDeltaTime = 3f;
        static public readonly float ManaGenerated = 0.3f * PeriodicTimerDeltaTime;
        static public readonly float ManaGeneratedHalf = 0.5f * ManaGenerated;

        public Abilities()
        {
            Instance = this;

            var trgCastEffect = CreateTrigger();
            TriggerRegisterAnyUnitEventBJ(trgCastEffect, EVENT_PLAYER_UNIT_SPELL_EFFECT);
            TriggerAddAction(trgCastEffect, OnCast);

            var trgCastFinish = CreateTrigger();
            TriggerRegisterAnyUnitEventBJ(trgCastFinish, EVENT_PLAYER_UNIT_SPELL_FINISH);
            TriggerAddAction(trgCastFinish, OnCastFinish);

            var trgCastChannel = CreateTrigger();
            TriggerRegisterAnyUnitEventBJ(trgCastChannel, EVENT_PLAYER_UNIT_SPELL_CHANNEL);
            TriggerAddAction(trgCastChannel, OnChannel);

            var trgUnitAttacked = CreateTrigger();
            TriggerRegisterAnyUnitEventBJ(trgUnitAttacked, EVENT_PLAYER_UNIT_ATTACKED);
            TriggerAddAction(trgUnitAttacked, OnUnitAttacked);

            var trgUnitDamaged = CreateTrigger();
            TriggerRegisterAnyUnitEventBJ(trgUnitDamaged, EVENT_PLAYER_UNIT_DAMAGED);
            TriggerAddAction(trgUnitDamaged, OnUnitDamaged);

            var trgUnitSummoned = CreateTrigger();
            TriggerRegisterAnyUnitEventBJ(trgUnitSummoned, EVENT_PLAYER_UNIT_SUMMON);
            TriggerAddAction(trgUnitSummoned, OnUnitSummoned);

            var trgUnitOrdered = CreateTrigger();
            TriggerRegisterAnyUnitEventBJ(trgUnitOrdered, EVENT_PLAYER_UNIT_ISSUED_UNIT_ORDER);
            TriggerRegisterAnyUnitEventBJ(trgUnitOrdered, EVENT_PLAYER_UNIT_ISSUED_POINT_ORDER);
            TriggerRegisterAnyUnitEventBJ(trgUnitOrdered, EVENT_PLAYER_UNIT_ISSUED_TARGET_ORDER);
            TriggerAddAction(trgUnitOrdered, OnUnitOrdered);

            var trgLeave = CreateTrigger();
            TriggerRegisterLeaveRegion(trgLeave, General.CreateRegionFromRect(General.EastCastleAreaRect), null);
            TriggerRegisterLeaveRegion(trgLeave, General.CreateRegionFromRect(General.WestCastleAreaRect), null);
            TriggerAddAction(trgLeave, UnitLeavesCastleArea);

            if (PeriodicTimer == null)
            {
                PeriodicTimer = CreateTimer();
                TimerStart(PeriodicTimer, PeriodicTimerDeltaTime, true, () => { OnPeriodicTimer(); });
            }
        }

        static public void OnUnitDied(unit u, unit uKiller)
        {
            int id = GetUnitTypeId(uKiller);
            int idVictim = GetUnitTypeId(u);
            if (id == ID.TrollTrapper || id == ID.TrollTrapperUlti)
            {
                IssueImmediateOrder(uKiller, "berserk");
            }
            else if (id == ID.AvengingSpirit1)
            {
                float currentLife = GetUnitStateSwap(UNIT_STATE_LIFE, uKiller);
                float adjustment = GetUnitStateSwap(UNIT_STATE_MAX_LIFE, uKiller) * .14f;
                SetUnitLifeBJ(uKiller, currentLife + adjustment);
            }
            else if (id == ID.avatarofVengeance)
            {
                float currentLife = GetUnitStateSwap(UNIT_STATE_LIFE, uKiller);
                float adjustment = GetUnitStateSwap(UNIT_STATE_MAX_LIFE, uKiller) * .2f;
                SetUnitLifeBJ(uKiller, currentLife + adjustment);
            }
            else if (id == ID2.Vampire)
            {
                if (!IsUnitType(u, UNIT_TYPE_MECHANICAL) && !IsUnitType(u, UNIT_TYPE_STRUCTURE) && !General.IsUnitSummonedOrDummy(u))
                {
                    player p = GetOwningPlayer(uKiller);
                    float x = GetUnitX(u);
                    float y = GetUnitY(u);
                    unit uSpawned = CreateUnit(p, ID2.VampireLesser, x, y, 0f);
                    UnitInfo.registerNewAdhocUnit(uSpawned, summoned: true);
                    DestroyEffect(AddSpecialEffect(Models.PossessionMissile, x, y));
                    ExplodeUnitBJ(u);
                    return;
                }
            }
            else if (id == ID2.VampireGreater)
            {
                if (!IsUnitType(u, UNIT_TYPE_MECHANICAL) && !IsUnitType(u, UNIT_TYPE_STRUCTURE) && !General.IsUnitSummonedOrDummy(u))
                {
                    player p = GetOwningPlayer(uKiller);
                    float x = GetUnitX(u);
                    float y = GetUnitY(u);
                    unit uSpawned = CreateUnit(p, ID2.Vampire, x, y, 0f);
                    UnitInfo.registerNewAdhocUnit(uSpawned, summoned: true);
                    DestroyEffect(AddSpecialEffect(Models.PossessionMissile, x, y));
                    ExplodeUnitBJ(u);
                    return;
                }
            }
            int elementalTowerAttacksOnUnit;
            if (Instance.ElementalTowerAttacksOnUnit.TryGetValue(u, out elementalTowerAttacksOnUnit))
            {
                float lastattacktime;
                if (elementalTowerAttacksOnUnit >= 5 && Instance.ElementalTowerAttackingTime.TryGetValue(u, out lastattacktime) && General.GetGameTime() - lastattacktime < 8f)
                {
                    unit damager = uKiller;
                    unit tower;
                    if (Instance.ElementalTowerAttackingUnit.TryGetValue(u, out tower) && tower != null)
                    {
                        damager = tower;
                    }
                    if (damager != null)
                    {
                        player p = GetOwningPlayer(damager);
                        float x = GetUnitX(u);
                        float y = GetUnitY(u);
                        Buff.CastOnLocation(x, y, ID.AbilityElementalFrostNova, p, UseCastTargetDummy: true);
                        if (elementalTowerAttacksOnUnit >= 10)
                        {
                            Explosion.Spawn(damager, 0f, x, y, 300f, TargetFunc: (unit targ, unit dmger) =>
                            {
                                //Static field
                                DestroyEffect(AddSpecialEffectTarget(Models.FarseerMissile, targ, "chest"));
                                UnitDamageTarget(dmger, targ, GetUnitStateSwap(UNIT_STATE_LIFE, targ) * 0.1f, false, false, ATTACK_TYPE_NORMAL, DAMAGE_TYPE_FIRE, WEAPON_TYPE_WHOKNOWS);
                            });
                            Buff.CastOnLocation(x, y, ID.AbilityElementalChainLightning, p, UseCastTargetDummy: true);
                        }
                    }
                }
            }
            if (idVictim == ID.avatarofVengeance)
            {
                if (!IsUnitType(uKiller, UNIT_TYPE_STRUCTURE))
                    UnitDamageTarget(u, uKiller, 350f, false, false, ATTACK_TYPE_CHAOS, DAMAGE_TYPE_NORMAL, WEAPON_TYPE_WHOKNOWS);
            }
            else if (idVictim == ID2.CFC3WaterElemental)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = Buff.FindTargetUnit(0, relativeTo: p, allowDoubleBuff: true, allied: false, groundOnly: true);
                if (uTarget == null)
                {
                    float xTarget = GetUnitX(u) + (GetPlayerId(p) < 3 ? 200f : -200f);
                    float yTarget = GetUnitY(u) + GetRandomReal(-200f, 200f);
                    Buff.CastOnLocation(xTarget, yTarget, ID2.AbilityCFC3CrushingWave, asPlayer: p, missileOriginUnit: u);
                }
                else
                {
                    float xTarget = GetUnitX(uTarget);
                    float yTarget = GetUnitY(uTarget);
                    Buff.CastOnLocation(xTarget, yTarget, ID2.AbilityCFC3CrushingWave, asPlayer: p, missileOriginUnit: u);
                }
            }

            if (IsUnitType(uKiller, UNIT_TYPE_PEON))
            {
                int killCount;
                Instance.RescueStrikeUnitsKilled.TryGetValue(uKiller, out killCount);
                killCount++;
                Instance.RescueStrikeUnitsKilled[uKiller] = killCount;
            }

            if (GetUnitAbilityLevel(u, ID2.AbilityCFC1UnholyFury) > 0)
            {
                Explosion.Spawn(u, 200f, GetUnitX(u), GetUnitY(u), 300f, effectModel1: Models.BloodStampede, effectModel2: Models.VolcanoDeath);
            }

            Instance.CleanupUnit(u);
        }

        static public void OnUnitRemoved(unit u)
        {
            int idRemoved = GetUnitTypeId(u);
            Instance.CleanupUnit(u);
        }

        static public void CleanupRound()
        {
            foreach (unit u in Instance.FrostOrbs)
            {
                RemoveUnit(u);
            }
            Instance.FrostOrbs.Clear();
            Instance.RescueStrikeUnitsKilled.Clear();
            Instance.ActiveAssassins.Clear();
            Instance.AssassinsWithoutMana.Clear();
            Instance.ElementalTowerAttacksOnUnit.Clear();
            Instance.ElementalTowerAttackingUnit.Clear();
            Instance.ElementalTowerAttackingTime.Clear();
            Instance.ManaGenerators.Clear();
            Instance.ManaGeneratorTargets.Clear();
            Instance.ManaGeneratorLightnings.Clear();
            Instance.ElectrifiedWeaponTargetPerAttacker.Clear();
        }

        public void CleanupUnit(unit u)
        {
            int id = GetUnitTypeId(u);
            if (id == ID.Artillery)
            {
                ArtilleriesWest.Remove(u);
                ArtilleriesEast.Remove(u);
            }
            else if (id == ID2.FrostOrbDummy)
            {
                FrostOrbs.Remove(u);
            }
            else if (id == ID.CastDummy)
            {
                if (UniqueCastDummies.ContainsKey(u))
                {
                    UniqueCastDummies.Remove(u);
                    RemoveUnit(u);
                }
            }
            else if (id == ID.ManaGenerator)
            {
                int index = -1;
                for (int i = ManaGenerators.Count - 1; i >= 0; i--)
                {
                    if (ManaGenerators[i] == u)
                    {
                        index = i;
                        break;
                    }
                }
                if (index > -1)
                {
                    ManaGenerators.RemoveAt(index);
                    ManaGeneratorTargets.RemoveAt(index);
                    DestroyLightning(ManaGeneratorLightnings[index]);
                    ManaGeneratorLightnings.RemoveAt(index);
                }
            }
            else if (id == ID.Assassin1 || id == ID.Assassin2)
            {
                Instance.ActiveAssassins.Remove(u);
                Instance.AssassinsWithoutMana.Remove(u);
            }
            ElementalTowerAttacksOnUnit.Remove(u);
            ElementalTowerAttackingUnit.Remove(u);
            ElementalTowerAttackingTime.Remove(u);
        }

        public void OnPeriodicTimer()
        {
            foreach(unit u in ArtilleriesWest)
            {
                location loc = GetRandomLocInRect(General.EastCastleAreaRect);
                IssuePointOrderLoc(u, "attackground", loc);
                RemoveLocation(loc);
            }
            foreach (unit u in ArtilleriesEast)
            {
                location loc = GetRandomLocInRect(General.WestCastleAreaRect);
                IssuePointOrderLoc(u, "attackground", loc);
                RemoveLocation(loc);
            }
            for (int i = FrostOrbs.Count - 1; i >= 0; i--)
            {
                unit u = FrostOrbs[i];
                if (!IsUnitAliveBJ(u) || IsUnitHidden(u))
                {
                    FrostOrbs.RemoveAt(i);
                    continue;
                }
                player p = GetOwningPlayer(u);
                float x = GetUnitX(u);
                float y = GetUnitY(u);
                Buff.CastOnTargetsInArea(x, y, 800f, ID2.AbilityWorldFreezerRoots, p, maxAmount: 3, canTargetStructures: false, enemiesOnly: true);
                int currentOrder = GetUnitCurrentOrder(u);
                if (currentOrder == 0)
                {
                    y = -y;
                    bool teamWest = GetPlayerId(p) < 3;
                    if (teamWest)
                    {
                        if (x <= 500f)
                        {
                            x = General.MapSize;
                        }
                        else
                        {
                            x = -General.MapSize;
                        }
                    }
                    else
                    {
                        if (x >= -500f)
                        {
                            x = -General.MapSize;
                        }
                        else
                        {
                            x = General.MapSize;
                        }
                    }
                    IssuePointOrder(u, "move", x, y);
                }
            }
            foreach (unit uAss in ActiveAssassins)
            {
                location loc = Location(GetUnitX(uAss), GetUnitY(uAss));
                player p = GetOwningPlayer(uAss);
                group g = GetUnitsInRangeOfLocAll(1300f, loc);
                unit primaryTarget = null;
                unit secondaryTarget = null;
                ForGroupBJ(g, () =>
                {
                    unit u = GetEnumUnit();
                    bool enemy = IsUnitEnemy(u, p);
                    if (General.IsUnitMissleOrDummy(u) || !UnitAlive(u) || !enemy || IsUnitType(u, UNIT_TYPE_FLYING) || IsUnitType(u, UNIT_TYPE_STRUCTURE)) return;
                    bool lightArmor = ConvertDefenseType(BlzGetUnitIntegerField(u, UNIT_IF_DEFENSE_TYPE)) == DEFENSE_TYPE_LIGHT;
                    if (lightArmor)
                    {
                        primaryTarget = u;
                    }
                    else if (BlzGetUnitMaxMana(u) > 1)
                    {
                        secondaryTarget = u;
                    }
                });
                DestroyGroup(g);
                RemoveLocation(loc);
                if (primaryTarget != null)
                {
                    IssueTargetOrder(uAss, "attack", primaryTarget);
                }
                else if (secondaryTarget != null)
                {
                    IssueTargetOrder(uAss, "attack", secondaryTarget);
                }
                else
                {
                    bool teamWest = GetPlayerId(p) < 3;
                    UnitInfo.ReorderUnitMove(uAss);
                }
            }
            for (int i = Instance.AssassinsWithoutMana.Count - 1; i >= 0; i--)
            {
                if (GetUnitStateSwap(UNIT_STATE_MANA, Instance.AssassinsWithoutMana[i]) > 50f)
                {
                    IssueImmediateOrder(Instance.AssassinsWithoutMana[i], "windwalk");
                    Instance.ActiveAssassins.Add(Instance.AssassinsWithoutMana[i]);
                    Instance.AssassinsWithoutMana.RemoveAt(i);
                }
            }
            
            for (int i = Instance.ManaGenerators.Count - 1; i >= 0; i--)
            {
                float mana = GetUnitStateSwap(UNIT_STATE_MANA, Instance.ManaGenerators[i]);
                if (mana >= ManaGenerated)
                {
                    SetUnitManaBJ(Instance.ManaGenerators[i], mana - ManaGenerated);
                    int targetID = GetUnitTypeId(Instance.ManaGeneratorTargets[i]);
                    float manaTarget = GetUnitStateSwap(UNIT_STATE_MANA, Instance.ManaGeneratorTargets[i]);
                    if (targetID == ID.BooksConjurationRain || targetID == ID.BooksConjurationMeteor || targetID == ID.ObeliskOfElements)
                    {
                        SetUnitManaBJ(Instance.ManaGeneratorTargets[i], manaTarget + ManaGenerated);
                    }
                    else
                    {
                        SetUnitManaBJ(Instance.ManaGeneratorTargets[i], manaTarget + ManaGeneratedHalf);
                    }
                }
            }
            UnitInfo.ReorderIdleUnits();
        }

        static public void OnUnitEntersMap(UnitInfo u)
        {
            int id = GetUnitTypeId(u.BlzUnit);
            if (id == ID.Artillery)
            {
                if (u.IsTeamWest)
                {
                    Instance.ArtilleriesWest.Add(u.BlzUnit);
                }
                else
                {
                    Instance.ArtilleriesEast.Add(u.BlzUnit);
                }
            }
            else if (id == ID.lordBurizaHarpoonist)
            {
                float x = GetUnitX(u.BlzUnit);
                float y = GetUnitY(u.BlzUnit);

                SetUnitX(u.BlzUnit, u.IsTeamWest ? x : x + 250);
                SetUnitY(u.BlzUnit, u.IsTeamWest ? y + 300 : y + 300);
            }
            else if (id == ID4.orcishSiegeDecimator)
            {
                float x = GetUnitX(u.BlzUnit);
                float y = GetUnitY(u.BlzUnit);

                SetUnitX(u.BlzUnit, u.IsTeamWest ? x : x + 250);
                SetUnitY(u.BlzUnit, u.IsTeamWest ? y + 300 : y + 300);
            }
        }

        static unit lastAttackerDamagerAscended = null;
        static unit lastAttackerDamagerAscended2 = null;
        public void OnUnitDamaged()
        {
            unit uAttacker = GetEventDamageSource();
            int idAttacker = GetUnitTypeId(uAttacker);
            unit uVictim = GetTriggerUnit();
            int idVictim = GetUnitTypeId(uVictim);
            attacktype attacktype = BlzGetEventAttackType();
            damagetype damagetype = BlzGetEventDamageType();
            weapontype weapontype = BlzGetEventWeaponType();
            float eventdamage = GetEventDamage();

            if (idVictim == ID.GreaterWindElemental && eventdamage > 0)
            {
                float mana = GetUnitStateSwap(UNIT_STATE_MANA, uVictim);
                SetUnitManaBJ(uVictim, mana + eventdamage);
            }
            else /*if (idAttacker == ID4.creatureOfTheUniverse && MathRound(eventdamage) == 1)
            {
                player p = GetOwningPlayer(uAttacker);
                PlayerInfo pInfo = PlayerInfo.FromBlzPlayer(p);

                attacktype attackType = ID4.attackTypes[GetRandomInt(0, ID4.attackTypes.Length - 1)];
                UnitDamageTarget(uAttacker, uVictim, 200f, false, false, attackType, DAMAGE_TYPE_UNKNOWN, WEAPON_TYPE_WHOKNOWS);
            }
            else*/ if (idAttacker == ID4.LightArcher && MathRound(eventdamage) == 1)
            {
                if (lastAttackerDamagerAscended != null && lastAttackerDamagerAscended == uAttacker)
                    return;

                lastAttackerDamagerAscended = uAttacker;

                float damage = 300;
                if (IsUnitType(uVictim, UNIT_TYPE_STRUCTURE) || GetUnitAbilityLevel(uVictim, ID.LegendaryAbility) > 0)
                {
                    damage = damage / 2;
                }

                SetUnitAnimation(uAttacker, "Stand, Channel");
                DestroyEffect(AddSpecialEffect(Models.HolyLight, GetUnitX(uVictim), GetUnitY(uVictim)));

                float currentLife = GetUnitStateSwap(UNIT_STATE_LIFE, uVictim);
                if (currentLife > damage)
                {
                    SetUnitLifeBJ(uVictim, GetUnitStateSwap(UNIT_STATE_LIFE, uVictim) - damage);
                } else
                {
                    UnitDamageTarget(uAttacker, uVictim, 1000, false, false, ATTACK_TYPE_CHAOS, DAMAGE_TYPE_DIVINE, WEAPON_TYPE_WHOKNOWS);
                }

                General.InvokeDelayed(() =>
                {
                    lastAttackerDamagerAscended = null;
                }, 0.1f);
            }
            else if (UnitHasBuffBJ(uAttacker, ID4.AscensionBuff) && MathRound(eventdamage) != 0 && MathRound(eventdamage) != 1000)
            {
                /*General.Error("" + attacktype);
                General.Error("" + damagetype);
                General.Error("" + weapontype);
                General.Error("" + eventdamage);*/

                if (lastAttackerDamagerAscended2 != null && lastAttackerDamagerAscended2 == uAttacker)
                    return;

                lastAttackerDamagerAscended2 = uAttacker;

                float damage = 150;
                if (IsUnitType(uVictim, UNIT_TYPE_STRUCTURE) || GetUnitAbilityLevel(uVictim, ID.LegendaryAbility) > 0)
                {
                    damage = damage / 2;
                }

                float currentLife = GetUnitStateSwap(UNIT_STATE_LIFE, uVictim);
                if (currentLife > damage)
                {
                    SetUnitLifeBJ(uVictim, GetUnitStateSwap(UNIT_STATE_LIFE, uVictim) - damage);
                }
                else
                {
                    UnitDamageTarget(uAttacker, uVictim, 1000, false, false, ATTACK_TYPE_CHAOS, DAMAGE_TYPE_DIVINE, WEAPON_TYPE_WHOKNOWS);
                }

                General.InvokeDelayed(() =>
                {
                    lastAttackerDamagerAscended2 = null;
                }, 0.1f);
            }
            if (idAttacker == ID3.MasterOfElements && !IsUnitType(uVictim, UNIT_TYPE_STRUCTURE) && GetEventDamage() > 2f)
            {
                if (GetRandomInt(0, 1) == 0)
                {
                    Buff.CastOnTarget(uVictim, ID3.AbilityMasterElementsFrost, GetOwningPlayer(uAttacker));
                }
                else
                {
                    Buff.CastOnTarget(uVictim, ID3.AbilityMasterElementsFire, GetOwningPlayer(uAttacker));
                }
            }
            unit electrifiedWeaponAttackedUnit;
            if (ElectrifiedWeaponTargetPerAttacker.TryGetValue(uAttacker, out electrifiedWeaponAttackedUnit))
            {
                if (electrifiedWeaponAttackedUnit == uVictim)
                {
                    ElectrifiedWeaponTargetPerAttacker.Remove(uAttacker);
                    Buff.CastOnTarget(uVictim, ID3.AbilityElectrifiedWeaponAcidBomb, GetOwningPlayer(uAttacker));
                }
            }
        }

        public void OnUnitAttacked()
        {
            unit uAttacker = GetAttacker();
            unit uVictim = GetTriggerUnit();
            int idVictim = GetUnitTypeId(uVictim);
            int idAttacker = GetUnitTypeId(uAttacker);

            if (UnitHasBuffBJ(uVictim, ID4.MoonshineBlessing))
            {
                UnitRemoveBuffBJ(ID4.MoonshineBlessing, uVictim);
                player p = GetOwningPlayer(uVictim);
                float x = GetUnitX(uVictim);
                float y = GetUnitY(uVictim);
                Buff.CastInstant(x, y, ID.AbilitySilverGlade, asPlayer: p);
            }
            if (GetUnitAbilityLevel(uAttacker, ID.AbilityObeliskElementsDummy2) > 0)
            {
                ElectrifiedWeaponTargetPerAttacker.Add(uAttacker, uVictim);
            }
            /*if (idAttacker == ID.Warlock)
            {
                if (BlzGetUnitAbilityCooldownRemaining(uAttacker, ID.AbilityWarlockParasite) <= 0.0001f && GetUnitStateSwap(UNIT_STATE_MANA, uAttacker) > 35f && !IsUnitType(uVictim, UNIT_TYPE_STRUCTURE) && idVictim != ID2.Tentacle && idVictim != ID.AncientWondersWisp)
                {
                    General.InvokeDelayed(() =>
                    {
                        IssueImmediateOrder(uAttacker, "stop");
                        IssueTargetOrder(uAttacker, "parasite", uVictim);
                    }, 0.1f);

                }
            }
            else*/ if (idVictim == ID.Keeper && !(idAttacker == ID2.Tentacle || idVictim == ID2.Tentacle))
            {
                if (BlzGetUnitAbilityCooldownRemaining(uVictim, ID.AbilitySummonTreants) <= 0.0001f && GetUnitStateSwap(UNIT_STATE_MANA, uVictim) > 100f)
                {
                    IssueImmediateOrder(uVictim, "spiritwolf");
                }
            }
            else if (idAttacker == ID.Keeper && !(idAttacker == ID2.Tentacle || idVictim == ID2.Tentacle))
            {
                if (BlzGetUnitAbilityCooldownRemaining(uAttacker, ID.AbilitySummonTreants) <= 0.0001f && GetUnitStateSwap(UNIT_STATE_MANA, uAttacker) > 100f)
                {
                    IssueImmediateOrder(uAttacker, "spiritwolf");
                }
            }
            else if (idAttacker == ID.lunaticGoblin)
            {
                IssueImmediateOrder(uAttacker, "stop");
                //IssueImmediateOrder(uAttacker, "selfdestruct");
                //IssueTargetOrder(uAttacker, "selfdestruct", uVictim);
                IssuePointOrderById(uAttacker, OrderId("selfdestruct"), GetUnitX(uAttacker), GetUnitY(uAttacker));
            }
            else if (idVictim == ID.AncientKeeper)
            {
                if (BlzGetUnitAbilityCooldownRemaining(uVictim, ID.AbilitySummonTreantsAncient) <= 0.0001f && GetUnitStateSwap(UNIT_STATE_MANA, uVictim) > 100f)
                {
                    IssueImmediateOrder(uVictim, "spiritwolf");
                }
            }
            else if (idAttacker == ID.AncientKeeper)
            {
                if (BlzGetUnitAbilityCooldownRemaining(uAttacker, ID.AbilitySummonTreantsAncient) <= 0.0001f && GetUnitStateSwap(UNIT_STATE_MANA, uAttacker) > 100f)
                {
                    IssueImmediateOrder(uAttacker, "spiritwolf");
                }
            }
            else if (idVictim == ID.NagaSiren && !(idAttacker == ID2.Tentacle || idVictim == ID2.Tentacle))
            {
                if (BlzGetUnitAbilityCooldownRemaining(uVictim, ID.AbilitySummonLobsters) <= 0.0001f && GetUnitStateSwap(UNIT_STATE_MANA, uVictim) > 70f)
                {
                    IssueImmediateOrder(uVictim, "spiritwolf");
                }
            }
            else if (idAttacker == ID.NagaSiren && !(idAttacker == ID2.Tentacle || idVictim == ID2.Tentacle))
            {
                if (BlzGetUnitAbilityCooldownRemaining(uAttacker, ID.AbilitySummonLobsters) <= 0.0001f && GetUnitStateSwap(UNIT_STATE_MANA, uAttacker) > 70f)
                {
                    IssueImmediateOrder(uAttacker, "spiritwolf");
                }
            }
            else if (idVictim == ID.Bear1)
            {
                if (GetUnitLifePercent(uVictim) < 30f && BlzGetUnitAbilityCooldownRemaining(uVictim, ID.AbilityBearHowl) <= 0.0001f)
                {
                    CastHibernation(uVictim, 1);
                }
                else if (GetRandomInt(0, 99) < 15)
                {
                    IssueImmediateOrder(uVictim, "berserk");
                }
            }
            else if (idVictim == ID.Bear2)
            {
                if (GetUnitLifePercent(uVictim) < 30f && BlzGetUnitAbilityCooldownRemaining(uVictim, ID.AbilityBearHowl) <= 0.0001f)
                {
                    CastHibernation(uVictim, 2);
                }
                else if (GetRandomInt(0, 99) < 20)
                {
                    IssueImmediateOrder(uVictim, "berserk");
                }
            }
            else /*if (idVictim == ID.GreaterWindElemental)
            {
                if (GetUnitLifePercent(uVictim) < 10f && GetUnitAbilityLevel(uVictim, ID2.AbilityParasiteWindElemental) == 0)
                {
                    //UnitAddAbility(uVictim, ID.AbilityKaboomWind);
                    UnitAddAbility(uVictim, ID2.AbilityParasiteWindElemental);
                    IssueImmediateOrder(uVictim, "parasiteon");
                }
            }
            else*/ if (idVictim == ID.GreaterWaterElemental)
            {
                if (BlzGetUnitAbilityCooldownRemaining(uVictim, ID.AbilityWaterIllusions) <= 0.0001f)
                {
                    IssueImmediateOrder(uVictim, "mirrorimage");
                }
            }
            /*else if (idVictim == ID.LesserLightningEle)
            {
                if (GetRandomInt(0, 99) < 15 && General.DistanceSquared(GetUnitX(uAttacker) - GetUnitX(uVictim), GetUnitY(uAttacker) - GetUnitY(uVictim)) < 40000f)
                {
                    Buff.CastOnTarget(uAttacker, ID.AbilityLightningEleStun);
                }
            }
            else if (idVictim == ID.GreaterLightningEle)
            {
                if (GetRandomInt(0, 99) < 30 && General.DistanceSquared(GetUnitX(uAttacker) - GetUnitX(uVictim), GetUnitY(uAttacker) - GetUnitY(uVictim)) < 40000f)
                {
                    Buff.CastOnTarget(uAttacker, ID.AbilityLightningEleStun, abilityLevel: 2);
                }
            }*/
            else if (idAttacker == ID.energyTower)
            {
                if (GetRandomInt(0, 99) < 15)
                {
                    player p = GetOwningPlayer(uAttacker);
                    float x = GetUnitX(uAttacker);
                    float y = GetUnitY(uAttacker);
                    Buff.CastOnTarget(uVictim, ID.energyTowerChainLightning, p, missileOriginUnit: uAttacker, uniqueDummy: true);
                }
            }
            else if (idAttacker == ID2.GreaterFireEle && !(idAttacker == ID2.Tentacle || idVictim == ID2.Tentacle))
            {
                if (GetRandomInt(0, 99) < 2)
                {
                    IssueImmediateOrder(uAttacker, "spiritwolf");
                }
                UnitInfo.ReorderUnitDelayed(uAttacker);
            }
            else if (idAttacker == ID2.FireEle && !(idAttacker == ID2.Tentacle || idVictim == ID2.Tentacle))
            {
                if (GetRandomInt(0, 99) < 1)
                {
                    IssueImmediateOrder(uAttacker, "spiritwolf");
                }
                UnitInfo.ReorderUnitDelayed(uAttacker);
            }
            else if (idVictim == ID.Goliath)
            {
                if (!UnitHasBuffBJ(uAttacker, ID.BuffGoliathIgnite))
                {
                    Buff.CastOnTarget(uAttacker, ID.AbilityGoliathIgnite);
                }
            }
            else if (idAttacker == ID.ElementalTower)
            {
                int attacksOnUnit;
                ElementalTowerAttacksOnUnit.TryGetValue(uVictim, out attacksOnUnit);
                if (!UnitHasBuffBJ(uVictim, ID.BuffIncinerate))
                {
                    attacksOnUnit = 0;
                }
                attacksOnUnit++;
                ElementalTowerAttacksOnUnit[uVictim] = attacksOnUnit;
                ElementalTowerAttackingUnit[uVictim] = uAttacker;
                ElementalTowerAttackingTime[uVictim] = General.GetGameTime();
            }
            else if (idAttacker == ID.TidalGuardian)
            {
                player p = GetOwningPlayer(uAttacker);
                unit uTarget = Buff.FindTargetUnit(0, relativeTo: p, allowDoubleBuff: true, allied: false, groundOnly: true);
                if (uTarget == null)
                {
                    float xTarget = 0f;
                    float yTarget = GetRandomReal(-General.MapSizeVertical, General.MapSizeVertical) * 0.5f;
                    Buff.CastOnLocation(xTarget, yTarget, ID.AbilityCrushingWave, asPlayer: p, missileOriginUnit: uAttacker);
                }
                else
                {
                    float xTarget = GetUnitX(uTarget);
                    float yTarget = GetUnitY(uTarget);
                    Buff.CastOnLocation(xTarget, yTarget, ID.AbilityCrushingWave, asPlayer: p, missileOriginUnit: uAttacker);
                }
            }
            else if (idAttacker == ID.Assassin1 || idAttacker == ID.Assassin2)
            {
                if (GetUnitStateSwap(UNIT_STATE_MANA, uAttacker) > 50f)
                {
                    IssueImmediateOrder(uAttacker, "windwalk");
                }
                else
                {
                    ActiveAssassins.Remove(uAttacker);
                    AssassinsWithoutMana.Add(uAttacker);
                }
            }
            else if (idAttacker == ID2.LichKing)
            {
                if (GetRandomInt(0, 99) < 15 && !IsUnitType(uVictim, UNIT_TYPE_STRUCTURE) && GetUnitAbilityLevel(uVictim, ID.LegendaryAbility) == 0)
                {
                    location l1 = GetUnitLoc(uAttacker);
                    location l2 = GetUnitLoc(uVictim);
                    float z1 = GetLocationZ(l1) + 50f;
                    float z2 = GetLocationZ(l2) + 50f;
                    DestroyEffect(AddSpecialEffectTarget(Models.ManaBurn, uVictim, "chest"));
                    lightning ltng = AddLightningEx(LightningCode.ManaBurn, true, GetUnitX(uAttacker), GetUnitY(uAttacker), z1, GetUnitX(uVictim), GetUnitY(uVictim), z2);
                    RemoveLocation(l1);
                    RemoveLocation(l2);
                    SetUnitLifeBJ(uAttacker, GetUnitStateSwap(UNIT_STATE_LIFE, uAttacker) + GetUnitStateSwap(UNIT_STATE_LIFE, uVictim) * 0.5f);
                    UnitDamageTarget(uAttacker, uVictim, 99999f, false, true, ATTACK_TYPE_NORMAL, DAMAGE_TYPE_FIRE, WEAPON_TYPE_WHOKNOWS);
                    PauseUnit(uAttacker, true);
                    SetUnitAnimation(uAttacker, "spell");
                    QueueUnitAnimation(uAttacker, "stand");
                    General.InvokeDelayed(() =>
                    {
                        PauseUnit(uAttacker, false);
                        DestroyLightning(ltng);
                    }, 0.6f);
                }
                else if (GetRandomInt(0, 99) < 10)
                {
                    Buff.CastOnLocation(GetUnitX(uVictim), GetUnitY(uVictim), ID2.AbilityDeathDecay, GetOwningPlayer(uAttacker), uniqueDummy: true);
                }
            }
            /*else if (idAttacker == ID2.Incubus)
            {
                if ((GetRandomInt(0, 99) < 10) && (GetUnitAbilityLevel(uVictim, ID.LegendaryAbility) < 1) && !IsUnitType(uVictim, UNIT_TYPE_STRUCTURE) && !General.IsUnitSummonedOrDummy(uVictim) && !UnitHasBuffBJ(uVictim, ID2.BuffMassConfusion))
                {
                    UnitInfo uInfo = UnitInfo.GetUnitInfo(uVictim);
                    if (uInfo != null)
                    {
                        DestroyEffect(AddSpecialEffect(Models.DarkRitual, GetUnitX(uVictim), GetUnitY(uVictim)));
                        uInfo.ChangeOwner(GetOwningPlayer(uAttacker));
                        UnitInfo.ReorderUnit(uInfo.BlzUnit);
                        PauseUnit(uAttacker, true);
                        SetUnitAnimation(uAttacker, "spell");
                        QueueUnitAnimation(uAttacker, "stand");
                        General.InvokeDelayed(() =>
                        {
                            PauseUnit(uAttacker, false);
                        }, 0.6f);
                    }
                    else
                    {
                        General.Error("Incubus target has no UnitInfo: " + GetUnitName(uVictim) + " aka " + uVictim);
                    }
                }
            }*/
            if (Sacrifice.Instance.AnyLightningChargesActive && !IsUnitType(uAttacker, UNIT_TYPE_STRUCTURE) && GetRandomInt(0, 3) == 0 && ID2.PassiveCasterIDs.ContainsKey(idAttacker))
            {
                Sacrifice.Instance.TryStrikeCasterWithLightningCharge(uAttacker);
            }
        }

        public void OnCastFinish()
        {
            unit u = GetTriggerUnit();
            int id = GetUnitTypeId(u);
            int abilID = GetSpellAbilityId();
            if (abilID == ID.AbilityRessurection || abilID == ID.AbilityPrayerDummy3Resurect || abilID == ID.AbilityBearBerserk1 || abilID == ID.AbilityBearBerserk2 || abilID == ID.AbilityBerserk || abilID == ID.AbilitySummonTreants)
            {
                player p = GetOwningPlayer(u);
                bool teamWest = PlayerInfo.FromBlzPlayer(p).TeamWest;
                UnitInfo.ReorderUnit(u);
                if (abilID == ID.AbilityRessurection || abilID == ID.AbilityPrayerDummy3Resurect)
                {
                    UnitInfo.AddMissingUnitInfosNearPoint(GetUnitX(u), GetUnitY(u));
                }
            }
            else if (abilID == ID.AbilityBlizzard || abilID == ID.AbilityMonsoon || abilID == ID.AbilityMeteorShower || abilID == ID.AbilityStarfall)
            {
                UnitRemoveAbility(u, abilID);
            }
            else if (abilID == ID.AbilityBuilderDivineStrike)
            {
                UnitRemoveAbility(u, ID.AbilityBuilderDivineStrike);

                General.InvokeDelayed(() =>
                {
                    for (int i = 0; i < ID.addBackDivineStrikes_temp.Count; i++)
                    {
                        UnitAddAbility(ID.addBackDivineStrikes_temp[i], ID.AbilityBuilderDivineStrike);
                        //SetUnitAbilityLevel(PlayerInfo.Players[i].BlzBuilder, ID.AbilityBuilderDivineStrike, 1);
                    }
                }, 1f);

                General.InvokeDelayed(() =>
                {
                    int killCount;
                    RescueStrikeUnitsKilled.TryGetValue(u, out killCount);
                    player p = GetOwningPlayer(u);
                    PlayerInfo pInfo = PlayerInfo.FromBlzPlayer(p);
                    General.MsgAll(pInfo.PlayerColor + pInfo.Name + "|r killed |cffffcc00" + killCount + "|r units with his divine strike.");
                    CustomMultiboard.UpdateRescueStrikeDisplay();
                }, 1.25f);
            }
            else if (abilID == ID.AbilityBroodMotherInfest)
            {
                IssueImmediateOrder(u, "webon");
                UnitInfo.ReorderUnit(u);
            }
            else if (abilID == ID.AbilityBroodMotherWeb)
            {
                IssueImmediateOrder(u, "parasiteon");
                UnitInfo.ReorderUnit(u);
            }
            if (id == ID.CastDummy)
            {
                if (UniqueCastDummies.ContainsKey(u))
                {
                    UniqueCastDummies.Remove(u);
                    General.InvokeDelayed(() =>
                    {
                        RemoveUnit(u);
                    }, 5f);
                   
                }
            }
        }

        public void OnCast()
        {
            unit u = GetTriggerUnit();
            int id = GetUnitTypeId(u);
            if (id == ID.CastDummy)
            {
                return;
            }
            int abilID = GetSpellAbilityId();
            if (id == ID.Warlock)
            {
                player p = GetOwningPlayer(u);
                bool west = PlayerInfo.FromBlzPlayer(p).TeamWest;
                float x = GetUnitX(u);
                float y = GetUnitY(u);
                Explosion.Spawn(u, WarlockDmg, x, y, WarlockAoe, effectModel1: Models.WispExplode);
                IssuePointOrder(u, "move", x + (west ? -2000f : 2000f), y);
                UnitRemoveAbility(u, ID.AbilityWarlockBrillianceAura);
                General.InvokeDelayed(() =>
                {
                    UnitInfo.ReorderUnit(u);
                    UnitAddAbility(u, ID.AbilityWarlockBrillianceAura);
                }, WarlockCooldown);
            }
            else if (id == ID4.creatureOfTheUniverse)
            {
                unit uTarget = GetSpellTargetUnit();
                player p = GetOwningPlayer(u);
                Buff.CastOnTarget(uTarget, ID4.celestialStrike, asPlayer: p, EnergyShieldApplies: false, missileOriginUnit: u);
                UnitInfo.ReorderUnit(u);
            }
            else if(id == ID.HolyWarrior)
            {
                player p = GetOwningPlayer(u);
                float x = GetUnitX(u);
                float y = GetUnitY(u);
                Buff.CastInstant(x, y, ID.AbilityPrayerDummy1, p);
                Buff.CastInstant(x, y, ID.AbilityPrayerDummy2, p);
                Buff.CastInstant(x, y, ID.AbilityPrayerDummy3Resurect, p);
            }
            else if (id == ID.Gjallarhorn)
            {
                player p = GetOwningPlayer(u);
                float x = GetUnitX(u);
                float y = GetUnitY(u);
                effect e1 = AddSpecialEffect(Models.Taunt, x, y);
                DestroyEffect(e1);
                Buff.CastOnTargetsInArea(x, y, GjallarhornAoe, ID.AbilityGjallarhornBloodlust, asPlayer: p);
            }
            else if (id == ID.lordBurizaHarpoonist)
            {
                unit uTarget = GetSpellTargetUnit();
                if (uTarget == null)
                    return;

                float x = GetUnitX(uTarget);
                float y = GetUnitY(uTarget);

                int uTargetType = GetUnitTypeId(uTarget);
                bool assassin = uTargetType == ID.Assassin1 || uTargetType == ID.Assassin2;
                bool heavyArmor = ConvertDefenseType(BlzGetUnitIntegerField(uTarget, UNIT_IF_DEFENSE_TYPE)) == DEFENSE_TYPE_LARGE;
                float maxHp = GetUnitStateSwap(UNIT_STATE_MAX_LIFE, uTarget);
                float hp = GetUnitStateSwap(UNIT_STATE_LIFE, uTarget);
                bool injured = (maxHp == 0) ? true : (hp / maxHp) < 0.8;
                bool legendary = GetUnitAbilityLevel(uTarget, ID.LegendaryAbility) > 0;
                bool mercenary = uTargetType == ID.lordBurizaHarpoonist || uTargetType == ID4.orcishSiegeDecimator;
                bool ignoreUnit = assassin || heavyArmor || injured || legendary || mercenary || uTargetType == ID2.Magnataur;

                /*General.InvokeDelayed(() =>
                {
                    Explosion.SpawnWithDamageType(u, 200, ATTACK_TYPE_SIEGE, x, y, 100);
                }, 3f);*/
                
                /*if (!ignoreUnit)
                {
                    player p = GetOwningPlayer(u);
                    Buff.CastOnTarget(uTarget, ID.AbilityEnsnareLordBuriza, missileOriginUnit: u, asPlayer: p);
                }*/
                General.InvokeDelayed(() =>
                {
                    if (!ignoreUnit)
                    {
                        float targetX = GetUnitX(u) + GetRandomInt(-50, 50);
                        float targetY = GetUnitY(u) - 100;
                        SetUnitX(uTarget, targetX);
                        SetUnitY(uTarget, targetY);
                        player p = GetOwningPlayer(u);
                        Buff.CastOnTarget(uTarget, ID.AbilityEnsnareLordBuriza, missileOriginUnit: u, asPlayer: p);
                    }
                }, 0.25f);
            }
            else if (id == ID.TrollTrapper)
            {
                unit uTarget = GetSpellTargetUnit();
                if (GetSpellAbilityId() != ID.AbilityBerserk)
                {
                    player p = GetOwningPlayer(u);
                    Buff.CastOnTarget(uTarget, ID.AbilityEnsnare, missileOriginUnit: u, asPlayer: p);
                }
            }
            else if (id == ID.TrollTrapperUlti)
            {
                unit uTarget = GetSpellTargetUnit();
                if (GetSpellAbilityId() != ID.AbilityBerserk)
                {
                    player p = GetOwningPlayer(u);
                    float x = GetUnitX(uTarget);
                    float y = GetUnitY(uTarget);
                    Buff.CastOnTargetsInArea(x, y, MassEnsnareAoe, ID.AbilityEnsnare, missileOriginUnit: u, asPlayer: p, maxAmount: 10, airOnly: true);
                }
            }
            else if (id == ID.CeremonialTotem)
            {
                player p = GetOwningPlayer(u);
                List<unit> possibleTargets = new List<unit>(3);
                List<int> possibleTargetsSpells = new List<int>(3);
                unit uTargetDemolish = Buff.FindTargetUnit(ID.AbilityCeremonialBuff1Demolish, relativeTo: p, allowDoubleBuff: false);
                unit uTargetCrit = Buff.FindTargetUnit(ID.AbilityCeremonialBuff2Crit, relativeTo: p, allowDoubleBuff: false);
                unit uTargetEvasion = Buff.FindTargetUnit(ID.AbilityCeremonialBuff3Evasion, relativeTo: p, allowDoubleBuff: false);
                if (uTargetDemolish != null)
                {
                    possibleTargets.Add(uTargetDemolish);
                    possibleTargetsSpells.Add(1);
                }
                if (uTargetCrit != null)
                {
                    possibleTargets.Add(uTargetCrit);
                    possibleTargetsSpells.Add(2);
                }
                if (uTargetEvasion != null)
                {
                    possibleTargets.Add(uTargetEvasion);
                    possibleTargetsSpells.Add(3);
                }
                if (possibleTargets.Count > 0)
                {
                    int selection = GetRandomInt(0, possibleTargets.Count - 1);
                    unit uTarget = possibleTargets[selection];
                    int buffType = possibleTargetsSpells[selection];
                    if (!UnitHasBuffBJ(uTarget, ID.AbilityToBuffId[ID.AbilityCeremonialBuff1Demolish]) && !UnitHasBuffBJ(uTarget, ID.AbilityToBuffId[ID.AbilityCeremonialBuff2Crit]) && !UnitHasBuffBJ(uTarget, ID.AbilityToBuffId[ID.AbilityCeremonialBuff3Evasion]))
                    {
                        UnitAddAbility(uTarget, ID.AbilityCeremonialBuffArm);
                        UnitAddAbility(uTarget, ID.AbilityCeremonialBuffDmg);
                        UnitAddAbility(uTarget, ID.AbilityCeremonialBuffLife);
                        UnitAddAbility(uTarget, ID.AbilityCeremonialBuffSpd);
                    }
                    effect e1 = AddSpecialEffectTarget(Models.Replenish, uTarget, "overhead");
                    DestroyEffect(e1);
                    if (buffType == 1)
                    {
                        UnitAddAbility(uTarget, ID.AbilityCeremonialBuff1Demolish);
                        UnitAddAbility(uTarget, ID.AbilityCeremonialBuffDummy1Demolish);
                    }
                    else if (buffType == 2)
                    {
                        UnitAddAbility(uTarget, ID.AbilityCeremonialBuff2Crit);
                        UnitAddAbility(uTarget, ID.AbilityCeremonialBuffDummy2Crit);
                    }
                    else if (buffType == 3)
                    {
                        UnitAddAbility(uTarget, ID.AbilityCeremonialBuff3Evasion);
                        UnitAddAbility(uTarget, ID.AbilityCeremonialBuffDummy3Evasion);
                    }
                }
            }
            else if (id == ID.SerpentRock)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = Buff.FindTargetUnit(ID.AbilitySerpentPoison, relativeTo: p, allowDoubleBuff: true, allied: false);
                if (uTarget != null)
                {
                    Buff.CastOnTarget(uTarget, ID.AbilitySerpentPoison, asPlayer: p, missileOriginUnit: u);
                }
            }
            else if (id == ID.StasisTotem)
            {
                player p = GetOwningPlayer(u);
                CreateUnit(p, ID.StasisWard, 0f, 0f, 0f);
                General.InvokeDelayed(() => { ResetUnitAnimation(u); }, 1f);
            }
            else if (id == ID.ChaosChampion)
            {
                player p = GetOwningPlayer(u);
                float x = GetUnitX(u);
                float y = GetUnitY(u);
                Buff.CastInstant(x, y, ID.ChaosChampionRoar, p);
            }
            else if (id == ID.TowerRuin)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = Buff.FindTargetUnit(0, relativeTo: p, allowDoubleBuff: true, allied: false, IncludeLegendaries: false);
                if (uTarget == null)
                {
                    return;
                }
                if (UnitHasBuffBJ(uTarget, ID.BuffEnergyShield))
                {
                    Buff.OnBuffEnergyShieldedUnit(uTarget);
                }
                else if (!Buff.TryInduceRage(uTarget))
                {
                    float x = GetUnitX(u);
                    float y = GetUnitY(u);
                    effect e1 = AddSpecialEffect(Models.FeralSpirit, x, y);
                    effect e2 = AddSpecialEffectTarget(Models.FeralSpirit, uTarget, "chest");
                    General.InvokeDelayed(() =>
                    {
                        DestroyEffect(e1);
                        DestroyEffect(e2);
                    }, 1.2f);
                    int selection = GetRandomInt(0, 6);
                    if (selection == 0)
                    {
                        ExplodeUnitBJ(uTarget);
                    }
                    else if (selection == 1)
                    {
                        UnitDamageTarget(u, uTarget, 99999f, false, true, ATTACK_TYPE_NORMAL, DAMAGE_TYPE_FIRE, WEAPON_TYPE_WHOKNOWS);
                    }
                    else if (selection == 2)
                    {
                        float xTarget = GetUnitX(uTarget);
                        float yTarget = GetUnitY(uTarget);
                        ExplodeUnitBJ(uTarget);
                        unit created = CreateUnit(p, ID2.Mutation, xTarget, yTarget, 0f);
                        UnitInfo.ReorderUnit(created);
                    }
                    else if (selection == 3)
                    {
                        UnitDamageTarget(u, uTarget, 500f, false, true, ATTACK_TYPE_NORMAL, DAMAGE_TYPE_FIRE, WEAPON_TYPE_WHOKNOWS);
                    }
                    else if (selection == 4 || selection == 5)
                    {
                        Buff.CastOnTarget(uTarget, GetRandomInt(0, 1) == 0 ? ID.AbilityBanish : ID.AbilityHex);
                        UnitInfo.ReorderUnit(uTarget);
                    }
                    else if (selection == 6)
                    {
                        Buff.CastOnTarget(uTarget, ID.AbilityStormBolt);
                    }
                }
            }
            else if (id == ID.Volcano)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = Buff.FindTargetUnit(0, relativeTo: p, allowDoubleBuff: true, allied: false, groundOnly: true);
                if (uTarget == null)
                {
                    return;
                }
                float xTarget = GetUnitX(uTarget);
                float yTarget = GetUnitY(uTarget);
                Buff.CastOnLocation(xTarget, yTarget, ID.AbilityFlameStrike, p);
            }
            else if (id == ID.Eraser1 || id == ID.Eraser2 || id == ID.Eraser3)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = Buff.FindTargetUnit(0, relativeTo: p, allowDoubleBuff: true, allied: false, groundOnly: true, IncludeLegendaries: false);
                if (uTarget == null)
                {
                    return;
                }
                int targetType = GetUnitTypeId(uTarget);
                for (int i = UnitInfo.Units.Count - 1; i >= 0; i--)
                {
                    if (GetUnitTypeId(UnitInfo.Units[i].BlzUnit) == targetType)
                    {
                        DestroyEffect(AddSpecialEffectTarget(Models.Illusion, UnitInfo.Units[i].BlzUnit, "origin"));
                        UnitDamageTarget(u, UnitInfo.Units[i].BlzUnit, 99999f, false, true, ATTACK_TYPE_NORMAL, DAMAGE_TYPE_FIRE, WEAPON_TYPE_WHOKNOWS);
                    }
                }
            }
            else if (id == ID.ShrineOfDestruction)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = Buff.FindTargetUnit(0, relativeTo: p, allowDoubleBuff: true, allied: false, structuresOnly: true, retriesIfHasBuffAlready: 50);
                if (uTarget == null)
                {
                    return;
                }
                Buff.AttackOnTarget(uTarget, ID.ShrineOfDestructionAttackDummy, asPlayer: p, missileOriginUnit: u);
            }
            else if (abilID == ID2.AbilityTauntDummy)
            {
                IssueImmediateOrder(u, "taunt");
            }
            else if (abilID == ID.AbilityFurbolgRejuvenation1)
            {
                unit uTarget = GetSpellTargetUnit();
                Buff.CastOnTarget(uTarget, ID.AbilityFurbolgRejuvenationDummy1);
            }
            else if (abilID == ID.AbilityFurbolgRejuvenation2)
            {
                unit uTarget = GetSpellTargetUnit();
                Buff.CastOnTarget(uTarget, ID.AbilityFurbolgRejuvenationDummy2);
            }
            else if (abilID == ID2.AbilityScrollOfStoneDummy)
            {
                player p = GetOwningPlayer(u);
                float x = GetSpellTargetX();
                float y = GetSpellTargetY();
                Buff.CastInstant(x, y, ID2.AbilityScrollStone, p);
            }
            else if (abilID == ID.AbilityBuilderDivineStrike)
            {
                //Reset, because earlier blast staff kills would count into it otherwise.
                RescueStrikeUnitsKilled[u] = 0;

                ID.addBackDivineStrikes_temp = new List<unit>();
                for (int i = 0; i < PlayerInfo.NumPlayers; i++)
                {
                    if (PlayerInfo.Players[i].Involved && PlayerInfo.Players[i].BlzBuilder != null && PlayerInfo.Players[i].BlzBuilder != u)
                    {
                        bool hasDivineStrike = GetUnitAbilityLevel(PlayerInfo.Players[i].BlzBuilder, ID.AbilityBuilderDivineStrike) > 0;

                        if (hasDivineStrike)
                        {
                            ID.addBackDivineStrikes_temp.Add(PlayerInfo.Players[i].BlzBuilder);
                            UnitRemoveAbility(PlayerInfo.Players[i].BlzBuilder, ID.AbilityBuilderDivineStrike);
                        }
                    }
                }

                float x = GetSpellTargetX();
                float y = GetSpellTargetY();
                effect e = AddSpecialEffect(Models.DemolisherFireMissile, x, y);
                BlzSetSpecialEffectScale(e, 3f);
                DestroyEffect(e);
                e = AddSpecialEffect(Models.WispExplode, x, y);
                BlzSetSpecialEffectScale(e, 2.2f);
                DestroyEffect(e);
                Explosion.divineStrike(u, 50000, x, y, 800);
                General.InvokeDelayed(() =>
                {
                    e = AddSpecialEffect(Models.WispExplode, x, y);
                    BlzSetSpecialEffectScale(e, 1.8f);
                    DestroyEffect(e);
                }, 0.05f);
                General.InvokeDelayed(() =>
                {
                    Explosion.divineStrike(u, 50000, x, y, 800);
                }, 0.25f);
            }
            else if (id == ID.AncientGuardian)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = Buff.FindTargetUnit(0, relativeTo: p, allowDoubleBuff: true, allied: false, IncludeLegendaries: false);
                if (uTarget == null)
                {
                    return;
                }
                Buff.CastOnTarget(uTarget, ID.AbilityBanish, EnergyShieldApplies: true);
            }
            else if (id == ID.AncientGale)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = Buff.FindTargetUnit(0, relativeTo: p, allowDoubleBuff: true, allied: false, groundOnly: true);
                if (uTarget == null)
                {
                    return;
                }
                float xTarget = GetUnitX(uTarget);
                float yTarget = GetUnitY(uTarget);
                Buff.CastInstant(xTarget, yTarget, ID.AbilityTornado, p);
            }
            else if (id == ID.AncientWonders)
            {
                player p = GetOwningPlayer(u);
                bool teamWest = PlayerInfo.FromBlzPlayer(GetOwningPlayer(u)).TeamWest;
                for (int i = ID.WispSpawnLocationsX.Length - 1; i >= 0; i--)
                {
                    unit wisp = CreateUnit(p, ID.AncientWondersWisp, ID.WispSpawnLocationsX[i], ID.WispSpawnLocationsY[i], 0f);
                    UnitInfo.ReorderUnit(wisp);
                }
            }
            else if (id == ID.ManaGenerator)
            {
                unit uTarget = GetSpellTargetUnit();
                if (ManaGeneratorTargets.Contains(uTarget) || BlzGetUnitMaxMana(uTarget) < 1f || GetUnitTypeId(uTarget) == ID.ManaGenerator)
                {
                    player p = GetOwningPlayer(u);
                    IssueImmediateOrder(u, "stop");
                    UnitRemoveAbility(u, ID.AbilityManaGeneratorDummy);
                    UnitAddAbility(u, ID.AbilityManaGeneratorDummy);
                    General.MsgPlayer(p, "Cannot target this building - it already receives mana or uses no mana or is a mana generator.");
                }
                else
                {
                    ManaGenerators.Add(u);
                    ManaGeneratorTargets.Add(uTarget);
                    lightning ln = AddLightningEx(LightningCode.SiphonMana, true, GetUnitX(u), GetUnitY(u), 575f, GetUnitX(uTarget), GetUnitY(uTarget), 575f);
                    ManaGeneratorLightnings.Add(ln);
                    UnitRemoveAbility(u, ID.AbilityManaGeneratorDummy);
                }
            }
            else if (id == ID.ObeliskOfElements)
            {
                player p = GetOwningPlayer(u);
                List<unit> possibleTargets = new List<unit>(4);
                List<int> possibleTargetsSpells = new List<int>(4);
                unit uTarget1 = Buff.FindTargetUnit(ID.AbilityObeliskElements1, relativeTo: p, allowDoubleBuff: false);
                unit uTarget2 = Buff.FindTargetUnit(ID.AbilityObeliskElements2, relativeTo: p, allowDoubleBuff: false);
                unit uTarget3 = Buff.FindTargetUnit(ID.AbilityObeliskElements3, relativeTo: p, allowDoubleBuff: false);
                unit uTarget4 = Buff.FindTargetUnit(0, relativeTo: p, allowDoubleBuff: true);
                if (uTarget1 != null)
                {
                    possibleTargets.Add(uTarget1);
                    possibleTargetsSpells.Add(1);
                }
                if (uTarget2 != null)
                {
                    possibleTargets.Add(uTarget2);
                    possibleTargetsSpells.Add(2);
                }
                if (uTarget3 != null)
                {
                    possibleTargets.Add(uTarget3);
                    possibleTargetsSpells.Add(3);
                }
                if (uTarget4 != null)
                {
                    possibleTargets.Add(uTarget4);
                    possibleTargetsSpells.Add(4);
                }
                if (possibleTargets.Count > 0)
                {
                    int selection = GetRandomInt(0, possibleTargets.Count - 1);
                    unit uTarget = possibleTargets[selection];
                    int buffType = possibleTargetsSpells[selection];
                    effect e1 = AddSpecialEffectTarget(Models.HolyLight, uTarget, "origin");
                    DestroyEffect(e1);
                    if (buffType == 1)
                    {
                        UnitAddAbility(uTarget, ID.AbilityObeliskElements1);
                        UnitAddAbility(uTarget, ID.AbilityObeliskElementsDummy1);
                    }
                    else if (buffType == 2)
                    {
                        //UnitAddAbility(uTarget, ID.AbilityObeliskElements2);
                        UnitAddAbility(uTarget, ID.AbilityObeliskElementsDummy2);
                    }
                    else if (buffType == 3)
                    {
                        UnitAddAbility(uTarget, ID.AbilityObeliskElements3);
                    }
                    else if (buffType == 4)
                    {
                        SetUnitLifeBJ(uTarget, GetUnitStateSwap(UNIT_STATE_LIFE, uTarget) + 450f);
                    }
                }
            }
            else if (id == ID.BooksConjurationRain)
            {
                if (abilID != ID.AbilityBlizzard && abilID != ID.AbilityMonsoon)
                {
                    player p = GetOwningPlayer(u);
                    unit uTarget = Buff.FindTargetUnit(0, relativeTo: p, allowDoubleBuff: true, allied: false, groundOnly: true);
                    if (uTarget == null)
                    {
                        return;
                    }
                    float xTarget = GetUnitX(uTarget);
                    float yTarget = GetUnitY(uTarget);
                    fogmodifier fm = null;
                    fm = CreateFogModifierRadius(p, FOG_OF_WAR_VISIBLE, xTarget, yTarget, 400f, true, true);
                    FogModifierStart(fm);
                    if (GetRandomInt(0, 1) == 0)
                    {
                        UnitAddAbility(u, ID.AbilityBlizzard);
                        IssuePointOrderById(u, ID3.AbilityToOrderId[ID.AbilityBlizzard], xTarget, yTarget);
                    }
                    else
                    {
                        UnitAddAbility(u, ID.AbilityMonsoon);
                        IssuePointOrderById(u, ID3.AbilityToOrderId[ID.AbilityMonsoon], xTarget, yTarget);
                    }
                    General.InvokeDelayed(() =>
                    {
                        FogModifierStop(fm);
                        DestroyFogModifier(fm);
                    }, 7f);

                }
            }
            else if (id == ID.BooksConjurationMeteor)
            {
                if (abilID != ID.AbilityMeteorShower)
                {
                    player p = GetOwningPlayer(u);
                    unit uTarget = Buff.FindTargetUnit(0, relativeTo: p, allowDoubleBuff: true, allied: false, airOnly: true);
                    if (uTarget == null)
                    {
                        return;
                    }
                    float xTarget = GetUnitX(uTarget);
                    float yTarget = GetUnitY(uTarget);
                    fogmodifier fm = null;
                    fm = CreateFogModifierRadius(p, FOG_OF_WAR_VISIBLE, xTarget, yTarget, 400f, true, true);
                    FogModifierStart(fm);
                    UnitAddAbility(u, ID.AbilityMeteorShower);
                    IssuePointOrderById(u, ID3.AbilityToOrderId[ID.AbilityMeteorShower], xTarget, yTarget);
                    General.InvokeDelayed(() =>
                    {
                        FogModifierStop(fm);
                        DestroyFogModifier(fm);
                    }, 3f);
                }
            }
            else if (id == ID.CityOfMagic)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = Buff.FindTargetUnit(0, relativeTo: p, allowDoubleBuff: true, allied: false, IncludeLegendaries: false);
                if (uTarget == null)
                {
                    return;
                }
                bool affected = Buff.CastOnTarget(uTarget, ID.AbilityHex, EnergyShieldApplies: true);
                //IssueImmediateOrder(uTarget, "stop");
                //UnitInfo.ReorderUnitSideways(uTarget);
                if (affected)
                {
                    General.InvokeDelayed(() =>
                    {
                        IssueImmediateOrder(uTarget, "stop");
                        UnitInfo.ReorderUnitSideways(uTarget);
                    }, 1f);
                }
            }
            else if (id == ID.Sorceress)
            {
                unit uTarget = GetSpellTargetUnit();
                General.InvokeDelayed(() =>
                {
                    IssueImmediateOrder(u, "healoff");
                    bool teamWest = PlayerInfo.FromBlzPlayer(GetOwningPlayer(u)).TeamWest;
                    UnitInfo.ReorderUnit(u);
                    General.InvokeDelayed(() => { IssueImmediateOrder(u, "healon"); }, 14f);
                }, 1f);
                IssueImmediateOrder(u, "healoff");
                IssueTargetOrder(u, "healingwave", uTarget);
            }
            else if (id == ID.Wizard)
            {
                unit uTarget = GetSpellTargetUnit();
                General.InvokeDelayed(() =>
                {
                    IssueImmediateOrder(u, "healoff");
                    bool teamWest = PlayerInfo.FromBlzPlayer(GetOwningPlayer(u)).TeamWest;
                    UnitInfo.ReorderUnit(u);
                    General.InvokeDelayed(() => { IssueImmediateOrder(u, "healon"); }, 6f);
                }, 1f);
                IssueImmediateOrder(u, "healoff");
                IssueTargetOrder(u, "healingwave", uTarget);
            }
            else if (id == ID.Dragonhawk)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = GetSpellTargetUnit();
                float x = GetUnitX(uTarget);
                float y = GetUnitY(uTarget);
                Buff.CastOnTargetsInArea(x, y, 400f, ID.AbilitySolarStrike, asPlayer: p, missileOriginUnit: u, maxAmount: 4, airOnly: true);
            }
            else if (id == ID.Flamegunner)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = GetSpellTargetUnit();
                float x = GetUnitX(uTarget);
                float y = GetUnitY(uTarget);
                Explosion.Spawn(u, 0f, x, y, 300f, TargetFunc: (unit targ, unit dmger) =>
                {
                    //Mana burn
                    float mana = GetUnitStateSwap(UNIT_STATE_MANA, targ);
                    if (mana > 1f)
                    {
                        if (mana > 100f)
                        {
                            mana = 100f;
                        }
                        UnitDamageTarget(dmger, targ, mana, false, false, ATTACK_TYPE_NORMAL, DAMAGE_TYPE_FIRE, WEAPON_TYPE_WHOKNOWS);
                        SetUnitManaBJ(targ, mana - 100f);
                    }
                });
                Buff.CastInstant(x, y, ID.AbilityAstralGrenade, asPlayer: p);
            }
            else if (id == ID.MineLayer)
            {
                player p = GetOwningPlayer(u);
                float x = GetUnitX(u);
                float y = GetUnitY(u);
                unit uMine = CreateUnit(p, ID.LandMine, x, y, 0f);
                UnitInfo.AdditionalUnitsToRemoveAtRoundEnd.Add(uMine);
                UnitApplyTimedLife(uMine, ID2.BuffTimedLife, 300f);
            }
            else if (id == ID.ShieldBlue || id == ID.ShieldRed)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = Buff.FindTargetUnit(ID.BuffEnergyShield, relativeTo: p, allowDoubleBuff: false, allied: true);
                if (uTarget == null)
                {
                    return;
                }
                Buff.EnergyShieldUnit(uTarget, abilityLevel: id == ID.ShieldRed ? 2 : 1);
            }
            else if (id == ID.ObeliskOfWilderness)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = Buff.FindTargetUnit(ID.BuffObeliskOfWilderness, relativeTo: p, allowDoubleBuff: false, allied: true);
                if (uTarget == null)
                {
                    return;
                }
                UnitAddAbility(uTarget, ID.AbilityObeliskOfWildernessResist);
                UnitAddAbility(uTarget, ID.AbilityObeliskOfWildernessSkin);
                UnitAddAbility(uTarget, ID.AbilityObeliskOfWildernessBuff);
            }
            else if (id == ID.SilverGlade)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = Buff.FindTargetUnit(0, relativeTo: p, allowDoubleBuff: true, allied: true);
                if (uTarget == null)
                {
                    return;
                }
                Buff.CastOnTarget(uTarget, ID4.AbilitySilverGladeFirstStage);
                //float x = GetUnitX(uTarget);
                //float y = GetUnitY(uTarget);
                //Buff.CastInstant(x, y, ID.AbilitySilverGlade, asPlayer: p);
            }
            else if (id == ID.StarfallObelisk)
            {
                MapInit.turnToNight();
                player p = GetOwningPlayer(u);
                unit uTarget = Buff.FindTargetUnit(0, relativeTo: p, groundOnly: true, allowDoubleBuff: true, allied: false);
                if (uTarget == null)
                {
                    return;
                }
                float x = GetUnitX(uTarget);
                float y = GetUnitY(uTarget);
                Buff.CastInstant(x, y, ID.AbilityStarfall, asPlayer: p, uniqueDummy: true, sightRange: 1000);
            }
            else if (id == ID.Druid1)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = GetSpellTargetUnit();
                Buff.CastOnTarget(uTarget, ID.AbilityEntanglingRoots1, asPlayer: p);
                UnitInfo.ReorderUnit(uTarget);
            }
            else if (id == ID.Druid2)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = GetSpellTargetUnit();
                float x = GetUnitX(uTarget);
                float y = GetUnitY(uTarget);
                Buff.CastOnTargetsInArea(x, y, 400f, ID.AbilityEntanglingRoots1, asPlayer: p, maxAmount: 3, TargetFunc: (unit targ) =>
                {
                    UnitInfo.ReorderUnit(targ);
                }, groundOnly: true);
            }
            else if (id == ID.NagaSiren)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = GetSpellTargetUnit();
                Buff.CastOnTarget(uTarget, ID.AbilityNagaSirenPurge, asPlayer: p);
            }
            else if (id == ID2.Magnataur)
            {
                player p = GetOwningPlayer(u);
                float x = GetUnitX(u);
                float y = GetUnitY(u);
                Buff.CastInstant(x, y, ID2.AbilityMagnataurStomp, asPlayer: p);
            }
            else if (id == ID2.AncientWandigoo)
            {
                player p = GetOwningPlayer(u);
                float x = GetUnitX(u);
                float y = GetUnitY(u);
                Buff.CastInstant(x, y, ID2.AbilityWandigooHowl, asPlayer: p);
            }
            else if (id == ID2.IceQueen)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = GetSpellTargetUnit();
                Buff.CastOnTarget(uTarget, ID2.AbilityIceQueenNova, asPlayer: p);
            }
            else if (id == ID2.Mushroom)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = Buff.FindTargetUnit(0, relativeTo: p, airOnly: true, allowDoubleBuff: true, allied: false);
                if (uTarget == null)
                {
                    return;
                }
                Buff.CastOnTarget(uTarget, ID2.AbilityMushroomIceShot, asPlayer: p, EnergyShieldApplies: true, missileOriginUnit: u);
            }
            else if (id == ID2.FrostLauncher1)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = Buff.FindTargetUnit(0, relativeTo: p, allowDoubleBuff: true, allied: false, structuresOnly: true);
                if (uTarget == null)
                {
                    return;
                }
                Buff.CastOnTarget(uTarget, ID2.AbilityFrostLauncherShot, asPlayer: p, missileOriginUnit: u);
                float x = GetUnitX(u);
                float y = GetUnitY(u);
                float x2 = GetUnitX(uTarget);
                float y2 = GetUnitY(uTarget);
                float missileTime = General.Distance(x2 - x, y2 - y) / 1500f;
                General.InvokeDelayed(() =>
                {
                    Buff.AttackOnTarget(uTarget, ID2.FrostLauncherAttackDummy, asPlayer: p);
                }, missileTime);
            }
            else if (id == ID2.FrostLauncher2)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = Buff.FindTargetUnit(0, relativeTo: p, allowDoubleBuff: true, allied: false, structuresOnly: true);
                if (uTarget == null)
                {
                    return;
                }
                Buff.CastOnTarget(uTarget, ID2.AbilityFrostLauncherShot, asPlayer: p, missileOriginUnit: u);
                float x = GetUnitX(u);
                float y = GetUnitY(u);
                float x2 = GetUnitX(uTarget);
                float y2 = GetUnitY(uTarget);
                float missileTime = General.Distance(x2 - x, y2 - y) / 1500f;
                General.InvokeDelayed(() =>
                {
                    Buff.CastOnTarget(uTarget, ID2.AbilityFrostLauncherNova, asPlayer: p);
                    Buff.AttackOnTarget(uTarget, ID2.FrostLauncherAttackDummy, asPlayer: p);
                }, missileTime);
            }
            else if (id == ID.NagaOracle)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = Buff.FindTargetUnit(ID2.AbilityMassConfusionDummy, relativeTo: p, allowDoubleBuff: false, allied: false, IncludeLegendaries: false);
                if (uTarget == null)
                {
                    return;
                }
                if (UnitHasBuffBJ(uTarget, ID.BuffEnergyShield))
                {
                    Buff.OnBuffEnergyShieldedUnit(uTarget);
                }
                else if (!Buff.TryInduceRage(uTarget))
                {
                    DestroyEffect(AddSpecialEffect(Models.NagaDeath, GetUnitX(uTarget), GetUnitY(uTarget)));
                    UnitInfo uInfo = UnitInfo.GetUnitInfo(uTarget);
                    if (uInfo != null)
                    {
                        uInfo.ChangeOwner(p);
                    }
                    else
                    {
                        General.Error("OracleOfSirens target has no UnitInfo: " + GetUnitName(uTarget) + " aka " + uTarget);
                    }
                }
            }
            else if (id == ID.NagaPyramid)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = Buff.FindTargetUnit(0, relativeTo: p, allowDoubleBuff: true, allied: false, groundOnly: true);
                if (uTarget == null)
                {
                    return;
                }
                float xTarget = GetUnitX(uTarget);
                float yTarget = GetUnitY(uTarget);
                Buff.CastInstant(xTarget, yTarget, ID.AbilityPyramidSlam, asPlayer: p);
            }
            else if (id == ID2.WorldFreezer)
            {
                player p = GetOwningPlayer(u);
                float x = GetUnitX(u);
                float y = GetUnitY(u);
                for (int i = 0; i < 4; i++)
                {
                    unit orb = CreateUnit(p, ID2.FrostOrbDummy, x, y, 0f);
                    UnitApplyTimedLife(orb, ID2.BuffTimedLife, 45f);
                    FrostOrbs.Add(orb);
                    float yTarg = GetRandomReal(-General.MapSizeVertical, General.MapSizeVertical);
                    IssuePointOrder(orb, "move", 0f, yTarg);
                }
            }
            else if (id == ID2.SkullPile1 || id == ID2.SkullPile2)
            {
                float x = GetUnitX(u);
                float y = GetUnitY(u);

                unit uCorpse = CorpseInfo.GetCorpse();
                if (uCorpse != null)
                {
                    x = GetUnitX(uCorpse);
                    y = GetUnitY(uCorpse);
                    RemoveUnit(uCorpse);
                }
                if (id == ID2.SkullPile1)
                {
                    id = ID2.RaisedSkeletonsLvl1[GetRandomInt(0, ID2.RaisedSkeletonsLvl1.Length - 1)];
                }
                else
                {
                    id = ID2.RaisedSkeletonsLvl2[GetRandomInt(0, ID2.RaisedSkeletonsLvl2.Length - 1)];
                }
                DestroyEffect(AddSpecialEffect(Models.RaiseDead, x, y));
                player p = GetOwningPlayer(u);
                unit uSkele = CreateUnit(p, id, x, y, 0f);
                UnitInfo.registerNewAdhocUnit(uSkele, summoned: true);
            }
            else if (id == ID2.DeathPit)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = Buff.FindTargetUnit(0, relativeTo: p, allowDoubleBuff: true, allied: false, IncludeLegendaries: false);
                if (uTarget == null)
                {
                    return;
                }
                Buff.CastOnTarget(uTarget, ID2.AbilityDeathPit, asPlayer: p, EnergyShieldApplies: true);
            }
            else if (id == ID2.WellOfPain)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = Buff.FindTargetUnit(0, relativeTo: p, allowDoubleBuff: true, allied: false, IncludeLegendaries: false);
                if (uTarget == null)
                {
                    return;
                }
                Buff.CastOnTarget(uTarget, ID2.AbilityWellOfPain, asPlayer: p, EnergyShieldApplies: true);
            }
            else if (id == ID2.ForgottenOne)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = Buff.FindTargetUnit(0, relativeTo: p, allowDoubleBuff: true, allied: false, groundOnly: true);
                if (uTarget == null)
                {
                    return;
                }
                float x = GetUnitX(uTarget);
                float y = GetUnitY(uTarget);
                float duration = 10f;
                UnitApplyTimedLife(CreateUnit(p, ID2.Tentacle, x + 90f, y, 0f), ID2.BuffTimedLife, duration);
                UnitApplyTimedLife(CreateUnit(p, ID2.Tentacle, x - 90f, y, 0f), ID2.BuffTimedLife, duration);
                UnitApplyTimedLife(CreateUnit(p, ID2.Tentacle, x + 40f, y + 60f, 0f), ID2.BuffTimedLife, duration);
                UnitApplyTimedLife(CreateUnit(p, ID2.Tentacle, x + 40f, y - 60f, 0f), ID2.BuffTimedLife, duration);
                UnitApplyTimedLife(CreateUnit(p, ID2.Tentacle, x - 40f, y + 60f, 0f), ID2.BuffTimedLife, duration);
                UnitApplyTimedLife(CreateUnit(p, ID2.Tentacle, x - 40f, y - 60f, 0f), ID2.BuffTimedLife, duration);

                /*CreateUnit(p, ID2.Tentacle, x + 90f, y, 0f);
                CreateUnit(p, ID2.Tentacle, x - 90f, y, 0f);
                CreateUnit(p, ID2.Tentacle, x + 40f, y + 60f, 0f);
                CreateUnit(p, ID2.Tentacle, x + 40f, y - 60f, 0f);
                CreateUnit(p, ID2.Tentacle, x - 40f, y + 60f, 0f);
                CreateUnit(p, ID2.Tentacle, x - 40f, y - 60f, 0f);*/
            }
            else if (id == ID2.AncientAnnihilator)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = GetSpellTargetUnit();
                float x = GetUnitX(uTarget);
                float y = GetUnitY(uTarget);
                float xCaster = GetUnitX(u);
                float yCaster = GetUnitY(u);

                float facing = General.CalcFacing(x - xCaster, y - yCaster) / 360f;
                float px = xCaster + General.Cos(facing) * 400f;
                float py = yCaster + General.Sin(facing) * 400f;

                DestroyEffect(AddSpecialEffect(Models.Impale, px, py));
                for (int i = 0; i < 10; i++)
                {
                    DestroyEffect(AddSpecialEffect(Models.Impale, px + GetRandomReal(-100f, 100f), py + GetRandomReal(-100f, 100f)));
                }
                /*DestroyEffect(AddSpecialEffect(Models.Impale, px + GetRandomReal(-350f, 350f), py + GetRandomReal(-350f, 350f)));
                DestroyEffect(AddSpecialEffect(Models.Impale, px, py));
                DestroyEffect(AddSpecialEffect(Models.Impale, px + GetRandomReal(-350f, 350f), py + GetRandomReal(-350f, 350f)));
                DestroyEffect(AddSpecialEffect(Models.Impale, px + GetRandomReal(-350f, 350f), py + GetRandomReal(-350f, 350f)));
                DestroyEffect(AddSpecialEffect(Models.Impale, px + GetRandomReal(-350f, 350f), py + GetRandomReal(-350f, 350f)));
                */
                Explosion.Spawn(u, 0f, px, py, 650f, TargetFunc: (unit targ, unit dmger) =>
                {
                    if (!IsUnitType(targ, UNIT_TYPE_FLYING) && !IsUnitType(targ, UNIT_TYPE_STRUCTURE))
                    {
                        Buff.CastOnTarget(targ, ID2.AbilityImpaleTargetDummy, p);
                    }
                });
            }
            else if (id == ID4.orcishSiegeDecimator)
            {
                player p = GetOwningPlayer(u);

                unit uTarget = Buff.FindTargetUnit(0, relativeTo: p, allowDoubleBuff: true, allied: false, structuresOnly: true);
                if (uTarget != null)
                {
                    float xTarget = GetUnitX(uTarget);
                    float yTarget = GetUnitY(uTarget);
                    Buff.CastOnLocation(xTarget, yTarget, ID4.osdShockwave, asPlayer: p, missileOriginUnit: u, uniqueDummy: true);
                }
            }
            else if (id == ID3.MasterOfElements)
            {
                player p = GetOwningPlayer(u);
                unit uTarget = GetSpellTargetUnit();
                float x = GetUnitX(uTarget);
                float y = GetUnitY(uTarget);
                float dz = 0f;
                float z = 50f + BlzGetUnitZ(u);
                if (IsUnitType(uTarget, UNIT_TYPE_FLYING))
                {
                    Buff.CastOnLocation(x, y, ID3.AbilityMasterElementsSpearAir, p, missileOriginUnit: u);
                    dz = 15f;
                    z += 100f;
                }
                else
                {
                    Buff.CastOnLocation(x, y, ID3.AbilityMasterElementsSpearGround, p, missileOriginUnit: u);
                }
                //Extra effect because carrion swarm is always on ground
                float xCaster = GetUnitX(u);
                float yCaster = GetUnitY(u);
                effect e = AddSpecialEffect(Models.VoidSpear, xCaster, yCaster);
                BlzSetSpecialEffectZ(e, z);
                BlzSetSpecialEffectScale(e, 2.5f);
                BlzSetSpecialEffectYaw(e, General.CalcFacing(x - xCaster, y - yCaster));
                float a = (Atan2(y - yCaster, x - xCaster) / General.TWOPI) % 1f;
                float dx = 0.03f * 1600f * General.Cos(a);
                float dy = 0.03f * 1600f * General.Sin(a);
                float time = 0f;
                timer t = CreateTimer();
                TimerStart(t, 0.03f, true, () =>
                {
                    time += 0.03f;
                    if (xCaster > -General.MapSize && xCaster < General.MapSize)
                    {
                        xCaster += dx;
                        yCaster += dy;
                    }
                    z += dz;
                    if (dz > 0.5f) dz -= 0.5f;
                    BlzSetSpecialEffectPosition(e, xCaster, yCaster, z);
                    if (time > 1f)
                    {
                        DestroyEffect(e);
                        DestroyTimer(t);
                    }
                });
            }
            else if (abilID == ID2.AbilityPaladinHeal)
            {
                unit uTarget = GetSpellTargetUnit();
                IssueImmediateOrder(u, "healoff");
                General.InvokeDelayed(() => { IssueImmediateOrder(u, "healon"); }, 7f);
                player p = GetOwningPlayer(u);
                if (id == ID.Paladin)
                {
                    Buff.CastOnTarget(uTarget, ID2.AbilityInnerFirePaladin, asPlayer: p);
                }
                else if (id == ID2.Crusader)
                {
                    Buff.CastOnTarget(uTarget, ID2.AbilityInnerFireCrusader, asPlayer: p);
                }
                if (id == ID.Paladin && BlzGetUnitAbilityCooldownRemaining(u, ID2.AbilityPaladinResurrect) <= 0.0001f && GetUnitStateSwap(UNIT_STATE_MANA, u) > 70f)
                {
                    IssueImmediateOrder(u, "resurrection");
                    General.InvokeDelayed(() =>
                    {
                        bool teamWest = PlayerInfo.FromBlzPlayer(p).TeamWest;
                        UnitInfo.ReorderUnit(u);
                    }, 1f);
                }
                else
                {
                    bool teamWest = PlayerInfo.FromBlzPlayer(p).TeamWest;
                    UnitInfo.ReorderUnit(u);
                }
            }
            else if (abilID == ID2.AbilityParasiteWindElemental)
            {
                unit uTarget = GetSpellTargetUnit();
                IssueTargetOrder(u, "selfdestruct", uTarget);
            }
        }

        public void OnChannel()
        {
            unit u = GetTriggerUnit();
            int abilID = GetSpellAbilityId();
            if (abilID == ID2.AbilityHealPrayer)
            {
                General.InvokeDelayed(() =>
                {
                    bool teamWest = PlayerInfo.FromBlzPlayer(GetOwningPlayer(u)).TeamWest;
                    IssueImmediateOrder(u, "healoff");
                    UnitInfo.ReorderUnit(u);
                }, 1f);
                General.InvokeDelayed(() => { IssueImmediateOrder(u, "healon"); }, 20f);
            }
            else if (abilID == ID.Heal1 || abilID == ID.Heal2 || abilID == ID.Heal3 /*|| abilID == ID.Heal7*/)
            {
                General.InvokeDelayed(() =>
                {
                    bool teamWest = PlayerInfo.FromBlzPlayer(GetOwningPlayer(u)).TeamWest;
                    IssueImmediateOrder(u, "healoff");
                    UnitInfo.ReorderUnit(u);
                }, 1f);
                General.InvokeDelayed(() => { IssueImmediateOrder(u, "healon"); }, 15f);
            }
            else if (abilID == ID.Heal4 || abilID == ID.Heal5 /*|| abilID == ID.Heal6*/)
            {
                bool teamWest = PlayerInfo.FromBlzPlayer(GetOwningPlayer(u)).TeamWest;
                General.InvokeDelayed(() =>
                {
                    if (GetUnitTypeId(u) == ID.Keeper && BlzGetUnitAbilityCooldownRemaining(u, ID.AbilitySummonTreants) <= 0.0001f && GetUnitManaPercent(u) > 50f)
                    {
                        IssueImmediateOrder(u, "spiritwolf");
                    }
                    else
                    {
                        bool teamWest = PlayerInfo.FromBlzPlayer(GetOwningPlayer(u)).TeamWest;
                        IssueImmediateOrder(u, "healoff");
                        UnitInfo.ReorderUnit(u);
                    }
                }, 1f);
                General.InvokeDelayed(() => { IssueImmediateOrder(u, "healon"); }, 7f);
            }
            else if (IsUnitType(u, UNIT_TYPE_PEON))
            {
                int itemID;
                if (ID2.AbilityShopBuyToItem.TryGetValue(abilID, out itemID))
                {
                    int cost;
                    if (ID2.ItemToCost.TryGetValue(itemID, out cost))
                    {
                        player p = GetOwningPlayer(u);
                        if (itemID == FourCC("I00I"))
                        {
                            int availableLumber = GetPlayerState(p, PLAYER_STATE_RESOURCE_LUMBER);
                            if (availableLumber >= cost)
                            {
                                unit shop = GetPlayerId(p) < 3 ? Round.Instance.CastleWest : Round.Instance.CastleEast;
                                player prevShopOwner = GetOwningPlayer(shop);
                                SetUnitOwner(shop, p, false);
                                IssueImmediateOrderById(shop, itemID);
                                SetUnitOwner(shop, prevShopOwner, false);
                            }

                        } else
                        {
                            int availableGold = GetPlayerState(p, PLAYER_STATE_RESOURCE_GOLD);
                            if (availableGold >= cost)
                            {
                                unit shop = GetPlayerId(p) < 3 ? Round.Instance.CastleWest : Round.Instance.CastleEast;
                                player prevShopOwner = GetOwningPlayer(shop);
                                SetUnitOwner(shop, p, false);
                                IssueImmediateOrderById(shop, itemID);
                                SetUnitOwner(shop, prevShopOwner, false);
                            }
                        }
                    }
                }
                if (ID2.AbilityBuyToMerc.TryGetValue(abilID, out itemID))
                {
                    int cost;
                    if (ID2.MercToCost.TryGetValue(itemID, out cost))
                    {
                        player p = GetOwningPlayer(u);
                        int availableGold = GetPlayerState(p, PLAYER_STATE_RESOURCE_GOLD);
                        if (availableGold >= cost)
                        {
                            unit shop = GetPlayerId(p) < 3 ? Round.Instance.MercenaryCampWest : Round.Instance.MercenaryCampEast;
                            player prevShopOwner = GetOwningPlayer(shop);
                            SetUnitOwner(shop, p, false);
                            IssueImmediateOrderById(shop, itemID);
                            SetUnitOwner(shop, prevShopOwner, false);
                        }
                    }
                }
            }
        }

        public void CastHibernation(unit u, int level)
        {
            float x = GetUnitX(u);
            float y = GetUnitY(u);
            bool teamWest = PlayerInfo.FromBlzPlayer(GetOwningPlayer(u)).TeamWest;
            float targetX = x + (teamWest ? -1000f : 1000f);

            //if (GetUnitTypeId(u) != ID.Bear1)
            IssueImmediateOrder(u, "howlofterror");

            General.InvokeDelayed(() =>
            {
                IssuePointOrder(u, "move", targetX, 0f);
                UnitAddAbility(u, ID.AbilityBearMoveSpeed);
            }, 1f);
            General.InvokeDelayed(() =>
            {
                UnitRemoveAbility(u, ID.AbilityBearMoveSpeed);
                float currentX = GetUnitX(u);
                if (RAbsBJ(currentX - targetX) < RAbsBJ(currentX - x))
                {
                    Buff.CastOnTarget(u, ID.AbilityBearSleepDummy);
                    TryContinueHibernation(u, 0, level);
                }
                else
                {
                    UnitInfo.ReorderUnit(u);
                }
            }, 4f);
        }

        public void TryContinueHibernation(unit u, int attempt, int level)
        {
            if (UnitHasBuffBJ(u, ID.BuffBearSleep) && attempt < 5)
            {
                Buff.CastOnTarget(u, ID.AbilityBearHealDummy, abilityLevel: level);
                Buff.CastOnTarget(u, ID.AbilityBearSleepDummy);
                if (attempt < 5)
                {
                    General.InvokeDelayed(() =>
                    {
                        TryContinueHibernation(u, attempt + 1, level);
                    }, 3f);
                }
            }
            else
            {
                bool teamWest = PlayerInfo.FromBlzPlayer(GetOwningPlayer(u)).TeamWest;
                UnitInfo.ReorderUnit(u);
            }
        }

        public void OnLinker(unit dyingUnit, bool teamWest)
        {
            int life = (int)GetUnitStateSwap(UNIT_STATE_MAX_LIFE, dyingUnit);
            if (teamWest)
            {
                LinkerGatheredLifeWest += life;
                int count = UnitInfo.UnitsWestAir.Count + UnitInfo.UnitsWestGround.Count;
                int lifeAddedPerUnit = LinkerGatheredLifeWest / count;
                if (lifeAddedPerUnit > 0)
                {
                    LinkerGatheredLifeWest -= count * lifeAddedPerUnit;
                    for (int i = UnitInfo.UnitsWestAir.Count-1; i >= 0; i--)
                    {
                        SetUnitLifeBJ(UnitInfo.UnitsWestAir[i].BlzUnit, GetUnitStateSwap(UNIT_STATE_LIFE, UnitInfo.UnitsWestAir[i].BlzUnit) + lifeAddedPerUnit);
                    }
                    for (int i = UnitInfo.UnitsWestGround.Count - 1; i >= 0; i--)
                    {
                        SetUnitLifeBJ(UnitInfo.UnitsWestGround[i].BlzUnit, GetUnitStateSwap(UNIT_STATE_LIFE, UnitInfo.UnitsWestGround[i].BlzUnit) + lifeAddedPerUnit);
                    }
                }
            }
            else
            {
                LinkerGatheredLifeEast += life;
                int count = UnitInfo.UnitsEastAir.Count + UnitInfo.UnitsEastGround.Count;
                int lifeAddedPerUnit = LinkerGatheredLifeEast / count;
                if (lifeAddedPerUnit > 0)
                {
                    LinkerGatheredLifeEast -= count * lifeAddedPerUnit;
                    for (int i = UnitInfo.UnitsEastAir.Count - 1; i >= 0; i--)
                    {
                        SetUnitLifeBJ(UnitInfo.UnitsEastAir[i].BlzUnit, GetUnitStateSwap(UNIT_STATE_LIFE, UnitInfo.UnitsEastAir[i].BlzUnit) + lifeAddedPerUnit);
                    }
                    for (int i = UnitInfo.UnitsEastGround.Count - 1; i >= 0; i--)
                    {
                        SetUnitLifeBJ(UnitInfo.UnitsEastGround[i].BlzUnit, GetUnitStateSwap(UNIT_STATE_LIFE, UnitInfo.UnitsEastGround[i].BlzUnit) + lifeAddedPerUnit);
                    }
                }
            }
        }

        public void OnJusticeShrine(unit dyingUnit, int ShrineCount)
        {
            if (ShrineCount > JusticeShrineReviveChances.Length) ShrineCount = JusticeShrineReviveChances.Length;
            if (GetRandomInt(0, 99) < JusticeShrineReviveChances[ShrineCount - 1])
            {
                if (dyingUnit != null && GetUnitAbilityLevel(dyingUnit, ID.LegendaryAbility) < 1)
                {
                    float x = GetUnitX(dyingUnit);
                    float y = GetUnitY(dyingUnit);
                    player formerOwner = GetOwningPlayer(dyingUnit);
                    int unitID = GetUnitTypeId(dyingUnit);
                    General.InvokeDelayed(() =>
                    {
                        if (Round.Instance.GetRoundTime() > 30f)
                        {
                            unit newUnit = CreateUnit(formerOwner, unitID, x, y, 0f);
                            UnitInfo.RemoveUnitInfo(dyingUnit, true);
                            if (newUnit != null)
                            {
                                DestroyEffect(AddSpecialEffect(Models.Ressurection, x, y));
                                UnitInfo info = UnitInfo.RegisterNewUnit(newUnit, true);
                                if (info != null)
                                {
                                    UnitInfo.AddUnitToTargetingLists(info);
                                }
                                else
                                {
                                    General.Error("Revived unit has no UnitInfo: " + GetUnitName(newUnit));
                                }
                            }
                        }
                    }, 2f);
                }
            }
        }

        public void UnitLeavesCastleArea()
        {
            unit u = GetLeavingUnit();
            if (IsUnitType(u, UNIT_TYPE_PEON))
            {
                if (IsUnitAlly(u, PlayerInfo.Players[0].BlzPlayer))
                {
                    player p = GetOwningPlayer(u);
                    SetUnitX(u, PlayerConstants.SpawnWest.X);
                    SetUnitY(u, PlayerConstants.SpawnWest.Y);
                    IssueImmediateOrder(u, "stop");
                    General.MsgPlayer(p, "Your builder may not leave the castle area!");
                }
                else
                {
                    player p = GetOwningPlayer(u);
                    SetUnitX(u, PlayerConstants.SpawnEast.X);
                    SetUnitY(u, PlayerConstants.SpawnEast.Y);
                    IssueImmediateOrder(u, "stop");
                    General.MsgPlayer(p, "Your builder may not leave the castle area!");
                }
            }
        }

        public void OnUnitOrdered()
        {
            if (GetIssuedOrderId() == ID.OrderSmart)
            {
                unit u = GetOrderedUnit();
                bool controllable = IsUnitType(u, UNIT_TYPE_STRUCTURE) || IsUnitType(u, UNIT_TYPE_PEON) || GetUnitTypeId(u) == ID2.Rakanishu;
                if (!controllable)
                {
                    player p = GetOwningPlayer(u);
                    PlayerInfo pInfo = PlayerInfo.FromBlzPlayer(p);
                    UnitInfo.ReorderUnit(u);
                    //Buff.CastOnTarget(u, ID.AbilityDisableAttack, abilityLevel: 2);
                    //General.MsgPlayer(p, "You are not supposed to control your fighters. Whenever you try, they will be blocked from attacking for 3 seconds.");
                    if (pInfo.BlzBuilder != null)
                    {
                        SelectUnitForPlayerSingle(pInfo.BlzBuilder, p);
                    }
                }
            }
        }

        private void OnUnitSummoned()
        {
            unit unitSummoner = GetSummoningUnit();
            unit unitSummoned = GetSummonedUnit();
            int idSummoner = GetUnitTypeId(unitSummoner);
            int idSummoned = GetUnitTypeId(unitSummoned);

            if (idSummoner == ID2.GreaterFireEle)
            {
                player player = GetOwningPlayer(unitSummoner);
                float x = GetUnitX(unitSummoned);
                float y = GetUnitY(unitSummoned);
                RemoveUnit(unitSummoned);
                unit unitReplacement = CreateUnit(player, ID2.GreaterFireEle, x, y, 0f);
                UnitInfo.registerNewAdhocUnit(unitReplacement, summoned: true);
            } else if (idSummoner == ID2.FireEle)
            {
                player player = GetOwningPlayer(unitSummoner);
                float x = GetUnitX(unitSummoned);
                float y = GetUnitY(unitSummoned);
                RemoveUnit(unitSummoned);
                unit unitReplacement = CreateUnit(player, ID2.FireEle, x, y, 0f);
                UnitInfo.registerNewAdhocUnit(unitReplacement, summoned: true);
            } else if (idSummoned == ID2.Lobster)
            {
                player player = GetOwningPlayer(unitSummoner);
                float x = GetUnitX(unitSummoned);
                float y = GetUnitY(unitSummoned);
                RemoveUnit(unitSummoned);
                unit unitReplacement = CreateUnit(player, ID2.Lobster, x, y, 0f);
                UnitInfo.registerNewAdhocUnit(unitReplacement, summoned: true);
            }
            else if (idSummoned == ID2.Treant1)
            {
                summonedToRealUnit(unitSummoned);
            }
            else if (idSummoned == ID2.Treant2)
            {
                summonedToRealUnit(unitSummoned);
            }
            else if (idSummoned == ID4.twoHydra)
            {
                summonedToRealUnit(unitSummoned);
            }
            else if (idSummoned == ID4.threeHydra)
            {
                summonedToRealUnit(unitSummoned);
            }
            else if (idSummoned == ID.GreaterWaterElemental)
            {
                unit newUnit = summonedToRealUnit(unitSummoned);
                UnitRemoveAbility(newUnit, ID.AbilityWaterIllusions);
                //UnitInfo.ReorderUnit(newUnit);
            }
        }

        public unit summonedToRealUnit(unit unitSummoned)
        {
            player player = GetOwningPlayer(unitSummoned);
            float x = GetUnitX(unitSummoned);
            float y = GetUnitY(unitSummoned);
            RemoveUnit(unitSummoned);
            unit unitReplacement = CreateUnit(player, GetUnitTypeId(unitSummoned), x, y, 0f);
            UnitInfo.registerNewAdhocUnit(unitReplacement, summoned: true);
            return unitReplacement;
        }
    }
}
