using System;
using System.Drawing;
using System.Linq;
using System.Numerics;
using War3Net.Build;
using War3Net.Build.Common;
using War3Net.Build.Environment;
using War3Net.Build.Extensions;
using War3Net.Build.Info;
using War3Net.Build.Providers;
using static War3Api.Common;

namespace War3Map.Template.Launcher
{
    internal static class Info
    {
        public const string MapName = "Castle_Fight_X";
        public const string MapNameSpaces = "Castle Fight X";
        public const string MapVersion = "v18.3";
        public const string ReleaseMonth = "October"; // January February March April May June July August September October November December
        public const string ReleaseYear = "2025";

        public static MapInfo GetMapInfo()
        {
            var mapInfo = GetInfo();

            PlayerAndForceSettings.ApplyToMapInfo(mapInfo);

            return mapInfo;
        }

        private static MapInfo GetInfo(
            uint mapWidth = 128,
            uint mapHeight = 64,
            Tileset tileset = Tileset.Ashenvale,
            GamePatch gamePatch = GamePatch.v2_0_3)
        {
            if (gamePatch < GamePatch.v1_31_0)
            {
                throw new NotSupportedException();
            }

            var info = new MapInfo(MapInfoFormatVersion.v33)
            {
            };

            info.MapVersion = 1;
            info.EditorVersion = EditorVersion.v6116;
            info.GameVersion = new Version(2, 0, 3, 0);

            info.MapName = "|cffFFD701" + MapName.Replace('_', ' ') + " " + MapVersion + "|r ";
            info.MapAuthor = "Brian Kamrany";
            string downloadDescription = "Download: https://www.kamrany.xyz/cf.html";
            string discordDescription = "Discord: Castle Fight Union\r\nhttps://discord.gg/3FHHHEE\r\n\r\nFor tournaments and balance discussions, join us in the discord!";
            //string discordDescription = "Discord: Castle Fight Union\r\nhttps://discord.gg/3FHHHEE\r\n\r\nFor tournaments and balance discussions, join us in the discord.\r\n\r\nTournament: 3v3 Ultimate Builders (May 27)";
            string description = "Released: " + ReleaseMonth + " " + ReleaseYear + "\r\n" + "https://www.kamrany.xyz/cf.html" + "\r\n\r\n" + "https://discord.gg/3FHHHEE";

            string loadingScreenDescription = "Released: " + ReleaseMonth + " " + ReleaseYear + "\r\n" + downloadDescription + "\r\n\r\n" + discordDescription;

            info.MapDescription = description;
            info.RecommendedPlayers = "3v3";

            /*const int DefaultLeftComplement = 6;
            const int DefaultRightComplement = 6;
            const int DefaultBottomComplement = 4;
            const int DefaultTopComplement = 8;
            const int DefaultHorizontalBoundsOffset = 4;
            const int DefaultVerticalBoundsOffset = 2;*/

            var horizontalOffset = (int)mapWidth / 2;
            var verticalOffset = (int)mapWidth / 2;

            var bottomLeft = new Vector2(-5632, -3328);
            var bottomRight = new Vector2(5504, -3328);
            var topLeft = new Vector2(-5632, 3328);
            var topRight = new Vector2(5504, 3328);
            info.CameraBounds = new Quadrilateral(bottomLeft, topRight, topLeft, bottomRight);
            /* camera scrolling */
            int left = 17;
            int right = 17;
            int bottom = 4;
            int top = 4;
            info.CameraBoundsComplements = new RectangleMargins(left, right, bottom, top);
            info.PlayableMapAreaWidth = 95;
            info.PlayableMapAreaHeight = 56;

            info.MapFlags
                = MapFlags.UseItemClassificationSystem
                | MapFlags.ShowWaterWavesOnRollingShores
                | MapFlags.ShowWaterWavesOnCliffShores
                | MapFlags.MaskedAreasArePartiallyVisible
                | MapFlags.HasMapPropertiesMenuBeenOpened;

            info.Tileset = tileset;

            int worldMapLoadingScreen = 99;
            info.LoadingScreenBackgroundNumber = worldMapLoadingScreen;

            info.LoadingScreenText = "\r\n\r\n\r\n\r\n\r\n" + "\r\n\r\n\r\n\r\n\r\n" + loadingScreenDescription;

            info.GameDataSet = GameDataSet.Unset;

            info.FogStyle = FogStyle.Linear;
            info.FogStartZ = 10000f;
            info.FogEndZ = 11000f;
            info.FogDensity = 0.5f;
            //info.FogColor = Color.Black;

            info.GlobalWeather = WeatherType.None;
            info.SoundEnvironment = string.Empty;
            info.LightEnvironment = 0;
            info.WaterTintingColor = Color.White;

            info.ScriptLanguage = ScriptLanguage.Lua;
            info.SupportedModes = SupportedModes.SD /*| SupportedModes.HD*/;
            info.GameDataVersion = GameDataVersion.TFT;

            var player0 = new PlayerData
            {
                Id = 0,
                Controller = PlayerController.User,
                Race = PlayerRace.Human,
                Flags = 0,
                Name = "Player 1",
                StartPosition = new Vector2(0f, 0f),
                AllyLowPriorityFlags = new Bitmask32(0),
                AllyHighPriorityFlags = new Bitmask32(0),
                EnemyLowPriorityFlags = new Bitmask32(0),
                EnemyHighPriorityFlags = new Bitmask32(0),
            };
            info.Players.Add(player0);

            var team0 = new ForceData
            {
                Flags = 0,
                Players = new Bitmask32(0),
                Name = "Team 1",
            };
            info.Forces.Add(team0);

            return info;
        }

        public static MapEnvironment GetMapEnvironment(
            MapInfo mapInfo,
            TerrainType? initialTile = null,
            int initialCliffLevel = 2)
        {
            if (mapInfo is null)
            {
                throw new ArgumentNullException(nameof(mapInfo));
            }

            var tileset = mapInfo.Tileset;
            if (!initialTile.HasValue)
            {
                initialTile = TerrainTypeProvider.GetDefaultTerrainType(tileset);
            }

            var environment = new MapEnvironment(MapEnvironmentFormatVersion.v11)
            {
                Tileset = tileset,
                TerrainTypes = TerrainTypeProvider.GetTerrainTypes(tileset).ToList(),
                CliffTypes = TerrainTypeProvider.GetCliffTypes(tileset).ToList(),
                Width = 128,
                Height = 64,
                //Left = (TerrainTile.TileWidth * mapWidth) / -2f,
                //Bottom = (TerrainTile.TileHeight * mapHeight) / -2f,
            };

            /*var initialTileTexture = environment.TerrainTypes.IndexOf(initialTile.Value);

            var edgeLeft = mapInfo.CameraBoundsComplements.Left;
            var edgeRight = mapWidth - mapInfo.CameraBoundsComplements.Right;
            var edgeBottom = mapInfo.CameraBoundsComplements.Bottom;
            var edgeTop = mapHeight - mapInfo.CameraBoundsComplements.Top;
            for (nint y = 0; y <= mapHeight; y++)
            {
                for (nint x = 0; x <= mapWidth; x++)
                {
                    var tile = new TerrainTile();

                    tile.CliffLevel = initialCliffLevel;
                    tile.CliffTexture = 15;
                    tile.CliffVariation = 1;

                    tile.Height = 0;
                    tile.IsBlighted = false;
                    tile.IsBoundary = false;
                    tile.IsEdgeTile = x != mapWidth && y != mapHeight && (x < edgeLeft || x >= edgeRight || y < edgeBottom || y >= edgeTop);
                    tile.IsRamp = false;
                    tile.IsWater = false;
                    tile.Texture = initialTileTexture;
                    tile.Variation = 0;
                    tile.WaterHeight = 0;

                    environment.TerrainTiles.Add(tile);
                }
            }*/

            return environment;
        }
    }
}