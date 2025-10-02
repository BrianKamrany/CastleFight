using System.Net.NetworkInformation;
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
                    General.MsgAll(p.PlayerColor + p.Name + " |r" + leaverRed(" has left the game!"));
                    General.MsgAll(p.PlayerColor + p.Name + " |r" + " has left the game!");
                    General.MsgAll(p.PlayerColor + p.Name + " |r" + " has left the game!");
                    p.Active = false;
                    p.UpdateAllyControl(true);
                    if (p.BlzBuilder != null)
                    {
                        if (!Modes.noItems)
                            UnitAddAbility(p.BlzBuilder, ID2.AbilitySharedBuilderBuySpellbook);
                        UnitAddAbility(p.BlzBuilder, ID2.AbilitySharedBuilderBuyMercenary);
                    }
                    break;
                }
            }
            PlayerInfo.UpdateNumActivePlayers();
            CustomMultiboard.Restore();
        }

        public string leaverRed(string text)
        {
            return "|cffC10000" + text + "|r";
        }

    }
}
