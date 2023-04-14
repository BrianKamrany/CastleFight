using System;
using System.Collections.Generic;
using War3Map.Template.Common.Constants;
using static War3Api.Common;
using static War3Api.Blizzard;

namespace War3Map.Template.Source
{
    class ComboLightning
    {
        static public readonly float LightningSpeed = 15f;
        static public readonly float LightningTimerInterval = 0.33f;

        public bool active = true;
        public float x;
        public float y;
        public float dx;
        public float dy;
        public float dmg;
        public float TimeRemaining = 10f;
        public effect e;
        public unit owner;
        public player ownerPlayer;

        public ComboLightning(unit in_owner, float in_x, float in_y)
        {
            owner = in_owner;
            ownerPlayer = GetOwningPlayer(owner);
            x = in_x;
            y = in_y;
            e = AddSpecialEffect(Models.LightningShieldTarget, x, y);
            BlzSetSpecialEffectScale(e, 0.1f);
            float f = GetRandomReal(0f, 0.999f);
            dx = General.Sin(f) * LightningSpeed / LightningTimerInterval;
            dy = General.Cos(f) * LightningSpeed / LightningTimerInterval;
        }

        public void Tick()
        {
            if (!active)
            {
                return;
            }
            x += dx + GetRandomReal(-50f, 50f);
            y += dy + GetRandomReal(-50f, 50f);
            if (x < -General.MapSize || x > General.MapSize || y < -General.MapSizeVertical || y > General.MapSizeVertical)
            {
                active = false;
                DestroyEffect(e);
                e = null;
                owner = null;
                return;
            }
            BlzSetSpecialEffectX(e, x);
            BlzSetSpecialEffectY(e, y);
            if (TimeRemaining >= 9.99f)
            {
                BlzSetSpecialEffectScale(e, 0.9f);
            }

            location l = Location(x, y);
            group g = GetUnitsInRangeOfLocAll(96f, l);
            bool hitUnit = false;
            ForGroupBJ(g, () =>
            {
                unit uEnum = GetEnumUnit();
                if (hitUnit || General.IsUnitMissleOrDummy(uEnum) || !UnitAlive(uEnum) || !IsUnitEnemy(uEnum, ownerPlayer) || IsUnitType(uEnum, UNIT_TYPE_STRUCTURE) || IsUnitType(uEnum, UNIT_TYPE_PEON) || IsUnitType(uEnum, UNIT_TYPE_FLYING)) return;
                hitUnit = true;
                DestroyEffect(AddSpecialEffect(Models.ChimaeraLightningMissile, GetUnitX(uEnum), GetUnitY(uEnum)));
                UnitDamageTarget(owner, uEnum, dmg, false, true, ATTACK_TYPE_NORMAL, DAMAGE_TYPE_FIRE, WEAPON_TYPE_WHOKNOWS); //ATTACK_TYPE_NORMAL = spell
            });
            DestroyGroup(g);
            RemoveLocation(l);
            if (hitUnit)
            {
                active = false;
                DestroyEffect(e);
                e = null;
                owner = null;
            }
            else
            {
                TimeRemaining -= LightningTimerInterval;
                if (TimeRemaining <= 0f)
                {
                    active = false;
                    DestroyEffect(e);
                    e = null;
                    owner = null;
                }
            }
        }
    }

    class Rakanishu
    {
        static protected trigger trgDmg = null;
        static protected Dictionary<unit, float> dmgTaken = new Dictionary<unit, float>();
        static protected List<ComboLightning> ActiveLightnings = new List<ComboLightning>();
        static protected timer LightningTimer = null;

        public Rakanishu()
        {
            trgDmg = CreateTrigger();
            TriggerAddAction(trgDmg, OnUnitDamaged);
        }

        static public void RegisterRakanishu(unit u)
        {
            TriggerRegisterUnitEvent(trgDmg, u, EVENT_UNIT_DAMAGED);
            dmgTaken.Add(u, 0f);
        }

        public void OnUnitDamaged()
        {
            unit u = BlzGetEventDamageTarget();
            float dmg = GetEventDamage();
            float prevDmg = 0f;
            if (dmgTaken.TryGetValue(u, out prevDmg))
            {
                dmg += prevDmg;
                while (dmg >= 100f)
                {
                    dmg -= 100f;
                    EmitLightnings(u);
                }
                dmgTaken[u] = dmg;
            }
        }

        static public void EmitLightnings(unit u)
        {
            if (LightningTimer == null)
            {
                LightningTimer = CreateTimer();
                TimerStart(LightningTimer, ComboLightning.LightningTimerInterval, true, OnLightningTimer);
            }
            for (int i = 0; i < 7; i++)
            {
                ComboLightning l = new ComboLightning(u, GetUnitX(u), GetUnitY(u));
                l.dmg = 50 * GetUnitAbilityLevel(u, ID2.AbilityCFC6RakanishuEvasion);
                ActiveLightnings.Add(l);
            }
        }

        static public void OnLightningTimer()
        {
            for (int i = ActiveLightnings.Count - 1; i >= 0; i--)
            {
                ActiveLightnings[i].Tick();
                if (!ActiveLightnings[i].active)
                {
                    ActiveLightnings.RemoveAt(i);
                }
            }
        }
    }
}
