using System;
using System.Collections.Generic;
using War3Map.Template.Common.Constants;
using static War3Api.Common;
using static War3Api.Blizzard;

namespace War3Map.Template.Source
{
    class Items
    {

        public Items()
        {
            var trgItemAq = CreateTrigger();
            TriggerRegisterAnyUnitEventBJ(trgItemAq, EVENT_PLAYER_UNIT_PICKUP_ITEM);
            TriggerAddAction(trgItemAq, OnItemAquired);
        }
        
        public void OnItemAquired()
        {
            item it = GetManipulatedItem();
            int itemID = GetItemTypeId(it);
            if (itemID == ID2.ItemCheese)
            {
                unit u = GetManipulatingUnit();
                player p = GetOwningPlayer(u);
                AdjustPlayerStateBJ(1, p, PLAYER_STATE_RESOURCE_FOOD_CAP);
                RemoveItem(it);
            }
            if (itemID == ID2.ItemDmg2x)
            {
                unit u = GetManipulatingUnit();
                UnitAddAbility(u, ID2.AbilityAuraDmg2x);
                General.InvokeDelayed(() =>
                {
                    UnitRemoveAbility(u, ID2.AbilityAuraDmg2x);
                }, 30f);
                RemoveItem(it);
            }
            if (itemID == ID2.ItemDmg3x)
            {
                unit u = GetManipulatingUnit();
                UnitAddAbility(u, ID2.AbilityAuraDmg3x);
                General.InvokeDelayed(() =>
                {
                    UnitRemoveAbility(u, ID2.AbilityAuraDmg3x);
                }, 30f);
                RemoveItem(it);
            }
            else if (itemID == ID2.ItemDmg4x)
            {
                unit u = GetManipulatingUnit();
                UnitAddAbility(u, ID2.AbilityAuraDmg4x);
                General.InvokeDelayed(() =>
                {
                    UnitRemoveAbility(u, ID2.AbilityAuraDmg4x);
                }, 30f);
                RemoveItem(it);
            }
            else if (itemID == ID2.ItemDmg6x)
            {
                unit u = GetManipulatingUnit();
                UnitAddAbility(u, ID2.AbilityAuraDmg6x);
                General.InvokeDelayed(() =>
                {
                    UnitRemoveAbility(u, ID2.AbilityAuraDmg6x);
                }, 30f);
                RemoveItem(it);
            }
            else if (itemID == ID4.ItemGold)
            {
                unit u = GetManipulatingUnit();
                player p = GetOwningPlayer(u);
                AdjustPlayerStateBJ(150, p, PLAYER_STATE_RESOURCE_GOLD);
                RemoveItem(it);
            }
            else if (itemID == ID2.ItemLightningOrb)
            {
                if (ID2.itemLightningOrbAcquired.Contains(it))
                    return;

                unit u = GetManipulatingUnit();
                UnitAddItemByIdSwapped(ID2.ItemCrystalBall, u);
                ID2.itemLightningOrbAcquired.Add(it);
            }
            else if (itemID == ID4.itemBlastStaff)
            {
                if (ID2.itemLightningOrbAcquired.Contains(it))
                    return;

                unit u = GetManipulatingUnit();
                player p = GetOwningPlayer(u);
                PlayerInfo pInfo = PlayerInfo.FromBlzPlayer(p);

                int goldCost;
                ID2.ItemToCost.TryGetValue(ID4.itemBlastStaff, out goldCost);
                pInfo.income += (float) goldCost / Structures.IncIncreaseGoldCostThreshold;
                ID2.itemLightningOrbAcquired.Add(it);
            }
        }

    }
}
