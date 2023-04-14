using System.Collections.Generic;
using static War3Api.Common;
using static War3Api.Blizzard;
using War3Map.Template.Common.Constants;

namespace War3Map.Template.Source
{
    /* Additional unit info for corpses, used e.g. for raise dead spell. Organic corpses are added by UnitInfo. Use GetCorpse() to get a valid one. */
    class CorpseInfo
    {
        static public List<CorpseInfo> CorpseInfos = new List<CorpseInfo>(100);
        static public readonly float ExpiryDuration = 25f;
        static public int LastExpiredIndex = 0; //Class variable for more efficient iteration. (We don't want to iterate the whole list every time we add a corpse.)

        public unit BlzUnit;
        public float DeathGameTime;

        public CorpseInfo(unit BlzUnit)
        {
            this.BlzUnit = BlzUnit;
            this.DeathGameTime = General.GetGameTime();
        }

        static public void OnUnitDeath(unit u)
        {
            if (u != null)
            {
                if (!IsUnitType(u, UNIT_TYPE_STRUCTURE) && !IsUnitType(u, UNIT_TYPE_MECHANICAL) && !IsUnitType(u, UNIT_TYPE_PEON) && !IsUnitType(u, UNIT_TYPE_FLYING) && !General.IsUnitSummonedOrDummy(u) && BlzGetUnitBooleanField(u, UNIT_BF_RAISABLE))
                {
                    if (CorpseInfos.Count == 0)
                    {
                        CorpseInfos.Add(new CorpseInfo(u));
                        return;
                    }

                    if (LastExpiredIndex >= CorpseInfos.Count)
                    {
                        LastExpiredIndex = 0;
                    }
                    float currentGameTime = General.GetGameTime();
                    while (currentGameTime - CorpseInfos[LastExpiredIndex].DeathGameTime < ExpiryDuration)
                    {
                        if (LastExpiredIndex < CorpseInfos.Count - 1)
                        {
                            LastExpiredIndex++;
                        }
                        else
                        {
                            LastExpiredIndex = 0;
                            CorpseInfos.Add(new CorpseInfo(u));
                            return;
                        }
                    }

                    if (CorpseInfos[LastExpiredIndex].BlzUnit != null)
                    {
                        if (!UnitAlive(CorpseInfos[LastExpiredIndex].BlzUnit))
                        {
                            RemoveUnit(CorpseInfos[LastExpiredIndex].BlzUnit);
                        }
                    }
                    CorpseInfos[LastExpiredIndex].BlzUnit = u;
                    CorpseInfos[LastExpiredIndex].DeathGameTime = General.GetGameTime();
                }
            }
        }

        static public void CleanupRound()
        {
            for (int i = CorpseInfos.Count - 1; i >= 0; i--)
            {
                RemoveUnit(CorpseInfos[i].BlzUnit);
            }
            CorpseInfos.Clear();
        }

        public float GetDeathDuration()
        {
            return General.GetGameTime() - DeathGameTime;
        }

        /*! Consider removing corpse after usage! */
        static public unit GetCorpse()
        {
            if (LastExpiredIndex >= CorpseInfos.Count)
            {
                LastExpiredIndex = 0;
            }
            float currentGameTime = General.GetGameTime();
            int iterations = 0;
            int maxIterations = CorpseInfos.Count;
            while ((currentGameTime - CorpseInfos[LastExpiredIndex].DeathGameTime >= ExpiryDuration || CorpseInfos[LastExpiredIndex].BlzUnit == null) && iterations < maxIterations)
            {
                iterations++;
                if (LastExpiredIndex < CorpseInfos.Count - 1)
                {
                    LastExpiredIndex++;
                }
                else
                {
                    LastExpiredIndex = 0;
                }
            }
            if (currentGameTime - CorpseInfos[LastExpiredIndex].DeathGameTime <= ExpiryDuration && CorpseInfos[LastExpiredIndex].BlzUnit != null)
            {
                unit u = CorpseInfos[LastExpiredIndex].BlzUnit;
                CorpseInfos[LastExpiredIndex].BlzUnit = null;
                return u;
            }
            return null;
        }
    }
}
