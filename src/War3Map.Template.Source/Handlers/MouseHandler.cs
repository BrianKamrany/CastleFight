using static War3Api.Common;
using static War3Api.Blizzard;
using War3Map.Template.Common.Constants;
using System.Collections.Generic;

namespace War3Map.Template.Source
{
    class MouseHandler : TriggerCollection
    {

        public MouseHandler()
        {
            var trgDown = CreateTrigger();
            foreach (var p in PlayerInfo.Players)
            {
                TriggerRegisterPlayerEvent(trgDown, p.BlzPlayer, EVENT_PLAYER_MOUSE_DOWN);
            }
            TriggerAddAction(trgDown, PlayerMouseDown);
        }

        public void PlayerMouseDown()
        {
            var p = GetTriggerPlayer();
            PlayerInfo pInfo = PlayerInfo.FromBlzPlayer(p);
            float gameTime = General.GetGameTime();
            if (pInfo.AFK)
            {
                pInfo.AFK = false;
                if (pInfo.Active)
                {
                    General.MsgAll(pInfo.PlayerColor + pInfo.Name + "|r is no longer AFK.", 3f);
                    if (pInfo.BlzBuilder != null)
                    {
                        if (!Modes.noItems)
                            UnitRemoveAbility(pInfo.BlzBuilder, ID2.AbilitySharedBuilderBuySpellbook);
                        UnitRemoveAbility(pInfo.BlzBuilder, ID2.AbilitySharedBuilderBuyMercenary);
                    }
                    pInfo.UpdateAllyControl(false);
                    CustomMultiboard.Restore();
                }
            }
            pInfo.LastClickGameTime = gameTime;

            //Disabled due to WarCraft bug(can't control units anymore due to below trigger)
            //https://www.hiveworkshop.com/threads/map-suddenly-pausing-or-even-longer.52057/#post-486749
            /*bool rightClick = BlzGetTriggerPlayerMouseButton() == MOUSE_BUTTON_TYPE_RIGHT;
            if (rightClick)
            {
                var p = GetTriggerPlayer();
                int pid = GetPlayerId(p);
                PlayerInfo pInfo = PlayerInfo.Players[pid];
                group selectedUnits = GetUnitsSelectedAll(p);
                bool anyUnitReordered = false;
                ForGroupBJ(selectedUnits, () =>
                {
                    unit u = GetEnumUnit();
                    if (u != pInfo.BlzBuilder)
                    {
                        int id = GetUnitTypeId(u);
                        bool isControllable =  IsUnitType(u, UNIT_TYPE_STRUCTURE) || IsUnitType(u, UNIT_TYPE_PEON);
                        if (!isControllable)
                        {
                            anyUnitReordered = true;
                            IssuePointOrder(u, "attack", pInfo.TeamWest ? PlayerConstants.CastleEast.X : PlayerConstants.CastleWest.X, pInfo.TeamWest ? PlayerConstants.CastleEast.Y : PlayerConstants.CastleWest.Y);
                            Buff.CastOnTarget(u, ID.AbilityDisableAttack, abilityLevel: 2);
                        }
                    }
                });
                DestroyGroup(selectedUnits);
                if (anyUnitReordered)
                {
                    General.MsgPlayer(p, "You are not supposed to control your fighters. Whenever you try, they will be blocked from attacking for 3 seconds.");
                    ClearSelectionForPlayer(p);
                    if (pInfo.BlzBuilder != null)
                    {
                        SelectUnitForPlayerSingle(pInfo.BlzBuilder, p);
                    }
                }
            }*/
        }
    }
}
