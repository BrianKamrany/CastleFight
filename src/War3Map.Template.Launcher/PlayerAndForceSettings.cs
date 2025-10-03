using System.Linq;
using System.Numerics;
using War3Map.Template.Common.Constants;
using War3Net.Build.Common;
using War3Net.Build.Extensions;
using War3Net.Build.Info;

namespace War3Map.Template.Launcher
{
    internal static class PlayerAndForceSettings
    {
        public static void ApplyToMapInfo(MapInfo mapInfo)
        {
            // Create players
            var team0Players = new PlayerData[PlayerConstants.PlayerSlotCount/2];
            for (var i = 0; i < team0Players.Length; i++)
            {
                var playerData = new PlayerData();
                playerData.Id = i;
                playerData.Name = $"Player {i+1}";
                playerData.Controller = PlayerController.User;
                playerData.Race = PlayerRace.Human;
                playerData.StartPosition = PlayerConstants.SpawnWest;
                playerData.Flags = PlayerFlags.FixedStartPosition;
                playerData.AllyLowPriorityFlags = new Bitmask32(0);
                playerData.AllyHighPriorityFlags = new Bitmask32(0);
                playerData.EnemyLowPriorityFlags = new Bitmask32(0);
                playerData.EnemyHighPriorityFlags = new Bitmask32(0);

                team0Players[i] = playerData;
            }

            var team1Players = new PlayerData[PlayerConstants.PlayerSlotCount/2];
            for (var i = 0; i < team1Players.Length; i++)
            {
                var playerData = new PlayerData();
                playerData.Id = team0Players.Length + i;
                playerData.Name = $"Player {team0Players.Length + i + 1}";
                playerData.Controller = PlayerController.User;
                playerData.Race = PlayerRace.Human;
                playerData.StartPosition = PlayerConstants.SpawnEast;
                playerData.Flags = PlayerFlags.FixedStartPosition;
                playerData.AllyLowPriorityFlags = new Bitmask32(0);
                playerData.AllyHighPriorityFlags = new Bitmask32(0);
                playerData.EnemyLowPriorityFlags = new Bitmask32(0);
                playerData.EnemyHighPriorityFlags = new Bitmask32(0);

                team1Players[i] = playerData;
            }

            // Add players to MapInfo
            mapInfo.Players.Clear();
            mapInfo.Players.AddRange(team0Players);
            mapInfo.Players.AddRange(team1Players);

            // Create teams
            var team0 = new ForceData()
            {
                Name = "WesternCastle",
                Flags = ForceFlags.Allied | ForceFlags.ShareVision
            };
            var team1 = new ForceData()
            {
                Name = "EasternCastle",
                Flags = ForceFlags.Allied | ForceFlags.ShareVision
            };

            // Add players to teams
            team0.SetPlayers(team0Players);
            team1.SetPlayers(team1Players);

            // Add teams to MapInfo
            mapInfo.Forces.Clear();
            mapInfo.Forces.AddRange(new[] { team0, team1 });

            // Update map flags
            mapInfo.MapFlags |= MapFlags.UseCustomForces | MapFlags.FixedPlayerSettingsForCustomForces;
        }
    }
}