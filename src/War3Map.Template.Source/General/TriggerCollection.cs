using static War3Api.Common;
using System;
using System.Collections.Generic;
using System.Linq;

namespace War3Map.Template.Source
{

    class TriggerCollection
    {
        static Type[] autoinittypes = { typeof(ChatHandler), typeof(UnitLifetimeHandler), typeof(PlayerLeaveHandler), typeof(KeyHandler), typeof(MouseHandler), typeof(Round), typeof(Abilities), typeof(Sync), typeof(Items), typeof(Sacrifice), typeof(Rakanishu) };
        static public void InitializeAll()
        {
            foreach (var type in autoinittypes)
            {
                Activator.CreateInstance(type);
            }
        }
    }
}