using System;
using System.Collections.Generic;
using static War3Api.Common;
using static War3Api.Blizzard;

namespace War3Map.Template.Source
{
    class Explosion
    {
        static public void Spawn(unit damager, float damage, float PosX, float PosY, float range, bool damageAllies = false, bool damageSelf = false, bool splatter = false, float igniteDmg = 0f, float igniteDuration = 0f, string igniteModel = "", string effectModel1 = "", string effectModel2 = "", System.Action<unit, unit> TargetFunc = null)
        {
            SpawnWithDamageType(damager, damage, ATTACK_TYPE_MAGIC, PosX, PosY, range, damageAllies, damageSelf, splatter, igniteDmg, igniteDuration, igniteModel, effectModel1, effectModel2, TargetFunc);
        }
        static public void SpawnWithDamageType(unit damager, float damage, attacktype attacktype, float PosX, float PosY, float range, bool damageAllies = false, bool damageSelf = false, bool splatter = false, float igniteDmg = 0f, float igniteDuration = 0f, string igniteModel = "", string effectModel1 = "", string effectModel2 = "", System.Action<unit, unit> TargetFunc = null)
        {
            player damagerPlayer = GetOwningPlayer(damager);
            location l = Location(PosX, PosY);
            group g = GetUnitsInRangeOfLocAll(range, l);
            ForGroupBJ(g, () =>
            {
                unit u = GetEnumUnit();
                if (IsUnitType(u, UNIT_TYPE_STRUCTURE))
                    return;
                bool friendly = !IsUnitEnemy(u, damagerPlayer);
                if (General.IsUnitMissleOrDummy(u) || !UnitAlive(u) || (!damageSelf && u == damager) || (!damageAllies && friendly))
                    return;
                if (damage > 0f)
                {
                    UnitDamageTarget(damager, u, damage, false, true, attacktype, DAMAGE_TYPE_LIGHTNING, WEAPON_TYPE_WHOKNOWS);
                }
                if (splatter)
                {
                    //Not needed for CF
                    //Splatter.HitEffect(u, damage);
                }
                if (igniteDmg > 0.001f)
                {
                    //Not needed for CF
                    //Ignition.Ignite(u, igniteDuration, igniteDmg, damager, igniteModel);
                }
                if (TargetFunc != null)
                {
                    TargetFunc(u, damager);
                }
            });
            DestroyGroup(g);
            RemoveLocation(l);
            if (effectModel1 != "")
            {
                effect e1 = AddSpecialEffect(effectModel1, PosX, PosY);
                DestroyEffect(e1);
            }
            if (effectModel2 != "")
            {
                effect e2 = AddSpecialEffect(effectModel2, PosX, PosY);
                DestroyEffect(e2);
            }
        }
        public static void divineStrike(unit damager, float damage, float PosX, float PosY, float range)
        {
            player damagerPlayer = GetOwningPlayer(damager);
            location l = Location(PosX, PosY);
            group g = GetUnitsInRangeOfLocAll(range, l);
            ForGroupBJ(g, () =>
            {
                unit u = GetEnumUnit();
                bool friendly = !IsUnitEnemy(u, damagerPlayer);
                if (IsUnitType(u, UNIT_TYPE_STRUCTURE) || General.IsUnitMissleOrDummy(u) || !UnitAlive(u) || friendly)
                    return;
                /*if (GetUnitTypeId(u) == ID.Bear1 || GetUnitTypeId(u) == ID.Bear2)
                {
                    SetUnitInvulnerable(u, false);
                }*/
                if (damage > 0f)
                {
                    UnitDamageTarget(damager, u, damage, false, true, ATTACK_TYPE_CHAOS, DAMAGE_TYPE_UNIVERSAL, WEAPON_TYPE_WHOKNOWS);
                }
            });
            DestroyGroup(g);
            RemoveLocation(l);
        }
    }
}

