using System.Numerics;

namespace War3Map.Template.Common.Constants
{
    public static class PlayerConstants
    {
        public const int PlayerSlotCount = 6;
        public const int NeutralCasterPlayerId = 13;

        public static readonly Vector2 SpawnWest = new Vector2(-4545f, 0f);
        public static readonly Vector2 SpawnEast = new Vector2(4420f, 0f);
        public static readonly Vector2 CastleWest = new Vector2(-5137f, 0f);
        public static readonly Vector2 CastleEast = new Vector2(5000f, 0f);

        public const float FlagWestX = -215f;
        public const float FlagEastX = -150f;
        public const float FlagY = 3200f;
    }
}