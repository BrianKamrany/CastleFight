using static War3Api.Common;
using static War3Api.Blizzard;
using War3Map.Template.Common.Constants;
using System.Collections.Generic;

namespace War3Map.Template.Source
{
    class Buff
    {
        static protected Dictionary<player, unit> CasterPerPlayer = new Dictionary<player, unit>(7);
        static protected Dictionary<unit, int> EnergyShieldedUnits = new Dictionary<unit, int>();
        static protected Dictionary<unit, unit> VictimPerDummyAttacker = new Dictionary<unit, unit>();
        static protected player PassivePlayer = null;
        static protected unit CasterTargetDummy = null;

        static public void CleanUpRound()
        {
            EnergyShieldedUnits.Clear();
            VictimPerDummyAttacker.Clear();
        }


        static public void Initialize()
        {
            PassivePlayer = Player(PLAYER_NEUTRAL_PASSIVE);
            unit CasterNeutral = CreateUnit(Player(PLAYER_NEUTRAL_PASSIVE), ID.CastDummy, 0, 0, 0);
            SetUnitPathing(CasterNeutral, false);
            FogModifierStart(CreateFogModifierRect(PassivePlayer, FOG_OF_WAR_VISIBLE, General.WholeMapRect, true, true));
            CasterPerPlayer.Add(PassivePlayer, CasterNeutral);

            CasterTargetDummy = CreateUnit(Player(PLAYER_NEUTRAL_PASSIVE), ID.CastTargetDummy, 0, 0, 0);
            SetUnitPathing(CasterTargetDummy, false);

            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                unit caster = CreateUnit(PlayerInfo.Players[i].BlzPlayer, ID.CastDummy, 0, 0, 0);
                CasterPerPlayer.Add(PlayerInfo.Players[i].BlzPlayer, caster);
                SetUnitPathing(caster, false);
            }

            var trgUnitAttacked = CreateTrigger();
            TriggerRegisterAnyUnitEventBJ(trgUnitAttacked, EVENT_PLAYER_UNIT_ATTACKED);
            TriggerAddAction(trgUnitAttacked, OnUnitAttacked);
        }

        static public void OnUnitAttacked()
        {
            unit uVictim = GetTriggerUnit();
            unit uAttacker = GetAttacker();
            unit assignedTarget;
            if (VictimPerDummyAttacker.TryGetValue(uAttacker, out assignedTarget))
            {
                if (assignedTarget != uVictim)
                {
                    int attempts = GetUnitUserData(uAttacker);
                    if (attempts == 0)
                    {
                        SetUnitUserData(uAttacker, 1);
                        General.Error("Dummy " + GetUnitName(uAttacker) + " attacked wrong unit ONCE. Reordering.");
                        IssueTargetOrderById(uAttacker, ID.OrderAttack, assignedTarget);
                    }
                    else
                    {
                        General.Error("Dummy " + GetUnitName(uAttacker) + " attacked wrong unit.");
                        VictimPerDummyAttacker.Remove(uAttacker);
                        RemoveUnit(uAttacker);
                    }
                }
            }
        }

        static public void CastOnTargetsInArea(float x, float y, float aoe, int abilityID, player asPlayer = null, int abilityLevel = 1, unit missileOriginUnit = null, int maxAmount = 50, System.Action<unit> TargetFunc = null, bool airOnly = false, bool groundOnly = false, bool canTargetStructures = false, bool alliesOnly = false, bool enemiesOnly = false)
        {
            int orderID;
            if (!ID3.AbilityToOrderId.TryGetValue(abilityID, out orderID))
            {
                General.Error("Error: Order ID missing for CastOnTargetsInArea ability " + abilityID);
                return;
            }
            unit Caster = CasterPerPlayer[asPlayer != null ? asPlayer : PassivePlayer];
            UnitAddAbility(Caster, abilityID);
            if (abilityLevel > 1)
            {
                SetUnitAbilityLevel(Caster, abilityID, abilityLevel);
            }
            int targetsHit = 0;
            location locCaster = Location(GetUnitX(missileOriginUnit), GetUnitY(missileOriginUnit));
            location loc = Location(x, y);
            group selectedUnits = GetUnitsInRangeOfLocAll(aoe, loc);
            ForGroupBJ(selectedUnits, () =>
            {
                if (targetsHit >= maxAmount)
                {
                    return;
                }
                unit targetUnit = GetEnumUnit();
                if (General.IsUnitMissleOrDummy(targetUnit) || !UnitAlive(targetUnit)) return;
                bool flyer = IsUnitType(targetUnit, UNIT_TYPE_FLYING);
                if (flyer && groundOnly) return;
                if (!flyer && airOnly) return;
                if (!canTargetStructures && IsUnitType(targetUnit, UNIT_TYPE_STRUCTURE)) return;
                if (asPlayer != null && (alliesOnly || enemiesOnly))
                {
                    bool friendly = !IsUnitEnemy(targetUnit, asPlayer);
                    if ((alliesOnly && !friendly) || (enemiesOnly && friendly)) return;
                }
                float targetX = GetUnitX(targetUnit);
                float targetY = GetUnitY(targetUnit);
                fogmodifier fm = null;
                if (asPlayer != null && !IsVisibleToPlayer(targetX, targetY, asPlayer))
                {
                    fm = CreateFogModifierRadius(asPlayer, FOG_OF_WAR_VISIBLE, targetX, targetY, 150f, true, true);
                    FogModifierStart(fm);
                }
                if (missileOriginUnit != null)
                {
                    location locTarget = Location(targetX, targetY);
                    SetUnitPositionLocFacingLocBJ(Caster, locCaster, locTarget);
                    RemoveLocation(locTarget);
                }
                else
                {
                    SetUnitX(Caster, targetX);
                    SetUnitY(Caster, targetY);
                }
                IssueTargetOrderById(Caster, orderID, targetUnit);
                targetsHit++;
                if (fm != null)
                {
                    FogModifierStop(fm);
                    DestroyFogModifier(fm);
                }
                if (TargetFunc != null)
                {
                    TargetFunc(targetUnit);
                }
            });
            DestroyGroup(selectedUnits);
            RemoveLocation(loc);
            RemoveLocation(locCaster);
            UnitRemoveAbility(Caster, abilityID);
        }

        static public bool CastOnTarget(unit targetUnit, int abilityID, player asPlayer = null, int abilityLevel = 1, unit missileOriginUnit = null, bool EnergyShieldApplies = false, bool uniqueDummy = false)
        {
            int orderID;
            if (!ID3.AbilityToOrderId.TryGetValue(abilityID, out orderID))
            {
                General.Error("Error: Order ID missing for CastOnTarget ability " + abilityID);
                return false;
            }
            if (uniqueDummy && missileOriginUnit == null)
            {
                General.Error("Error: missileOriginUnit missing for CastOnTarget uniqueDummy ability " + abilityID);
                return false;
            }

            if (EnergyShieldApplies)
            {
                if (GetUnitAbilityLevel(targetUnit, ID.LegendaryAbility) > 0)
                {
                    return false;
                }
                if (UnitHasBuffBJ(targetUnit, ID.BuffEnergyShield))
                {
                    OnBuffEnergyShieldedUnit(targetUnit);
                    return false;
                }
                if (TryInduceRage(targetUnit))
                {
                    return false;
                }
            }

            unit Caster = uniqueDummy ? CreateUnit(asPlayer != null ? asPlayer : PassivePlayer, ID.CastDummy, GetUnitX(missileOriginUnit), GetUnitY(missileOriginUnit), 0f) : CasterPerPlayer[asPlayer != null ? asPlayer : PassivePlayer];
            float targetX = GetUnitX(targetUnit);
            float targetY = GetUnitY(targetUnit);
            fogmodifier fm = null;

            if (uniqueDummy)
            {
                Abilities.Instance.UniqueCastDummies.Add(Caster, 0);
            }
            if (asPlayer != null && !IsVisibleToPlayer(targetX, targetY, asPlayer))
            {
                fm = CreateFogModifierRadius(asPlayer, FOG_OF_WAR_VISIBLE, targetX, targetY, 250f, true, true);
                FogModifierStart(fm);
            }
            if (missileOriginUnit != null)
            {
                location locCaster = Location(GetUnitX(missileOriginUnit), GetUnitY(missileOriginUnit));
                location locTarget = Location(targetX, targetY);
                SetUnitPositionLocFacingLocBJ(Caster, locCaster, locTarget);
                RemoveLocation(locCaster);
                RemoveLocation(locTarget);
            }
            else
            {
                SetUnitX(Caster, targetX);
                SetUnitY(Caster, targetY);
            }
            UnitAddAbility(Caster, abilityID);
            if (abilityLevel > 1)
            {
                SetUnitAbilityLevel(Caster, abilityID, abilityLevel);
            }
            IssueTargetOrderById(Caster, orderID, targetUnit);
            if (fm != null)
            {
                FogModifierStop(fm);
                DestroyFogModifier(fm);
            }
            if (!uniqueDummy)
            {
                UnitRemoveAbility(Caster, abilityID);
            }

            return true;
        }

        static public void CastOnLocation(float x, float y, int abilityID, player asPlayer = null, int abilityLevel = 1, unit missileOriginUnit = null, bool UseCastTargetDummy = false, bool uniqueDummy = false)
        {
            int orderID;
            if (!ID3.AbilityToOrderId.TryGetValue(abilityID, out orderID))
            {
                General.Error("Error: Order ID missing for CastOnTarget ability " + abilityID);
                return;
            }
            unit Caster = uniqueDummy ? CreateUnit(asPlayer != null ? asPlayer : PassivePlayer, ID.CastDummy, x, y, 0f) : CasterPerPlayer[asPlayer != null ? asPlayer : PassivePlayer];
            if (uniqueDummy)
            {
                Abilities.Instance.UniqueCastDummies.Add(Caster, 0);
            }
            if (missileOriginUnit != null)
            {
                location locCaster = Location(GetUnitX(missileOriginUnit), GetUnitY(missileOriginUnit));
                location locTarget = Location(x, y);
                SetUnitPositionLocFacingLocBJ(Caster, locCaster, locTarget);
                RemoveLocation(locCaster);
                RemoveLocation(locTarget);
            }
            else
            {
                SetUnitX(Caster, x);
                SetUnitY(Caster, y);
            }
            UnitAddAbility(Caster, abilityID);
            if (abilityLevel > 1)
            {
                SetUnitAbilityLevel(Caster, abilityID, abilityLevel);
            }
            if (UseCastTargetDummy)
            {
                SetUnitX(CasterTargetDummy, x);
                SetUnitY(CasterTargetDummy, y);
                IssueTargetOrderById(Caster, orderID, CasterTargetDummy);
            }
            else
            {
                IssuePointOrderById(Caster, orderID, x, y);
            }
            if (!uniqueDummy)
            {
                UnitRemoveAbility(Caster, abilityID);
            }
        }

        static public void CastInstant(float x, float y, int abilityID, player asPlayer = null, int abilityLevel = 1, bool uniqueDummy = false, float sightRange = -1)
        {
            int orderID;
            if (!ID3.AbilityToOrderId.TryGetValue(abilityID, out orderID))
            {
                General.Error("Error: Order ID missing for CastInstant ability " + abilityID);
                return;
            }
            unit Caster = uniqueDummy ? CreateUnit(asPlayer != null ? asPlayer : PassivePlayer, ID.CastDummy, x, y, 0f) : CasterPerPlayer[asPlayer != null ? asPlayer : PassivePlayer];
            SetUnitX(Caster, x);
            SetUnitY(Caster, y);
            UnitAddAbility(Caster, abilityID);
            if (sightRange >= 0f)
            {
                BlzSetUnitRealField(Caster, UNIT_RF_SIGHT_RADIUS, sightRange);
            }
            if (abilityLevel > 1)
            {
                SetUnitAbilityLevel(Caster, abilityID, abilityLevel);
            }
            if (uniqueDummy)
            {
                Abilities.Instance.UniqueCastDummies.Add(Caster, 0);
            }
            IssueImmediateOrderById(Caster, orderID);
            if (!uniqueDummy)
            {
                UnitRemoveAbility(Caster, abilityID);
            }
            if (!uniqueDummy && sightRange > 0f)
            {
                BlzSetUnitRealField(Caster, UNIT_RF_SIGHT_RADIUS, 0f);
            }
        }

        static public void AttackOnTarget(unit targetUnit, int dummyID, player asPlayer = null, unit missileOriginUnit = null)
        {
            float targetX = GetUnitX(targetUnit);
            float targetY = GetUnitY(targetUnit);
            float originX = targetX;
            float originY = targetY;
            float facing = 0f;
            if (missileOriginUnit != null)
            {
                originX = GetUnitX(missileOriginUnit);
                originY = GetUnitY(missileOriginUnit);
                facing = General.CalcFacing(targetX - originX, targetY - originY);
            }

            if (asPlayer != null)
            {
                fogmodifier fm = CreateFogModifierRadius(asPlayer, FOG_OF_WAR_VISIBLE, targetX, targetY, 150f, true, true); //96 sight range is not enough to reveal building
                FogModifierStart(fm);
                General.InvokeDelayed(() =>
                {
                    unit Caster = CreateUnit(asPlayer, dummyID, targetX, targetY, facing);
                    SetUnitX(Caster, originX);
                    SetUnitY(Caster, originY);
                    IssueTargetOrderById(Caster, ID.OrderAttack, targetUnit);
                    VictimPerDummyAttacker.Add(Caster, targetUnit); //Prevent attack on other unit if attack on main target failed
                    General.InvokeDelayed(() =>
                    {
                        FogModifierStop(fm);
                        DestroyFogModifier(fm);
                        General.InvokeDelayed(() =>
                        {
                            VictimPerDummyAttacker.Remove(Caster);
                            RemoveUnit(Caster);
                        }, 17f); //Caster should have 20+ sec cooldown
                    }, 1f); //Must wait 1sec after attack order (turn rate?)
                    
                }, 1f); //Must wait 1sec before attack order (fog modifier building up slowly?)
            }
            else
            {
                unit Caster = CreateUnit(asPlayer, dummyID, targetX, targetY, facing);
                SetUnitX(Caster, originX);
                SetUnitY(Caster, originY);
                IssueTargetOrderById(Caster, ID.OrderAttack, targetUnit);
                VictimPerDummyAttacker.Add(Caster, targetUnit); //Prevent attack on other unit if attack on main target failed
                General.InvokeDelayed(() =>
                {
                    VictimPerDummyAttacker.Remove(Caster);
                    RemoveUnit(Caster);
                }, 19f); //Caster should have 20+ sec cooldown
            }
        }

        static public unit FindTargetUnit(int abilityID, bool allied = true, bool groundOnly = false, bool airOnly = false, bool structuresOnly = false, player relativeTo = null, int retriesIfHasBuffAlready = 5, bool allowDoubleBuff = true, bool IncludeLegendaries = true)
        {
            if (UnitInfo.Units.Count == 0)
            {
                return null;
            }

            bool relativePlayerIsWest = GetPlayerId(relativeTo) < 3;
            bool pickFromTeamWest = (relativePlayerIsWest && allied) || (!relativePlayerIsWest && !allied);
            int maxIndex = -1; //GetRandomInt upper bound is inclusive
            int groundMaxIndex = -1;
            int airMaxIndex = -1;
            int structMaxIndex = -1;
            int structCount = 0;
            int airCount = 0;
            int groundCount = 0;
            if (!airOnly && !structuresOnly)
            {
                groundCount = pickFromTeamWest ? UnitInfo.UnitsWestGround.Count : UnitInfo.UnitsEastGround.Count;
                maxIndex += groundCount;
                groundMaxIndex = maxIndex;
            }
            if (!groundOnly && !structuresOnly)
            {
                airCount = pickFromTeamWest ? UnitInfo.UnitsWestAir.Count : UnitInfo.UnitsEastAir.Count;
                maxIndex += airCount;
                airMaxIndex = maxIndex;
            }
            if (structuresOnly)
            {
                structCount = pickFromTeamWest ? UnitInfo.UnitsWestStruct.Count : UnitInfo.UnitsEastStruct.Count;
                maxIndex += structCount;
                structMaxIndex = maxIndex;
            }
            if (maxIndex == -1)
            {
                return null;
            }

            unit newTarget = null;
            unit newTargetDoubleBuffFallback = null;
            int buffID;
            ID.AbilityToBuffId.TryGetValue(abilityID, out buffID);

            int rndIndex = 0;
            int retries = 0;
            while (retries < retriesIfHasBuffAlready && newTarget == null)
            {
                rndIndex = GetRandomInt(0, maxIndex);
                if (rndIndex > airMaxIndex && structCount > 0)
                {
                    newTarget = pickFromTeamWest ? UnitInfo.UnitsWestStruct[rndIndex - airMaxIndex - 1].BlzUnit : UnitInfo.UnitsEastStruct[rndIndex - airMaxIndex - 1].BlzUnit;
                }
                else if (rndIndex > groundMaxIndex && airCount > 0)
                {
                    newTarget = pickFromTeamWest ? UnitInfo.UnitsWestAir[rndIndex - groundMaxIndex - 1].BlzUnit : UnitInfo.UnitsEastAir[rndIndex - groundMaxIndex - 1].BlzUnit;
                }
                else
                {
                    newTarget = pickFromTeamWest ? UnitInfo.UnitsWestGround[rndIndex].BlzUnit : UnitInfo.UnitsEastGround[rndIndex].BlzUnit;
                }

                bool legendaryStateMatches = IncludeLegendaries || (GetUnitAbilityLevel(newTarget, ID.LegendaryAbility) == 0);
                bool allyStateMatches = IsUnitAlly(newTarget, relativeTo) == allied; //Check this because we don't move unit to other list during Mass Confusion.
                bool buffStateMatches = buffID == 0 || !UnitHasBuffBJ(newTarget, buffID);
                if (!buffStateMatches || !allyStateMatches || !legendaryStateMatches)
                {
                    retries++;
                    newTarget = null;
                    if (allowDoubleBuff)
                    {
                        newTargetDoubleBuffFallback = newTarget;
                    }
                }
            }
            //General.Debug("picked "+GetUnitName(newTarget)+ " rndIndex: "+ rndIndex+"/"+ maxIndex + " eastair: "+ UnitInfo.UnitsEastAir.Count, 3f);

            if (newTarget == null && newTargetDoubleBuffFallback != null)
            {
                newTarget = newTargetDoubleBuffFallback;
            }

            return newTarget;
        }

        static public void OnBuffEnergyShieldedUnit(unit targetUnit)
        {
            int shieldCharges;
            if (EnergyShieldedUnits.TryGetValue(targetUnit, out shieldCharges))
            {
                if (shieldCharges == 2)
                {
                    SetUnitLifePercentBJ(targetUnit, 100f);
                }
                shieldCharges--;
                if (shieldCharges == 0)
                {
                    EnergyShieldedUnits.Remove(targetUnit);
                    UnitRemoveBuffBJ(ID.BuffEnergyShield, targetUnit);
                }
                else
                {
                    EnergyShieldedUnits[targetUnit] = shieldCharges;
                }
                float x = GetUnitX(targetUnit);
                float y = GetUnitY(targetUnit);
                effect e1 = AddSpecialEffect(Models.InvisibilityTarget, x, y);
                location l = Location(x, y);
                BlzSetSpecialEffectHeight(e1, GetUnitFlyHeight(targetUnit) + GetLocationZ(l) + 20f);
                BlzSetSpecialEffectTimeScale(e1, 2f);
                RemoveLocation(l);
                General.InvokeDelayed(() =>
                {
                    DestroyEffect(e1);
                }, 1f);
            }
        }

        static public void EnergyShieldUnit(unit targetUnit, int abilityLevel = 1)
        {
            EnergyShieldedUnits.Add(targetUnit, abilityLevel);
            CastOnTarget(targetUnit, ID.AbilityEnergyShield);
        }

        static public bool TryInduceRage(unit u)
        {
            if (GetUnitTypeId(u) != ID3.Shredder)
            {
                return false;
            }
            int lvl = GetUnitAbilityLevel(u, ID3.AbilityShredderAttackSpeed);
            if (lvl < 5)
            {
                SetUnitAbilityLevel(u, ID3.AbilityShredderAttackSpeed, lvl + 1);
            }
            bool shield = GetRandomInt(0, 99) < 60;
            if (shield)
            {
                float x = GetUnitX(u);
                float y = GetUnitY(u);
                effect e1 = AddSpecialEffect(Models.InvisibilityTarget, x, y);
                location l = Location(x, y);
                BlzSetSpecialEffectTimeScale(e1, 2f);
                RemoveLocation(l);
                General.InvokeDelayed(() =>
                {
                    DestroyEffect(e1);
                }, 1f);
            }
            return !shield;
        }

        static public void OnUnitRemoved(unit u)
        {
            EnergyShieldedUnits.Remove(u);
        }
    }
}
