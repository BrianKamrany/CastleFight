using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static War3Api.Common;
using static War3Api.Blizzard;

namespace War3Map.Template.Source
{
    class General
    {
        public static bool DebugMode = false;
        //public static bool DebugMode = true;

        public static readonly float CliffHeight = 128f;
        public static readonly float PI = (float)System.Math.PI;
        public static readonly float TWOPI = (float)System.Math.PI * 2f;
        public static readonly int DummyPointValue = 1;
        public static timer GameTimeTimer;
        public static float MapSize = 6200f; //Not all of this is playable, because the map is not square.
        public static float MapSizeVertical = 3600f; //Not all of this is playable, because the map is not square.
        public static region WholeMap;
        public static rect WholeMapRect;
        public static rect WestCastleAreaRect;
        public static rect EastCastleAreaRect;
        public static rect WestMapRect;
        public static rect EastMapRect;
        public static int BaseCliffLevel;
        public static float FriendlyFireDmgFactor = 0.1f;
        public static bool ErrorHappenedDisplayed = false;
        public static int ErrorFloatingTextNumber = 0;

        //static private Random Rand = new Random(); //Random desyncs the game
        static private float[] SinTable;
        static private float[] CosTable;

        public static void Initialize()
        {
            GameTimeTimer = CreateTimer();
            TimerStart(General.GameTimeTimer, 9999, false, () => { General.Error("GameTimeTimer elapsed!"); });
            BaseCliffLevel = GetTerrainCliffLevel(0, 0);
            WholeMapRect = Rect(-MapSize, -MapSizeVertical, MapSize, MapSizeVertical);
            WholeMap = CreateRegionFromRect(WholeMapRect);
            WestCastleAreaRect = Rect(-MapSize, -2050, -1950, 2050);
            EastCastleAreaRect = Rect(1950, -2050, MapSize, 2050);
            WestMapRect = Rect(-MapSize, -MapSizeVertical, -1950 + 200, MapSizeVertical);
            EastMapRect = Rect(1950 - 200, -MapSizeVertical, MapSize, MapSizeVertical);
            SinTable = GenerateSinTable();
            CosTable = GenerateCosTable();
        }

        public static float GetGameTime()
        {
            return TimerGetElapsed(GameTimeTimer);
        }

        public static void MsgAll(string s, float duration = 10f)
        {
            for (int i = 0; i < PlayerInfo.NumPlayers; i++)
            {
                DisplayTimedTextToPlayer(Player(i), 0, 0, duration, s);
            }
        }

        public static void MsgPlayer(player p, string s)
        {
            float duration = 2f;
            DisplayTimedTextToPlayer(p, 0, 0, duration, s);
        }

        public static void Debug(string s, float duration = 15f)
        {
#if DEBUG
            if (DebugMode)
            {
                DisplayTimedTextToPlayer(GetLocalPlayer(), 0, 0, duration, "|cffff00ff"+s+"|r");
            }
#endif
        }

        public static void Error(string s)
        {
            float duration = 5f;
#if DEBUG
            if (DebugMode)
            {
                DisplayTimedTextToPlayer(GetLocalPlayer(), 0, 0, duration, "|cffff0000ERROR:|r " + s);
            }
            else
#endif
            {
                if (!ErrorHappenedDisplayed)
                {
                    ErrorHappenedDisplayed = true;
                    //DisplayTimedTextToPlayer(GetLocalPlayer(), 0, 0, duration, "|cffff0000Script warning occurred. See south-west corner.|r ");
                }
            }
            CreateErrorFloatingText(s);
        }

        static protected void CreateErrorFloatingText(string s)
        {
            if (ErrorFloatingTextNumber > 40)
            {
                return;
            }

            texttag text = CreateTextTag();
            SetTextTagPermanent(text, true);
            SetTextTagPos(text, -6000f + ((ErrorFloatingTextNumber % 20) * 520f), -2600f - (500f * (ErrorFloatingTextNumber/20)), 0f);
            SetTextTagVisibility(text, true);
            SetTextTagText(text, s, 0.0276f);

            ErrorFloatingTextNumber++;
        }

        public static region CreateRegionFromRect(rect inRect)
        {
            region r = CreateRegion();
            RegionAddRect(r, inRect);
            return r;
        }

        public static void InvokeDelayed(System.Action func, float delay)
        {
            var timer = CreateTimer();
            TimerStart(timer, delay, false, () =>
            {
                DestroyTimer(timer);
                func();
            });
        }

        public static void InvokeDelayedHardcoded(System.Action func)
        {
            var timer = CreateTimer();
            TimerStart(timer, 0.10f, false, () =>
            {
                DestroyTimer(timer);
                func();
            });
        }

        public static float CalcFacing(float dx, float dy)
        {
            float facing = ((Atan2(dy, dx) / General.PI) * 180f) % 360f;
            if (facing < 0f) facing += 360f; //Negative values despite modulo
            return facing;
        }

        public static float RandomFloat(float min, float max)
        {
            return GetRandomReal(min, max);
        }

        static public void DamageUnit(unit BlzUnitDamager, unit BlzUnitTarget, float damage, bool splatter = true, bool ignoreArmor = false)
        {
            if (damage > 0.001f)
            {
                damagetype dmgtype = ignoreArmor ? DAMAGE_TYPE_UNIVERSAL : DAMAGE_TYPE_NORMAL;
                UnitDamageTarget(BlzUnitDamager, BlzUnitTarget, damage, false, true, ATTACK_TYPE_CHAOS, dmgtype, WEAPON_TYPE_WHOKNOWS);
                //Splatter.HitEffect(BlzUnitTarget, damage);
            }
        }

        static public void MakeUnitStop(unit u)
        {
            if (GetUnitCurrentOrder(u) != ID.OrderStop)
            {
                PauseUnit(u, true);
                IssueImmediateOrder(u, "stop");
                PauseUnit(u, false);
            }
        }

        static public bool IsUnitMissleOrDummy(unit u)
        {
            return GetUnitPointValue(u) == General.DummyPointValue;
        }

        static public bool IsUnitSummoned(unit u)
        {
            int id = GetUnitTypeId(u);
            return id == ID2.Mutation || id == ID2.Lobster
                || id == ID2.Treant1 || id == ID2.Treant2 || id == ID2.GiantSpider || id == ID2.ForestSpider
                || id == ID2.SkeletonWarrior || id == ID2.SkeletonArcher || id == ID2.SkeletalMage
                || id == ID2.GreaterSkeletonWarrior || id == ID2.GreaterSkeletonArcher || id == ID2.GreaterSkeletalMage
                || id == ID2.SkeletalHero || id == ID2.SkeletalGeneral
                || id == ID2.VampireLesser || id == ID2.Vampire
                || id == ID2.GreaterFireEle || id == ID2.FireEle || id == ID.GreaterWaterElemental
                || id == ID2.Tentacle;
        }

        /*static public bool IsUnitSummoned(unit u)
        {
            return IsUnitType(u, UNIT_TYPE_SUMMONED) || UnitHasBuffBJ(u, ID2.BuffTimedLife) || UnitHasBuffBJ(u, ID2.BuffSummonedUnit);
        }*/

        static public bool IsUnitSummonedOrDummy(unit u)
        {
            return GetUnitPointValue(u) == General.DummyPointValue || IsUnitSummoned(u);
        }

        static public float Sin(float FactorFromZeroToOne)
        {
            if (FactorFromZeroToOne < 0f) FactorFromZeroToOne = 1000f + FactorFromZeroToOne;
            return SinTable[(int)((FactorFromZeroToOne % 1f) * 100)];
        }

        static public float Cos(float FactorFromZeroToOne)
        {
            if (FactorFromZeroToOne < 0f) FactorFromZeroToOne = 1000f + FactorFromZeroToOne;
            return CosTable[(int)((FactorFromZeroToOne % 1f) * 100)];
        }

        static public float Distance(float dx, float dy)
        {
            return SquareRoot(dx * dx + dy * dy);
        }

        static public float DistanceSquared(float Val1, float Val2)
        {
            return Val1 * Val1 + Val2 * Val2;
        }

        static private float[] GenerateSinTable()
        {
            float[] values = new float[100];
            float angleStep = TWOPI * 0.01f;
            for (int i = 0; i < 100; i++)
            {
                values[i] = (float)System.Math.Sin(i * angleStep);
            }
            return values;
        }

        static private float[] GenerateCosTable()
        {
            float[] values = new float[100];
            float angleStep = TWOPI * 0.01f;
            for (int i = 0; i < 100; i++)
            {
                values[i] = (float)System.Math.Cos(i * angleStep);
            }
            return values;
        }
    }

    class Colors
    {
        public static readonly string RadioMsg = "|cff3C9FC9";
        public static readonly string Doom = "|cffFC7500";
        public static readonly string Yellow = "|cffFCCA00";
        public static readonly string Green = "|cff87FC00";
        public static readonly string Red = "|cffFC0032";
        public static readonly string Teal = "|cff00FCEC";
    }
}
