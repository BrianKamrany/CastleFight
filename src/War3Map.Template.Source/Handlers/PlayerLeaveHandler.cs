using static War3Api.Common;

namespace War3Map.Template.Source
{
    class PlayerLeaveHandler : TriggerCollection
    {
        public PlayerLeaveHandler()
        {
            var trg = CreateTrigger();
            foreach (var p in PlayerInfo.Players)
            {
                TriggerRegisterPlayerEvent(trg, p.BlzPlayer, EVENT_PLAYER_LEAVE);
            }
            TriggerAddAction(trg, OnPlayerLeft);
        }

        public void OnPlayerLeft()
        {
            foreach (var p in PlayerInfo.Players)
            {
                if (p.BlzPlayer == GetTriggerPlayer())
                {
                    General.MsgAll("Player " + p.PlayerColor + p.Name + " |rleft the game! Allies have control over his builder.");
                    p.Active = false;
                    p.UpdateAllyControl(true);
                    if (p.BlzBuilder != null)
                    {
                        UnitAddAbility(p.BlzBuilder, ID2.AbilitySharedBuilderBuySpellbook);
                    }
                    break;
                }
            }
            PlayerInfo.UpdateNumActivePlayers();
            Board.Restore();
        }

    }
}
