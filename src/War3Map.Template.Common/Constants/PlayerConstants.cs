using System.Numerics;

namespace War3Map.Template.Common.Constants
{
    public static class PlayerConstants
    {
        public const int PlayerSlotCount = 6;
        public const int NeutralCasterPlayerId = 13;

        public static readonly Vector2 SpawnWest = new Vector2(-4545f, 0f);
        public static readonly Vector2 SpawnEast = new Vector2(4420f, 0f);
        public static readonly Vector2 CastleWest = new Vector2(-5000f, 0f);
        public static readonly Vector2 MercenaryCampWest = new Vector2(-5525f, 150f);
        public static readonly Vector2 MercenaryCampEast = new Vector2(5400f, 150f);
        //public static readonly Vector2 MercenaryCampWest = new Vector2(-5525f, -275f);
        //public static readonly Vector2 MercenaryCampEast = new Vector2(5400f, -275f);
        public static readonly Vector2 CastleEast = new Vector2(4900f, 0f);
        public static readonly Vector2 quartile25 = new Vector2(-3000f, 0f);
        public static readonly Vector2 quartile50 = new Vector2(0f, 0f);
        public static readonly Vector2 quartile75 = new Vector2(3000f, 0f);
        public static readonly float quartileVariability = 400f;
        //public static readonly Vector2 CastleEastBottom = new Vector2(4600f, -1000f);

        public const float FlagWestX = -215f;
        public const float FlagEastX = -150f;
        public const float FlagY = 3200f;
    }
}