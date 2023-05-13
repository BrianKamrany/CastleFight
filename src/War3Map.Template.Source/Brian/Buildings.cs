using static War3Api.Common;
using static War3Api.Blizzard;
using War3Map.Template.Common.Constants;
using System.Collections.Generic;
using System.Xml.Linq;
using System;

namespace War3Map.Template.Source
{
    class Building
    {
        public static readonly Building HauntedMine = new Building("Haunted Mine", "h01L", true, false, false, false);

        public string Name { get; private set; }
        /* Blizzard ID */
        public string cc { get; private set; }
        public bool buildable { get; private set; }
        /* Leads to a unit-producing legendary building. */
        public bool Starter { get; private set; }
        public bool Special { get; private set; }
        public bool Legendary { get; private set; }

        public Building(string name, string cc, bool buildable, bool starter, bool special, bool legendary)
        {
            Name = name;
            this.cc = cc;
            this.buildable = buildable;
            Starter = starter;
            Special = special;
            Legendary = legendary;
        }

        public int getBlizzardID()
        {
            return FourCC(cc);
        }
    }
}
