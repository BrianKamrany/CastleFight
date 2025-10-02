using static War3Api.Common;
using System.Collections.Generic;

namespace War3Map.Template.Source
{
    static class ID
    {
        static public readonly int[] Builders = { FourCC("h00O"), FourCC("h051"), FourCC("h00P"), FourCC("h00C"), FourCC("h06P"), FourCC("h00E"), FourCC("h01A"), FourCC("h089"), FourCC("h017"), FourCC("h018"), FourCC("h019"), FourCC("u006"), FourCC("h075") };
        static public readonly string[] BuildersNames = { "Chaos", "Elemental", "High Elven", "Human", "Mechanical", "Naga", "Nature", "Night Elf", "Northern", "Undead", "Orc", "Corrupted", "Ultimate" };
        static public readonly int SelectorRaceBan = FourCC("h09W");
        static public readonly int SelectorRace = FourCC("h033");
        static public readonly int Castle = FourCC("hcas");
        static public readonly int CastleNI = FourCC("h05Z");
        static public readonly int MercenaryCamp = FourCC("n02P");
        static public List<unit> addBackDivineStrikes_temp;

        static public readonly int[][] StructuresBase = {
            new int[] { FourCC("h01I"), FourCC("h01D"), FourCC("h01C"), FourCC("h025"), FourCC("h009"), FourCC("h007"), FourCC("h01M"), FourCC("h01F"), FourCC("h05I"), FourCC("h01E") },
            new int[] { FourCC("h04C"), FourCC("h03Y"), FourCC("h045"), FourCC("h042"), FourCC("h040"), FourCC("h062"), FourCC("h060"), FourCC("h06F"), FourCC("h061"), FourCC("h063") },
            new int[] { FourCC("h08X"), FourCC("h00T"), FourCC("h00V"), FourCC("h06Y"), FourCC("h070"), FourCC("h09X"), FourCC("h00Z"), FourCC("h005"), FourCC("h014"), FourCC("h059") },
            new int[] { FourCC("h000"), FourCC("h003"), FourCC("h004"), FourCC("h015"), FourCC("h037"), FourCC("h00K"), FourCC("h010"), FourCC("h001"), FourCC("h006"), FourCC("h05G") },
            new int[] { FourCC("h05J"), FourCC("h05X"), FourCC("h05M"), FourCC("h05T"), FourCC("h05V"), FourCC("h05U"), FourCC("h09T"), FourCC("h069"), FourCC("h05L"), FourCC("h06J") },
            new int[] { FourCC("h020"), FourCC("h00J"), FourCC("h01Y"), FourCC("h00F"), FourCC("h01B"), FourCC("h01Z"), FourCC("h00I"), FourCC("h00M"), FourCC("h00G"), FourCC("h00N") },
            new int[] { FourCC("h002"), FourCC("h00Y"), FourCC("h013"), FourCC("h023"), FourCC("h027"), FourCC("h028"), FourCC("h02C"), FourCC("h02A"), FourCC("n02D"), FourCC("h02D") },
            new int[] { FourCC("h00S"), FourCC("h088"), FourCC("h07M"), FourCC("h07O"), FourCC("h00B"), FourCC("h011"), FourCC("h08P"), FourCC("h07H"), FourCC("h073"), FourCC("h07I") },
            new int[] { FourCC("h049"), FourCC("h03U"), FourCC("h03K"), FourCC("h03T"), FourCC("h03I"), FourCC("h03S"), FourCC("h048"), FourCC("h047"), FourCC("h03Q"), FourCC("h03O") },
            new int[] { FourCC("h01R"), FourCC("h01K"), FourCC("h01N"), FourCC("h01L"), FourCC("h01T"), FourCC("h01S"), FourCC("h00A"), FourCC("h01P"), FourCC("h01O"), FourCC("h01Q") },
            new int[] { FourCC("h029"), FourCC("h02B"), FourCC("h05E"), FourCC("h02P"), FourCC("h02K"), FourCC("h02I"), FourCC("h02N"), FourCC("h02R"), FourCC("o000"), FourCC("h02O") },
            new int[] { FourCC("h04V"), FourCC("h04L"), FourCC("h04O"), FourCC("h04S"), FourCC("h04Q"), FourCC("h04U"), FourCC("h04K"), FourCC("h04R"), FourCC("n01J"), FourCC("h04T") }
        };

        public static HashSet<string> ultimateBuilderUniqueBuildings = new HashSet<string>();

        public static string[][] BuildingsForUltimateBuilder = {
            new string[] { "h01I", "h01D", "h01C", "h025", "h009", "h007", "h01F",   null, "h05I", "h01M" },
            new string[] { "h04C", "h03Y", "h045", "h042", "h040",   null, "h060", "h06F", "h061",   null },
            new string[] { "h08X", "h00T", "h00V", "h06Y", "h070", "h09X", "h00Z", "h005", "h014", "h059" },
            new string[] { "h000", "h003", "h004", "h015", "h037", "h00K", "h010",   null, "h006", "h05G" },
            new string[] { "h05J", "h05X", "h05M", "h05T", "h05V", "h05U", "h09T", "h06J", "h05L",   null },
            new string[] { "h020", "h00J", "h01Y", "h00F", "h01B", "h01Z", "h00I", "h00M", "h00G", "h00N" },
            new string[] { "h002", "h00Y", "h013", "h023", "h027", "h028", "h02C", "h02A", "n02D", "h02D" },
            new string[] { "h00S", "h088", "h07M", "h07O", "h00B", "h011", "h08P", "h07H", "h073", "h07I" },
            new string[] { "h049", "h03U", "h03K", "h03T", "h03I", "h03S",   null, "h047", "h03Q", "h03O" },
            new string[] { "h01R", "h01K", "h01N", "h01L", "h01T", "h01S", "h00A", "h01P", "h01O", "h01Q" },
            new string[] { "h029", "h02B", "h05E", "h02P", "h02K", "h02I", "h02N", "h02R", "o000", "h02O" },
            new string[] { "h04V", "h04L", "h04O", "h04S", "h04Q", "h04U", "h04K", "h04R", "n01J", "h04T" }
        };

        public static string[][] StartersForUltimateBuilder = {
            new string[] { "h00S", "h04V" },
            new string[] { "h00J", "h03U", "h01K" },
            new string[] { "h045", "h013", "h05E" },
            new string[] { "h025", "h08X" },
            new string[] { "h037", "h05V" },
            new string[] { "h09X", "h05U" },
        };
        static public readonly int[] StructuresArtillery = { FourCC("h01E"), FourCC("h001"), FourCC("h048") };
        static public readonly int TreasureBox = FourCC("h008");

        static public readonly int CastDummy = FourCC("u00G");
        static public readonly int AutocastTargetDummy = FourCC("u00H");
        static public readonly int CastTargetDummy = FourCC("u00J");

        static public readonly int energyTower = FourCC("h05L");
        static public readonly int energyTowerChainLightning = FourCC("A0IK");
        static public readonly int Warlock = FourCC("n005");
        static public readonly int Paladin = FourCC("h03C");
        static public readonly int HolyWarrior = FourCC("h074");
        static public readonly int Gjallarhorn = FourCC("h010");
        static public readonly int Artillery = FourCC("h001");
        static public readonly int AbilityPrayerDummy1 = FourCC("A0I1");
        static public readonly int AbilityPrayerDummy2 = FourCC("A0I2");
        static public readonly int AbilityPrayerDummy3Resurect = FourCC("A0I4");
        static public readonly int AbilityRessurection = FourCC("A03H");
        static public readonly int AbilityWarlockBrillianceAura = FourCC("A00F");
        static public readonly int AbilityWarlockParasite = FourCC("A00K");
        static public readonly int AbilityGjallarhornBloodlust = FourCC("A016");
        static public readonly int lordBurizaHarpoonist = FourCC("n02O");
        static public readonly int TrollTrapper = FourCC("n01O");
        static public readonly int TrollTrapperUlti = FourCC("n02G");
        static public readonly int AbilityEnsnare = FourCC("A06H");
        static public readonly int AbilityEnsnareLordBuriza = FourCC("A0IH");
        static public readonly int AbilityBerserk = FourCC("A02I");
        static public readonly int CeremonialTotem = FourCC("h02R");
        static public readonly int SerpentRock = FourCC("h02N");
        static public readonly int StasisTotem = FourCC("h02O");
        static public readonly int AbilityCeremonialBuffDmg = FourCC("A03A");
        static public readonly int AbilityCeremonialBuffSpd = FourCC("A03B");
        static public readonly int AbilityCeremonialBuffArm = FourCC("A08L");
        static public readonly int AbilityCeremonialBuffLife = FourCC("A03D");
        static public readonly int AbilityCeremonialBuff1Demolish = FourCC("A08R");
        static public readonly int footman = FourCC("hfoo");
        static public readonly int defender = FourCC("h03A");
        static public readonly int AbilityCeremonialBuff2Crit = FourCC("A05I");
        static public readonly int AbilityCeremonialBuff3Evasion = FourCC("A08M");
        static public readonly int AbilityCeremonialBuffDummy1Demolish = FourCC("A06X");
        static public readonly int AbilityCeremonialBuffDummy2Crit = FourCC("A06W");
        static public readonly int AbilityCeremonialBuffDummy3Evasion = FourCC("A06Y");
        static public readonly int AbilitySerpentPoison = FourCC("A030");
        static public readonly int StasisWard = FourCC("o00H");
        static public readonly int BloodFiendBase = FourCC("n00L");
        static public readonly int[] BloodFiendVariantsWeighted = { FourCC("n00M"), FourCC("n00R"), FourCC("n00R"), FourCC("n00N"), FourCC("n00N"), FourCC("n00N"), FourCC("n00Q"), FourCC("n00Q"), FourCC("n00Q"), FourCC("n00O"), FourCC("n00O"), FourCC("n00O"), FourCC("n00P"), FourCC("n00P"), FourCC("n00P") };
        static public readonly int[] BloodFiendAbilities = { FourCC("A0A9"), FourCC("A07D"), FourCC("A05Y"), FourCC("A073"), FourCC("A014"), FourCC("A01O"), FourCC("A09I"), FourCC("A010") };
        static public readonly int ChaosChampion = FourCC("n00Z");
        static public readonly int ChaosChampionRoar = FourCC("A03R");
        static public readonly int TowerRuin = FourCC("h05I");
        static public readonly int AbilityBanish = FourCC("A0BL");
        static public readonly int AbilityHex = FourCC("A018");
        static public readonly int AbilityStormBolt = FourCC("A06S");
        static public readonly int AbilityItem400HP = FourCC("A06T");
        static public readonly int AbilityItem25DMG = FourCC("A06U");
        static public readonly int Volcano = FourCC("h01F");
        static public readonly int AbilityFlameStrike = FourCC("A01I");
        static public readonly int Eraser1 = FourCC("h01M");
        static public readonly int Eraser2 = FourCC("h01W");
        static public readonly int Eraser3 = FourCC("h01X");
        static public readonly int ShrineOfDestruction = FourCC("h01E");
        static public readonly int ShrineOfDestructionAttackDummy = FourCC("h06C");
        static public readonly int HeroicShrine = FourCC("h05G");
        static public readonly int[] UnitsDoubleSpawn = { FourCC("n00U"), FourCC("n01W"), FourCC("n01N"), FourCC("n00I"), FourCC("n00K"), FourCC("n003"), FourCC("n00J") };
        static public readonly int AbilityBroodMotherInfest = FourCC("A0AV");
        static public readonly int AbilityBroodMotherWeb = FourCC("A0AS");
        static public readonly int AbilityFurbolgRejuvenation1 = FourCC("A0C0");
        static public readonly int AbilityFurbolgRejuvenation2 = FourCC("A0C1");
        static public readonly int AbilityFurbolgRejuvenationDummy1 = FourCC("A0AW");
        static public readonly int AbilityFurbolgRejuvenationDummy2 = FourCC("A0AX");
        static public readonly int AbilitySummonTreants = FourCC("A0BU");
        static public readonly int AbilitySummonTreantsAncient = FourCC("A0G9");
        static public readonly int dryad = FourCC("e006");
        static public readonly int Keeper = FourCC("e009");
        static public readonly int lunaticGoblin = FourCC("n01V");
        static public readonly int AncientKeeper = FourCC("e00C");
        static public readonly int Bear1 = FourCC("n029");
        static public readonly int Bear2 = FourCC("n02B");
        static public readonly int AbilityBearMoveSpeed = FourCC("A0G7");
        static public readonly int AbilityBearSleepDummy = FourCC("A0G5");
        static public readonly int AbilityBearHealDummy = FourCC("A0G6");
        static public readonly int BuffBearSleep = FourCC("B02L");
        static public readonly int AbilityBearHowl = FourCC("A0G8");
        static public readonly int AbilityBearBerserk1 = FourCC("A0G3");
        static public readonly int AbilityBearBerserk2 = FourCC("A0G4");
        static public readonly int GiantsTree = FourCC("B00Q");
        static public readonly int Giant = FourCC("e00F");
        static public readonly int Heal1 = FourCC("A004");
        static public readonly int Heal2 = FourCC("A0C1");
        static public readonly int Heal3 = FourCC("A0C0");
        static public readonly int Heal4 = FourCC("A0BT");
        static public readonly int Heal5 = FourCC("A0CG");
        static public readonly int Heal6 = FourCC("A0A7");
        static public readonly int Heal7 = FourCC("A00X");
        static public readonly int AncientGuardian = FourCC("h02C");
        static public readonly int AncientGale = FourCC("h02A");
        static public readonly int AbilityTornado = FourCC("A0GD");
        static public readonly int AncientWonders = FourCC("h02D");
        static public readonly int AncientWondersWisp = FourCC("h06B");
        static public readonly float[] WispSpawnLocationsX = { -1977f, -381f, 3650f, -4760f, 860f, 3550f };
        static public readonly float[] WispSpawnLocationsY = { 3232f, 3170f, 3050f, -3070f, -1200f, -3050f };
        static public readonly int GreaterWindElemental = FourCC("o00E");
        static public readonly int AbilityKaboomWind = FourCC("A0EN");
        static public readonly int GreaterWaterElemental = FourCC("h02Y");
        static public readonly int waterElemental = FourCC("h02X");
        static public readonly int AbilityWaterIllusions = FourCC("A0CU");
        static public readonly int ElementalTower = FourCC("h061");
        static public readonly int AbilityElementalFrostNova = FourCC("A0GA");
        static public readonly int AbilityElementalChainLightning = FourCC("A0GB");
        static public readonly int AbilityLightningEleStun = FourCC("A0D5");
        static public readonly int GreaterLightningEle = FourCC("h03R");
        static public readonly int LesserLightningEle = FourCC("h03P");
        static public readonly int BuffIncinerate = FourCC("BNic");
        static public readonly int ManaGenerator = FourCC("h062");
        static public readonly int ObeliskOfElements = FourCC("h060");
        static public readonly int AbilityManaGeneratorDummy = FourCC("A0EK");
        static public readonly int AbilityObeliskElements1 = FourCC("A0D6"); //rock shield
        static public readonly int AbilityObeliskElements2 = FourCC("A0H1"); //forge: acid bomb
        static public readonly int AbilityObeliskElements3 = FourCC("A0D7"); //haste
        static public readonly int AbilityObeliskElementsDummy1 = FourCC("A0GE"); //rock shield
        static public readonly int AbilityObeliskElementsDummy2 = FourCC("A0GF"); //forge
        static public readonly int AbilityRangeCheck = FourCC("A0HA");
        static public readonly int BooksConjurationMeteor = FourCC("h06E"); //not used
        static public readonly int BooksConjurationRain = FourCC("h06F");
        static public readonly int AbilityMeteorShower = FourCC("A0D0"); //not used
        static public readonly int AbilityBlizzard = FourCC("A0D1");
        static public readonly int AbilityMonsoon = FourCC("A0E3");
        static public readonly int Linker = FourCC("h063");
        static public readonly int AbilityBuilderBlink = FourCC("A001");
        static public readonly int AbilityBuilderDivineStrike = FourCC("A005");
        static public readonly int ShrineOfJustice = FourCC("h059");
        static public readonly int CityOfMagic = FourCC("h00Z");
        static public readonly int Sorceress = FourCC("h07B");
        static public readonly int Wizard = FourCC("h00W");
        static public readonly int AbilitySorcHealingWave = FourCC("A0A8");
        static public readonly int AbilityWizardHealingWave = FourCC("A00Y");
        static public readonly int Dragonhawk = FourCC("n01Y");
        static public readonly int AbilitySolarStrike = FourCC("A08U");
        static public readonly int MineLayer = FourCC("h06U");
        static public readonly int LandMine = FourCC("n025");
        static public readonly int Flamegunner = FourCC("z003");
        static public readonly int AbilityAstralGrenade = FourCC("A09E");
        static public readonly int ShieldBlue = FourCC("h06J");
        static public readonly int ShieldRed = FourCC("h05R");
        static public readonly int AbilityEnergyShield = FourCC("A0GG");
        static public readonly int BuffEnergyShield = FourCC("B01H");
        static public readonly int BuffPowerPlant = FourCC("B01K");
        static public readonly int AbilityPPItemHP = FourCC("A03L");
        static public readonly int AbilityPPItem2Armor = FourCC("A09Q");
        static public readonly int AbilityPP20PercDmg = FourCC("A09R");
        static public readonly int Goliath = FourCC("n02J");
        static public readonly int AbilityGoliathIgnite = FourCC("A0GJ");
        static public readonly int BuffGoliathIgnite = FourCC("B02J");
        static public readonly int NagaSiren = FourCC("n00S");
        static public readonly int AbilityNagaSirenPurge = FourCC("A02T");
        static public readonly int NagaOracle = FourCC("h00M");
        static public readonly int NagaPyramid = FourCC("h00I");
        static public readonly int AbilitySummonLobsters = FourCC("A02S");
        static public readonly int AbilityPyramidSlam = FourCC("A00B");
        static public readonly int TidalGuardian = FourCC("h00N");
        static public readonly int AbilityCrushingWave = FourCC("A00P");
        static public readonly int LegendaryAbility = FourCC("A06V");
        static public readonly int ObeliskOfWilderness = FourCC("h07H");
        static public readonly int AbilityObeliskOfWildernessResist = FourCC("A08C");
        static public readonly int AbilityObeliskOfWildernessSkin = FourCC("A08D");
        static public readonly int AbilityObeliskOfWildernessBuff = FourCC("A08F");
        static public readonly int BuffObeliskOfWilderness = FourCC("B017");
        static public readonly int SilverGlade = FourCC("h08P");
        static public readonly int AbilitySilverGlade = FourCC("A08A");
        static public readonly int StarfallObelisk = FourCC("h07I");
        static public readonly int AbilityStarfall = FourCC("A07T");
        static public readonly int Druid1 = FourCC("e007");
        static public readonly int Druid2 = FourCC("e00J");
        static public readonly int AbilityEntanglingRoots1 = FourCC("A07A");
        static public readonly int AbilityEntanglingRoots2 = FourCC("A07Q");
        static public readonly int AvengingSpirit1 = FourCC("e00B");
        static public readonly int avatarofVengeance = FourCC("e00A");
        static public readonly int Assassin1 = FourCC("n01Z");
        static public readonly int Assassin2 = FourCC("n020");

        static public readonly int AbilityLocust = FourCC("Aloc");
        static public readonly int AbilityRallypoint = FourCC("ARal");
        static public readonly int AbilityAttack = FourCC("Aatk");
        static public readonly int AbilityDisableAttack = FourCC("A0FZ");
        static public readonly int AbilityShadowsight = FourCC("A0G0");
        static public readonly int BuffShadowsight = FourCC("Bshs");
        static public readonly int OrderShadowsight = 852570;

        static public readonly int OrderStop = OrderId("stop");
        static public readonly int OrderAttack = OrderId("attack");
        static public readonly int OrderMove = OrderId("move");
        static public readonly int OrderSmart = OrderId("smart");
        static public readonly int OrderRally = OrderId("setrally");

        static public readonly Dictionary<int, int> StructureTrainUnit = new Dictionary<int, int>() {
            {FourCC("h07E"), FourCC("n02Q")},
            {FourCC("n02C"), FourCC("n00T")},
            {FourCC("h02U"), FourCC("o004")},
            {FourCC("h05J"), FourCC("h06Q")},
            {FourCC("h046"), FourCC("h030")},
            {FourCC("h045"), FourCC("h02Z")},
            {FourCC("h01C"), FourCC("n008")},
            {FourCC("h03E"), FourCC("e004")},
            {FourCC("h04V"), FourCC("n01I")},
            {FourCC("h01J"), FourCC("e00C")},
            {FourCC("h013"), FourCC("e006")},
            {FourCC("h024"), FourCC("n02B")},
            {FourCC("h01H"), FourCC("e009")},
            {FourCC("h023"), FourCC("n029")},
            {FourCC("h08X"), FourCC("n022")},
            {FourCC("h08Y"), FourCC("n023")},
            {FourCC("h09P"), FourCC("z003")},
            {FourCC("h09I"), FourCC("h099")},
            {FourCC("h03I"), FourCC("n010")},
            {FourCC("h000"), FourCC("hfoo")},
            {FourCC("h00V"), FourCC("h00U")},
            {FourCC("h09L"), FourCC("h06R")},
            {FourCC("h01D"), FourCC("n009")},
            {FourCC("h037"), FourCC("h03B")},
            {FourCC("h038"), FourCC("h03C")},
            {FourCC("h09Y"), FourCC("n027")},
            {FourCC("h04W"), FourCC("n01H")},
            {FourCC("h01N"), FourCC("h01U")},
            {FourCC("h03S"), FourCC("n014")},
            {FourCC("h036"), FourCC("o006")},
            {FourCC("h03M"), FourCC("u007")},
            {FourCC("h05M"), FourCC("n01V")},
            {FourCC("h007"), FourCC("n000")},
            {FourCC("h04U"), FourCC("h04I")},
            {FourCC("h01S"), FourCC("u000")},
            {FourCC("h009"), FourCC("n001")},
            {FourCC("h06Y"), FourCC("n01Y")},
            {FourCC("h027"), FourCC("n02A")},
            {FourCC("h071"), FourCC("e00G")},
            {FourCC("h02P"), FourCC("o009")},
            {FourCC("h04S"), FourCC("n01G")},
            {FourCC("h07F"), FourCC("n02R")},
            {FourCC("h029"), FourCC("o002")},
            {FourCC("h06D"), FourCC("n02G")},
            {FourCC("h025"), FourCC("n00L")},
            {FourCC("h00B"), FourCC("e000")},
            {FourCC("h043"), FourCC("n013")},
            {FourCC("h012"), FourCC("n028")},
            {FourCC("h00Y"), FourCC("n026")},
            {FourCC("h03W"), FourCC("n016")},
            {FourCC("h03Y"), FourCC("h02X")},
            {FourCC("h05V"), FourCC("n01X")},
            {FourCC("h054"), FourCC("h05H")},
            {FourCC("h03G"), FourCC("n00Z")},
            {FourCC("h026"), FourCC("z000")},
            {FourCC("h041"), FourCC("h03N")},
            {FourCC("h015"), FourCC("h016")},
            {FourCC("h07L"), FourCC("n020")},
            {FourCC("h05T"), FourCC("z002")},
            {FourCC("h05D"), FourCC("h0A2")},
            {FourCC("h00T"), FourCC("n006")},
            {FourCC("h03F"), FourCC("n00Y")},
            {FourCC("h01L"), FourCC("u001")},
            {FourCC("h09B"), FourCC("h06S")},
            {FourCC("h04Q"), FourCC("n01F")},
            {FourCC("h04P"), FourCC("n01E")},
            {FourCC("h055"), FourCC("u00D")},
            {FourCC("h070"), FourCC("e005")},
            {FourCC("h00K"), FourCC("n005")},
            {FourCC("h072"), FourCC("h074")},
            {FourCC("h07M"), FourCC("n01Z")},
            {FourCC("h00S"), FourCC("e001")},
            {FourCC("h03T"), FourCC("n012")},
            {FourCC("h03K"), FourCC("n015")},
            {FourCC("h03J"), FourCC("o00A")},
            {FourCC("h04F"), FourCC("n018")},
            {FourCC("h03U"), FourCC("n011")},
            {FourCC("h07J"), FourCC("n02T")},
            {FourCC("h06I"), FourCC("o00F")},
            {FourCC("h02K"), FourCC("o007")},
            {FourCC("h05F"), FourCC("n01P")},
            {FourCC("h01I"), FourCC("n00A")},
            {FourCC("h05U"), FourCC("n01T")},
            {FourCC("h0A1"), FourCC("h05C")},
            {FourCC("h09J"), FourCC("h06U")},
            {FourCC("h06L"), FourCC("n02I")},
            {FourCC("h028"), FourCC("e00F")},
            {FourCC("h04C"), FourCC("o00D")},
            {FourCC("h07D"), FourCC("e00J")},
            {FourCC("h088"), FourCC("e007")},
            {FourCC("h020"), FourCC("n00I")},
            {FourCC("h022"), FourCC("n00K")},
            {FourCC("h00H"), FourCC("n003")},
            {FourCC("h021"), FourCC("n00J")},
            {FourCC("h01Z"), FourCC("n00S")},
            {FourCC("h04O"), FourCC("n01D")},
            {FourCC("h011"), FourCC("e002")},
            {FourCC("h035"), FourCC("o008")},
            {FourCC("h02I"), FourCC("o001")},
            {FourCC("h042"), FourCC("h03P")},
            {FourCC("h044"), FourCC("h03R")},
            {FourCC("h07O"), FourCC("e00B")},
            {FourCC("h04N"), FourCC("n01A")},
            {FourCC("h097"), FourCC("n024")},
            {FourCC("h06Z"), FourCC("n02J")},
            {FourCC("h03D"), FourCC("e003")},
            {FourCC("h01B"), FourCC("n007")},
            {FourCC("h040"), FourCC("h034")},
            {FourCC("h09H"), FourCC("h098")},
            {FourCC("h01R"), FourCC("n00B")},
            {FourCC("h032"), FourCC("n00X")},
            {FourCC("h09X"), FourCC("h07B")},
            {FourCC("h07N"), FourCC("e00A")},
            {FourCC("h06O"), FourCC("e00E")},
            {FourCC("h04M"), FourCC("n01B")},
            {FourCC("h02B"), FourCC("o003")},
            {FourCC("h01T"), FourCC("n00E")},
            {FourCC("h003"), FourCC("hrif")},
            {FourCC("h049"), FourCC("n017")},
            {FourCC("h069"), FourCC("n01U")},
            {FourCC("h00F"), FourCC("n002")},
            {FourCC("h03Z"), FourCC("h02Y")},
            {FourCC("h092"), FourCC("o00B")},
            {FourCC("h002"), FourCC("n00U")},
            {FourCC("h00R"), FourCC("n01W")},
            {FourCC("h00Q"), FourCC("n01N")},
            {FourCC("h039"), FourCC("h03A")},
            {FourCC("h031"), FourCC("o005")},
            {FourCC("h00J"), FourCC("n004")},
            {FourCC("h07G"), FourCC("n02S")},
            {FourCC("h04Z"), FourCC("n01K")},
            {FourCC("h05X"), FourCC("h06T")},
            {FourCC("h01K"), FourCC("u005")},
            {FourCC("h04B"), FourCC("u009")},
            {FourCC("h01Y"), FourCC("n00H")},
            {FourCC("h04E"), FourCC("h03V")},
            {FourCC("h00X"), FourCC("h00W")},
            {FourCC("h04A"), FourCC("o00C")},
            {FourCC("h05E"), FourCC("n01O")},
            {FourCC("h02H"), FourCC("n00V")},
            {FourCC("h04L"), FourCC("n019")},
            {FourCC("h03X"), FourCC("h02W")},
            {FourCC("h004"), FourCC("hmtm")},
            {FourCC("h04D"), FourCC("o00E")},
            {FourCC("h079"), FourCC("u00M")},
            {FourCC("h07A"), FourCC("z004")}
        };

        static public readonly Dictionary<int, int> AbilityToBuffId = new Dictionary<int, int>()
        {
            { AbilityCeremonialBuff1Demolish, FourCC("B00Y") },
            { AbilityCeremonialBuff2Crit, FourCC("B00Z") },
            { AbilityCeremonialBuff3Evasion, FourCC("B010") },
            { AbilityObeliskElements1, FourCC("B02C") },
            { AbilityObeliskElements2, FourCC("B02A") },
            { AbilityObeliskElements3, FourCC("B02B") },
            { AbilityEnergyShield, BuffEnergyShield },
            { AbilityGoliathIgnite, BuffGoliathIgnite },
            { BuffObeliskOfWilderness, BuffObeliskOfWilderness },
            { ID2.AbilityCFC1UnholyFury, ID2.BuffCFC1UnholyFury },
            { ID2.AbilityMassConfusionDummy, ID2.BuffMassConfusion },
            { AbilitySerpentPoison, FourCC("B00C") }
        };
    }

    static class ID2
    {
        static public readonly int Mutation = FourCC("n01S");
        static public readonly int Lobster = FourCC("n00W");
        static public readonly int Treant1 = FourCC("e00D");
        static public readonly int Treant2 = FourCC("e00H");
        static public readonly int GiantSpider = FourCC("n01N");
        static public readonly int ForestSpider = FourCC("n00T");
        //static public readonly int wyvern = FourCC("o009");
        static public readonly int Mushroom = FourCC("h047");
        static public readonly int AbilityMushroomIceShot = FourCC("A0AK");
        static public readonly int FrostLauncher1 = FourCC("h048");
        static public readonly int FrostLauncher2 = FourCC("h03L");
        static public readonly int AbilityFrostLauncherShot = FourCC("A0GK");
        static public readonly int AbilityFrostLauncherNova = FourCC("A0GL");
        static public readonly int WorldFreezer = FourCC("h03O");
        static public readonly int FrostOrbDummy = FourCC("h08U");
        static public readonly int Magnataur = FourCC("n016");
        static public readonly int AbilityMagnataurStomp = FourCC("A05D");
        static public readonly int AncientWandigoo = FourCC("n013");
        static public readonly int AbilityWandigooHowl = FourCC("A05B");
        static public readonly int IceQueen = FourCC("n014");
        static public readonly int AbilityIceQueenNova = FourCC("A043");
        static public readonly int AbilityWorldFreezerRoots = FourCC("A045");
        static public readonly int VampireLesser = FourCC("h01V");
        static public readonly int Vampire = FourCC("h01U");
        static public readonly int VampireGreater = FourCC("h05H");
        static public readonly int SkullPile1 = FourCC("h01P");
        static public readonly int SkullPile2 = FourCC("h056");
        static public readonly int AbilityDummyRaiseDead = FourCC("A0GM");
        static public readonly int DummyRaisedSkeleton = FourCC("u00L");
        static public readonly int DummyRaisedGhoul1 = FourCC("u004");
        static public readonly int DummyRaisedGhoul2 = FourCC("u008");
        static public readonly int DummyRaisedGhoul3 = FourCC("u00E");
        static public readonly int AbilityLichSkeleArmor = FourCC("A089");
        static public readonly int AbilityLichSkeleDamage = FourCC("A088");
        static public readonly int SkeletonWarrior = FourCC("u002");
        static public readonly int SkeletonArcher = FourCC("n00D");
        static public readonly int SkeletalMage = FourCC("u00A");
        static public readonly int GreaterSkeletonWarrior = FourCC("u00B");
        static public readonly int GreaterSkeletonArcher = FourCC("n01L");
        static public readonly int GreaterSkeletalMage = FourCC("u003");
        static public readonly int SkeletalHero = FourCC("n00C");
        static public readonly int SkeletalGeneral = FourCC("n01M");
        static public readonly int[] RaisedSkeletonsLvl1 = { FourCC("u002"), FourCC("n00D"), FourCC("u00A") };
        static public readonly int[] RaisedSkeletonsLvl2 = { FourCC("u00B"), FourCC("n01L"), FourCC("u003"), FourCC("u00B"), FourCC("n01L"), FourCC("u003"), FourCC("n00C"), FourCC("n01M") };
        static public readonly int DeathPit = FourCC("h00A");
        static public readonly int AbilityDeathPit = FourCC("A04G");
        static public readonly int LichKing = FourCC("u00D");
        static public readonly int AbilityDeathDecay = FourCC("A086");
        static public readonly int Incubus = FourCC("h04I");
        static public readonly int AncientAnnihilator = FourCC("n027");
        static public readonly int AbilityAnnihilatorImpale = FourCC("A0AF"); //Unused, not working properly
        static public readonly int ForgottenOne = FourCC("h04R");
        static public readonly int Tentacle = FourCC("n01C");
        static public readonly int WellOfPain = FourCC("h04K");
        static public readonly int AbilityWellOfPain = FourCC("A0GO");
        static public readonly int BuffTimedLife = FourCC("BTLF");
        static public readonly int BuffSummonedUnit = FourCC("BFig");
        static public readonly int AbilityImpaleTargetDummy = FourCC("A0GP");
        static public readonly int Upgrade15MinRoundTime = FourCC("R000");
        static public readonly int ItemCheese = FourCC("I004");
        static public readonly int ItemDmg2x = FourCC("I008");
        static public readonly int ItemDmg3x = FourCC("I00G");
        static public readonly int ItemDmg4x = FourCC("I007");
        static public readonly int ItemDmg6x = FourCC("I00F");
        static public readonly int ItemStoneScroll = FourCC("I005");
        public static HashSet<item> itemLightningOrbAcquired = new HashSet<item>();
        static public readonly int ItemLightningOrb = FourCC("I006");
        static public readonly int ItemCrystalBall = FourCC("I00H");
        static public readonly int AbilityAuraDmg2x = FourCC("A06D");
        static public readonly int AbilityAuraDmg3x = FourCC("A0IF");
        static public readonly int AbilityAuraDmg4x = FourCC("A06C");
        static public readonly int AbilityAuraDmg6x = FourCC("A0ID");
        static public readonly int AbilityScrollStone = FourCC("A02G");
        static public readonly int AbilityScrollOfStoneDummy = FourCC("A08Y");
        static public readonly int MountainGiant = FourCC("e00F");
        static public readonly int AbilityTaunt = FourCC("A0BI");
        static public readonly int AbilityTauntDummy = FourCC("A0BJ");
        static public readonly int GreaterFireEle = FourCC("h030");
        static public readonly int AbilityFireElementalSplit = FourCC("A0GQ");
        static public readonly int FireEle = FourCC("h02Z");
        static public readonly int AbilityFireElementalSplit1 = FourCC("A0IN");
        static public readonly int DummyFireElementalSplit1 = FourCC("u00N");
        static public readonly int RepairGoblin = FourCC("n01U");
        static public readonly int SparePartHeap = FourCC("h069");
        static public readonly int AbilityHealPrayer = FourCC("A0I0");

        static public readonly int SacrificialStatue = FourCC("h077");
        static public readonly int UpgradeSacrificialStatues = FourCC("R001");
        static public readonly int[] AbilitiesSacrifice = { FourCC("A0GR"), FourCC("A0GS"), FourCC("A0GT"), FourCC("A0GU"), FourCC("A0GV"), FourCC("A0H8") };
        static public readonly string[] TextsSacrifice = {
            "My fury shall make the weaklings of the _ tremble in fear!",
            "My power will shatter the _ to pieces!" ,
            "May the _ drown in blood!" ,
            "May your own fighters tear down the _!" ,
            "May fear freeze the will of the _!" ,
            "Rakanishu shall slay the warriors of the _!"
        };
        static public readonly int AbilityCFC1UnholyFury = FourCC("A0GX");
        static public readonly int BuffCFC1UnholyFury = FourCC("B02N");
        static public readonly int AbilityCFC2ForkedLightning = FourCC("A0GW");
        static public readonly int CFC3WaterElemental = FourCC("h078");
        static public readonly int AbilityCFC3CrushingWave = FourCC("A0GY");
        static public readonly int AbilityCFC4Stun = FourCC("A0GZ");
        static public readonly int AbilityCFC5Freeze = FourCC("A0H0");
        static public readonly int AbilityCFC6RakanishuBash = FourCC("A0H4");
        static public readonly int AbilityCFC6RakanishuEvasion = FourCC("A0H7");
        static public readonly Dictionary<int, bool> PassiveCasterIDs = new Dictionary<int, bool>(){
            { FourCC("h030"), true }, //fire ele
            { FourCC("e00C"), true }, //ancient keeper etc
            { FourCC("e006"), true }, //ancient keeper etc
            { FourCC("e009"), true }, //ancient keeper etc
            { FourCC("h04I"), true }, //Incubus
            { FourCC("e000"), true }, //faerie
            { FourCC("n028"), true }, //furbolg
            { FourCC("n026"), true }, //furbolg
            { FourCC("h016"), true }, //gryph
            { FourCC("u00D"), true }, //lich
            { FourCC("n015"), true }, //icetroll
            { FourCC("o00A"), true }, //icetroll
            { FourCC("h03P"), true }, //lightningele
            { FourCC("h03R"), true }, //lightningele
            { FourCC("n01A"), true }, //void walker
            { FourCC("n019"), true }, //void walker
            { FourCC("h07B"), true }, //sorc
            { FourCC("h00W"), true }, //wizard
            { FourCC("o003"), true }, //shaman
            { FourCC("u005"), true }, //necro
            { FourCC("u009"), true }, //necro
            { FourCC("n02J"), true } //goliath
        };
        //Also add crusader/paladin/holyw, blood thirster, ice queen, dragonhawk, banshee, druids, siren?

        static public readonly int AbilitySharedBuilderBuySpellbook = FourCC("A0A5");
        static public readonly int AbilitySharedBuilderBuyMercenary = FourCC("A0II");
        static public readonly Dictionary<int, int> AbilityShopBuyToItem = new Dictionary<int, int>()
        {
            { FourCC("IBA2"), FourCC("I006") },//Orb
            { FourCC("IBA1"), FourCC("I00F") },//6X Quad FourCC("I007")
            { FourCC("IBA0"), FourCC("I00G") },//Triple Double FourCC("I008")
            { FourCC("IBA4"), FourCC("I004") },//Cheese
            { FourCC("IBA8"), FourCC("I009") },//Repair
            { FourCC("IBA5"), FourCC("I005") },//Scroll
            { FourCC("IBA6"), FourCC("I00A") },//Horn
            { FourCC("IBA3"), FourCC("I003") },//Drum
            { FourCC("IBA7"), FourCC("I001") }, //Staff
            { FourCC("IBA9"), FourCC("I00E") }, //Unholy Artifact
            { FourCC("A0IU"), FourCC("I00I") }, //Gold
        };
        static public readonly Dictionary<int, int> AbilityBuyToMerc = new Dictionary<int, int>()
        {
            { FourCC("A0IJ"), FourCC("n02O") }, //Lord Buriza
            { FourCC("A0J0"), FourCC("o00G") } //Decimator
        };
        static public readonly Dictionary<int, int> ItemToCost = new Dictionary<int, int>()
        {
            { FourCC("I006"), 600 },//Orb
            { FourCC("I00F"), 1200 },//Quad FourCC("I007")
            { FourCC("I00G"), 600 },//Double FourCC("I008")
            { FourCC("I004"), 1500 },//Cheese
            { FourCC("I009"), 500 },//Repair
            { FourCC("I005"), 250 },//Scroll
            { FourCC("I00A"), 650 },//Horn
            { FourCC("I003"), 650 },//Drum
            { FourCC("I001"), 150 }, //Staff
            { FourCC("I00E"), 650 }, //Unholy Artifact
            { FourCC("I00I"), 1000 }, //Gold
        };
        static public readonly Dictionary<int, int> MercToCost = new Dictionary<int, int>()
        {
            { FourCC("n02O"), 225 }, // Lord Buriza
            { FourCC("o00G"), 325 } // Decimator
        };

        static public readonly List<int> BloodFiendVariantsUnique = new List<int>() { FourCC("n00M"), FourCC("n00R"), FourCC("n00N"), FourCC("n00Q"), FourCC("n00O"), FourCC("n00P") };
        static public readonly int FrostLauncherAttackDummy = FourCC("h04G");
        static public readonly int BuffHeal = FourCC("Bhea");
        static public readonly int BuffMirrorImage = FourCC("BOmi");
        static public readonly int AbilityPaladinHeal = FourCC("A03K");
        static public readonly int AbilityPaladinResurrect = FourCC("A03H");
        static public readonly int AbilityInnerFireCrusader = FourCC("A03M");
        static public readonly int AbilityInnerFirePaladin = FourCC("A03I");
        static public readonly int Crusader = FourCC("h03B");
        static public readonly int AbilityMassConfusionDummy = FourCC("A0H3");
        static public readonly int BuffMassConfusion = FourCC("B02P");
        static public readonly int Rakanishu = FourCC("n02N");
        static public readonly int AbilityParasiteWindElemental = FourCC("A0H9");
        static public readonly int AbilityPermanentInvisibility = FourCC("Apiv");
        static public readonly int AbilityGhost = FourCC("Agho");
        static public readonly int AbilityRoot = FourCC("Aro1");
        static public readonly int AbilityCargoHold = FourCC("Abun");
        static public readonly List<int> AllBuildingAuras = new List<int>() { FourCC("A01T"), FourCC("A007"), FourCC("A008"), FourCC("A02C"), FourCC("A000") };
    }

    static class ID3
    {
        //24 options
        static public readonly List<playercolor> playerColors = new List<playercolor>() { PLAYER_COLOR_RED, PLAYER_COLOR_BLUE, PLAYER_COLOR_CYAN, PLAYER_COLOR_PURPLE, PLAYER_COLOR_YELLOW, PLAYER_COLOR_ORANGE, PLAYER_COLOR_GREEN, PLAYER_COLOR_PINK, PLAYER_COLOR_LIGHT_GRAY, PLAYER_COLOR_LIGHT_BLUE, PLAYER_COLOR_AQUA, PLAYER_COLOR_BROWN, PLAYER_COLOR_MAROON, PLAYER_COLOR_NAVY, PLAYER_COLOR_TURQUOISE, PLAYER_COLOR_VIOLET, PLAYER_COLOR_WHEAT, PLAYER_COLOR_PEACH, PLAYER_COLOR_MINT, PLAYER_COLOR_LAVENDER, PLAYER_COLOR_COAL, PLAYER_COLOR_SNOW, PLAYER_COLOR_EMERALD, PLAYER_COLOR_PEANUT };
        static public readonly int AbilityMasterElementsFrost = FourCC("A0HU");
        static public readonly int AbilityMasterElementsFire = FourCC("A0HW");
        static public readonly int AbilityMasterElementsSpearGround = FourCC("A0HT");
        static public readonly int AbilityMasterElementsSpearAir = FourCC("A0HV");
        static public readonly int MasterOfElements = FourCC("h03V");
        static public readonly int AbilityElectrifiedWeaponAcidBomb = FourCC("A0H2");
        static public readonly int AbilitySpellDamageReductionPP = FourCC("A0FN");
        static public readonly int PowerPlant = FourCC("h09T");
        static public readonly int Shredder = FourCC("n01T");
        static public readonly int AbilityShredderAttackSpeed = FourCC("A09C");

        static public readonly Dictionary<int, int> AbilityToOrderId = new Dictionary<int, int>()
        {
            { ID4.celestialStrike, OrderId("firebolt") },
            { ID4.osdShockwave, OrderId("shockwave") },
            { ID4.AbilitySilverGladeFirstStage, OrderId("bloodlust") },
            { ID.AbilityGjallarhornBloodlust, OrderId("bloodlust") },
            { ID.AbilityPrayerDummy1, OrderId("purge") },
            { ID.AbilityPrayerDummy2, OrderId("roar") },
            { ID.AbilityPrayerDummy3Resurect, OrderId("resurrection") },
            { ID.AbilitySerpentPoison, OrderId("acidbomb") },
            { ID.ChaosChampionRoar, OrderId("roar") },
            { ID.AbilityBanish, OrderId("banish") },
            { ID.AbilityHex, OrderId("hex") },
            { ID.AbilityStormBolt, OrderId("thunderbolt") },
            { ID.AbilityLightningEleStun, OrderId("thunderbolt") },
            { ID.AbilitySolarStrike, OrderId("thunderbolt") },
            { ID.AbilityFlameStrike, OrderId("flamestrike") },
            { ID.AbilityFurbolgRejuvenationDummy1, OrderId("rejuvination") },
            { ID.AbilityFurbolgRejuvenationDummy2, OrderId("rejuvination") },
            { ID.AbilityBearHealDummy, OrderId("rejuvination") },
            { ID.AbilityBearSleepDummy, OrderId("sleep") },
            { ID.AbilitySummonTreants, OrderId("spiritwolf") },
            { ID2.AbilityFireElementalSplit1, OrderId("spiritwolf") },
            { ID.AbilityTornado, OrderId("waterelemental") },
            { ID.AbilityElementalFrostNova, OrderId("frostnova") },
            { ID.AbilityElementalChainLightning, OrderId("chainlightning") },
            { ID.energyTowerChainLightning, OrderId("chainlightning") },
            { ID.AbilityMeteorShower, OrderId("rainoffire") },
            { ID.AbilityBlizzard, OrderId("blizzard") },
            { ID.AbilityMonsoon, OrderId("monsoon") },
            { ID.AbilitySorcHealingWave, OrderId("healingwave") },
            { ID.AbilityWizardHealingWave, OrderId("healingwave") },
            { ID.AbilityAstralGrenade, OrderId("thunderclap") },
            { ID.AbilityPyramidSlam, OrderId("thunderclap") },
            { ID.AbilityEnergyShield, OrderId("bloodlust") },
            { ID.AbilityGoliathIgnite, OrderId("unholyfrenzy") },
            { ID.AbilityNagaSirenPurge, OrderId("purge") },
            { ID.AbilityStarfall, OrderId("starfall") },
            { ID.AbilityCrushingWave, OrderId("carrionswarm") },
            { ID.AbilityEntanglingRoots1, OrderId("entanglingroots") },
            { ID.AbilityEntanglingRoots2, OrderId("entanglingroots") },
            { ID.AbilityEnsnare, OrderId("ensnare") },
            { ID.AbilityEnsnareLordBuriza, OrderId("ensnare") },
            { ID.AbilityDisableAttack, OrderId("bloodlust") },
            { ID.AbilitySilverGlade, 852269 },
            { ID2.AbilityScrollStone, 852269 },
            { ID2.AbilityCFC3CrushingWave, OrderId("carrionswarm") },
            { ID2.AbilityMushroomIceShot, OrderId("thunderbolt") },
            { ID2.AbilityFrostLauncherShot, OrderId("thunderbolt") },
            { ID2.AbilityDeathPit, OrderId("thunderbolt") },
            { ID2.AbilityWellOfPain, OrderId("thunderbolt") },
            { ID2.AbilityImpaleTargetDummy, OrderId("thunderbolt") },
            { ID2.AbilityCFC4Stun, OrderId("thunderbolt") },
            { ID2.AbilityMagnataurStomp, OrderId("stomp") },
            { ID2.AbilityWandigooHowl, OrderId("howlofterror") },
            { ID2.AbilityIceQueenNova, OrderId("frostnova") },
            { ID2.AbilityFrostLauncherNova, OrderId("frostnova") },
            { ID2.AbilityWorldFreezerRoots, OrderId("entanglingroots") },
            { ID2.AbilityCFC5Freeze, OrderId("entanglingroots") },
            { ID2.AbilityDummyRaiseDead, OrderId("raisedead") },
            { ID2.AbilityDeathDecay, OrderId("deathanddecay") },
            { ID2.AbilityAnnihilatorImpale, OrderId("impale") },
            { ID2.AbilityFireElementalSplit, OrderId("spiritwolf") },
            { ID2.AbilityCFC2ForkedLightning, OrderId("forkedlightning") },
            { ID2.AbilityInnerFirePaladin, OrderId("innerfire") },
            { ID2.AbilityInnerFireCrusader, OrderId("innerfire") },
            { ID2.AbilityMassConfusionDummy, OrderId("slow") },
            { ID3.AbilityMasterElementsSpearGround, OrderId("carrionswarm") },
            { ID3.AbilityMasterElementsSpearAir, OrderId("carrionswarm") },
            { ID3.AbilityMasterElementsFrost, OrderId("frostnova") },
            { ID3.AbilityMasterElementsFire, OrderId("acidbomb") },
            { ID3.AbilityElectrifiedWeaponAcidBomb, OrderId("acidbomb") }
        };

        static public readonly Dictionary<int, int> StructureUpgradesTo_R = new Dictionary<int, int>() {
            {FourCC("h04S"), FourCC("h07F")},
            {FourCC("h08Y"), FourCC("h07E")},
            {FourCC("h05X"), FourCC("h09J")},
            {FourCC("n02C"), FourCC("h002")},
            {FourCC("h02U"), FourCC("h031")},
            {FourCC("h05J"), FourCC("h09L")},
            {FourCC("h046"), FourCC("h04E")},
            {FourCC("h045"), FourCC("h046")},
            {FourCC("h04V"), FourCC("h04W")},
            {FourCC("h013"), FourCC("h01H")},
            {FourCC("h01H"), FourCC("h01J")},
            {FourCC("h023"), FourCC("h024")},
            {FourCC("h08X"), FourCC("h08Y")},
            {FourCC("h000"), FourCC("h039")},
            {FourCC("h06J"), FourCC("h05R")},
            {FourCC("h01D"), FourCC("h03G")},
            {FourCC("h037"), FourCC("h038")},
            {FourCC("h038"), FourCC("h072")},
            {FourCC("h04W"), FourCC("h09Y")},
            {FourCC("h01N"), FourCC("h054")},
            {FourCC("h01M"), FourCC("h01W")},
            {FourCC("h01W"), FourCC("h01X")},
            {FourCC("h029"), FourCC("h02U")},
            {FourCC("h048"), FourCC("h03L")},
            {FourCC("h012"), FourCC("h071")},
            {FourCC("h00Y"), FourCC("h012")},
            {FourCC("h03Y"), FourCC("h03Z")},
            {FourCC("h05V"), FourCC("h097")},
            {FourCC("h05T"), FourCC("h09P")},
            {FourCC("h00T"), FourCC("h03F")},
            {FourCC("h09B"), FourCC("h09H")},
            {FourCC("h04Q"), FourCC("h04P")},
            {FourCC("h07M"), FourCC("h07L")},
            {FourCC("h00S"), FourCC("h03D")},
            {FourCC("h03T"), FourCC("h043")},
            {FourCC("h03K"), FourCC("h03J")},
            {FourCC("h04F"), FourCC("h03W")},
            {FourCC("h03U"), FourCC("h07J")},
            {FourCC("h07J"), FourCC("h06L")},
            {FourCC("h02K"), FourCC("h092")},
            {FourCC("h01I"), FourCC("h026")},
            {FourCC("h05U"), FourCC("h06Z")},
            {FourCC("h04C"), FourCC("h04D")},
            {FourCC("h088"), FourCC("h07D")},
            {FourCC("h020"), FourCC("h021")},
            {FourCC("h00H"), FourCC("h020")},
            {FourCC("h021"), FourCC("h022")},
            {FourCC("h04O"), FourCC("h04M")},
            {FourCC("h07O"), FourCC("h07N")},
            {FourCC("h042"), FourCC("h044")},
            {FourCC("h03D"), FourCC("h03E")},
            {FourCC("h040"), FourCC("h041")},
            {FourCC("h01R"), FourCC("h04Z")},
            {FourCC("h09X"), FourCC("h00X")},
            {FourCC("h02B"), FourCC("h06I")},
            {FourCC("h01P"), FourCC("h056")},
            {FourCC("h003"), FourCC("h0A1")},
            {FourCC("h049"), FourCC("h04F")},
            {FourCC("h00F"), FourCC("h032")},
            {FourCC("h002"), FourCC("h00Q")},
            {FourCC("h00Q"), FourCC("h00R")},
            {FourCC("h00J"), FourCC("h07G")},
            {FourCC("h07G"), FourCC("h05F")},
            {FourCC("h04Z"), FourCC("h03M")},
            {FourCC("h01K"), FourCC("h04B")},
            {FourCC("h04B"), FourCC("h055")},
            {FourCC("h04A"), FourCC("h04C")},
            {FourCC("h05E"), FourCC("h06D")},
            {FourCC("h02H"), FourCC("h05E")},
            {FourCC("h04L"), FourCC("h04N")},
            {FourCC("h03X"), FourCC("h03Y")},
            {FourCC("h025"), FourCC("h079")},
            {FourCC("h026"), FourCC("h07A")}
        };
        static public readonly Dictionary<int, int> StructureUpgradesTo_E = new Dictionary<int, int>() {
            {FourCC("h05X"), FourCC("h09I")},
            {FourCC("h02K"), FourCC("h036")},
            {FourCC("h003"), FourCC("h05D")}
        };
        static public readonly Dictionary<int, int> StructureUpgradesTo_W = new Dictionary<int, int>() {
            {FourCC("h05X"), FourCC("h09H")},
            {FourCC("h05Z"), FourCC("h06E")},
            {FourCC("h02K"), FourCC("h035")}
        };
        static public readonly Dictionary<int, int> StructureUpgradesTo_Q = new Dictionary<int, int>() {
            {FourCC("h05Z"), FourCC("h06F")}
        };
    }

    static class ID4
    {
        static public readonly int[] legendaryUnits = { FourCC("e004"), FourCC("n027"), FourCC("n01P"), FourCC("n02I"), FourCC("u00D"), FourCC("h03V"), FourCC("h074"), FourCC("n024"), FourCC("h00W"), FourCC("n02J"), FourCC("e00C"), FourCC("n02G"), FourCC("n02Q") };
        static public readonly attacktype[] attackTypes = { ATTACK_TYPE_NORMAL, ATTACK_TYPE_PIERCE, ATTACK_TYPE_MAGIC, ATTACK_TYPE_SIEGE, ATTACK_TYPE_HERO, ATTACK_TYPE_CHAOS };

        static public readonly int broodMother = FourCC("n01W");
        static public readonly int redDragon = FourCC("n001");
        static public readonly int emeraldDragon = FourCC("n02A");
        static public readonly int azureDragon = FourCC("n010");
        static public readonly int satyr = FourCC("n00A");
        static public readonly int huntress = FourCC("e001");
        static public readonly int ranger = FourCC("e003");
        static public readonly int orcishSiegeDecimator = FourCC("o00G");
        static public readonly int osdShockwave = FourCC("A0IZ");
        static public readonly int powerPlantTeleport = FourCC("h09V");
        static public readonly int itemBlastStaff = FourCC("I001");
        static public readonly int bastionOfHell = FourCC("h079");
        static public readonly int bastionOfHellUnit = FourCC("u00M");
        static public readonly int UniversalCube = FourCC("h07A");
        static public readonly int creatureOfTheUniverse = FourCC("z004");
        static public readonly int celestialStrike = FourCC("A0IV");
        static public readonly int greaterDemonCage = FourCC("h026");
        static public readonly int mountainGiant = FourCC("e00F");
        static public readonly int mortar = FourCC("hmtm");
        static public readonly int catapult = FourCC("o001");
        static public readonly int Lightforge = FourCC("h07E");
        static public readonly int LightArcher = FourCC("n02Q");
        static public readonly int AscensionAbility = FourCC("A0IQ");
        static public readonly int AscensionBuff = FourCC("B02V");
        static public readonly int ArcheryRange = FourCC("h08X");
        static public readonly int TrappersHut = FourCC("h05E");
        static public readonly int MoonshineBlessing = FourCC("B02W");
        static public readonly int AbilitySilverGladeFirstStage = FourCC("A0IR");
        static public readonly int AbilityCityofDecay = FourCC("A0IS"); // old A01T
        static public readonly int amazon = FourCC("e004");
        static public readonly int ItemGold = FourCC("I00I");
        static public readonly int felhound = FourCC("n01G");
        static public readonly int hellhound = FourCC("n02R");
        static public readonly int snapdragon = FourCC("n02S");
        static public readonly int ancientHydra = FourCC("n01P");
        static public readonly int twoHydra = FourCC("n01Q");
        static public readonly int threeHydra = FourCC("n01R");
        static public readonly int tank = FourCC("h06T");
        static public readonly int hrimthrusa = FourCC("n011");
        static public readonly int icicleWarrior = FourCC("n02T");
    }

    static class LightningCode
    {
        static public readonly string FingerOfDeath = "AFOD";
        static public readonly string ChainLightning1 = "CLPB";
        static public readonly string ChainLightning2 = "CLSB";
        static public readonly string LightningAttack = "CHIM";
        static public readonly string ForkedLightning = "FORK";
        static public readonly string AerialShackles = "LEAS";
        static public readonly string ManaBurn = "MBUR";
        static public readonly string SiphonMana = "DRAM";
    }

    static class Models
    {
        static public readonly string ImmolationCaster = @"Abilities\Spells\Other\ImmolationRed\ImmolationRedTarget.mdl";
        static public readonly string ImmolationFlame = @"Abilities\Spells\Other\ImmolationRed\ImmolationRedDamage.mdl";
        static public readonly string RedDragonMissle = @"Abilities\Weapons\RedDragonBreath\RedDragonMissile.mdl";
        static public readonly string ManadrainCaster = @"Abilities\Spells\Other\Drain\ManaDrainCaster.mdl";
        static public readonly string ManadrainTarget = @"Abilities\Spells\Other\Drain\ManaDrainTarget.mdl";
        static public readonly string MortarMissile = @"Abilities\Weapons\Mortar\MortarMissile.mdl";
        static public readonly string BreathOfFireFlame = @"Abilities\Spells\Other\BreathOfFire\BreathOfFireDamage.mdl";
        static public readonly string LightningBoltMissle = @"Abilities\Spells\Orc\LightningBolt\LightningBoltMissile.mdl";
        static public readonly string TomeOfRetraining = @"Abilities\Spells\Items\TomeOfRetraining\TomeOfRetrainingCaster.mdl";
        static public readonly string DragonhawkMissle = @"Abilities\Weapons\DragonHawkMissile\DragonHawkMissile.mdl";
        static public readonly string BFGFlame = @"Environment\UndeadBuildingFire\UndeadSmallBuildingFire2.mdl";
        static public readonly string StormBoltMissle = @"Abilities\Spells\Human\StormBolt\StormBoltMissile.mdl";
        static public readonly string Thunderclap = @"Abilities\Spells\Human\Thunderclap\ThunderClapCaster.mdl";
        static public readonly string DeathDecay = @"Abilities\Spells\Undead\DeathandDecay\DeathandDecayTarget.mdl";
        static public readonly string Unsummon = @"Abilities\Spells\Undead\Unsummon\UnsummonTarget.mdl";
        static public readonly string DoomDeath = @"Abilities\Spells\Other\Doom\DoomDeath.mdl";
        static public readonly string LiquidFire = @"Abilities\Spells\Orc\LiquidFire\Liquidfire.mdl";
        static public readonly string VolcanoMissle = @"Abilities\Spells\Other\Volcano\VolcanoMissile.mdl";
        static public readonly string VolcanoDeath = @"Abilities\Spells\Other\Volcano\VolcanoDeath.mdl";
        static public readonly string ImpaleDust = @"Objects\Spawnmodels\Undead\ImpaleTargetDust\ImpaleTargetDust.mdl";
        static public readonly string BlinkSrc = @"Abilities\Spells\NightElf\Blink\BlinkTarget.mdl";
        static public readonly string BlinkDest = @"Abilities\Spells\NightElf\Blink\BlinkCaster.mdl";
        static public readonly string DeathCoilTarget = @"Abilities\Spells\Undead\DeathCoil\DeathCoilSpecialArt.mdl";
        static public readonly string Incinerate = @"Abilities\Spells\Other\Incinerate\FireLordDeathExplode.mdl";
        static public readonly string RaiseDead = @"Abilities\Spells\Undead\RaiseSkeletonWarrior\RaiseSkeleton.mdl";
        static public readonly string IllusionTarget = @"Abilities\Spells\Items\AIil\AIilTarget.mdl";
        static public readonly string AncestralSpirit = @"Abilities\Spells\Orc\AncestralSpirit\AncestralSpiritCaster.mdl";
        static public readonly string AbsorbManaMissle = @"Abilities\Spells\Undead\AbsorbMana\AbsorbManaBirthMissile.mdl";
        static public readonly string BlackArrowMissle = @"Abilities\Spells\Other\BlackArrow\BlackArrowMissile.mdl";
        static public readonly string MeatWagonMissle = @"Abilities\Weapons\MeatwagonMissile\MeatwagonMissile.mdl";
        static public readonly string SentinelMissle = @"Abilities\Weapons\SentinelMissile\SentinelMissile.mdl";
        static public readonly string BallistaMissile = @"Abilities\Weapons\BallistaMissile\BallistaMissile.mdl";
        static public readonly string RockMissle = @"Abilities\Weapons\AncientProtectorMissile\AncientProtectorMissile.mdl";
        static public readonly string Bloodlust = @"Abilities\Spells\Orc\Bloodlust\BloodlustTarget.mdl";
        static public readonly string WispExplode = @"Units\NightElf\Wisp\WispExplode.mdl";
        static public readonly string Starfall = @"Abilities\Spells\NightElf\Starfall\StarfallTarget.mdl";
        static public readonly string CannonTower = @"Abilities\Weapons\CannonTowerMissile\CannonTowerMissile.mdl";
        static public readonly string FeralSpirit = @"Abilities\Spells\Orc\FeralSpirit\feralspirittarget.mdl";
        static public readonly string AnnihilationMissle = @"Abilities\Spells\Undead\OrbOfDeath\AnnihilationMissile.mdl";
        static public readonly string SunderingBlades = @"Abilities\Spells\Human\SunderingBlades\SunderingBlades.mdl";
        static public readonly string AncestralMissile = @"Abilities\Weapons\AncestralGuardianMissile\AncestralGuardianMissile.mdl";
        static public readonly string SlowMissile = @"Abilities\Weapons\ProcMissile\ProcMissile.mdl";
        static public readonly string BloodHydralisk = @"Abilities\Weapons\HydraliskImpact\HydraliskImpact.mdl";
        static public readonly string BloodStampede = @"Abilities\Spells\Other\Stampede\StampedeMissileDeath.mdl";
        static public readonly string BloodAlbatross = @"Objects\Spawnmodels\Critters\Albatross\CritterBloodAlbatross.mdl";
        static public readonly string BloodUDExplode = @"Objects\Spawnmodels\Undead\UndeadLargeDeathExplode\UndeadLargeDeathExplode.mdl";
        static public readonly string BloodNEDruid = @"Objects\Spawnmodels\NightElf\NightElfBlood\NightElfBloodDruidoftheClaw.mdl";
        static public readonly string BloodOrcGrunt = @"Objects\Spawnmodels\Orc\Orcblood\OrcBloodGrunt.mdl";
        static public readonly string BloodBattroll = @"Objects\Spawnmodels\Orc\Orcblood\BattrollBlood.mdl";
        static public readonly string BloodChimera = @"Objects\Spawnmodels\NightElf\NightElfBlood\NightElfBloodChimaera.mdl";
        static public readonly string BloodKnight = @"Objects\Spawnmodels\Human\HumanBlood\HumanBloodKnight.mdl";
        static public readonly string BloodyMissle = @"Abilities\Weapons\MeatwagonMissile\MeatwagonMissile.mdl";
        static public readonly string SpiritWalk = @"Abilities\Spells\Orc\EtherealForm\SpiritWalkerChange.mdl";
        static public readonly string Impale = @"Abilities\Spells\Undead\Impale\ImpaleMissTarget.mdl";
        static public readonly string CarrionSwarmHit = @"Abilities\Spells\Undead\CarrionSwarm\CarrionSwarmDamage.mdl";
        static public readonly string UndeadDissipate = @"Objects\Spawnmodels\Undead\UndeadDissipate\UndeadDissipate.mdl";
        static public readonly string FlameStrikeTarget = @"Abilities\Spells\Human\FlameStrike\FlameStrikeTarget.mdl";
        static public readonly string AnimateDead = @"Abilities\Spells\Undead\AnimateDead\AnimateDeadTarget.mdl";
        static public readonly string CorporealFire = @"Abilities\Spells\Orc\EtherealForm\SpiritWalkerChange.mdl";
        static public readonly string BanishTarget = @"Abilities\Spells\Human\Banish\BanishTarget.mdl";
        static public readonly string ResurrectCaster = @"Abilities\Spells\Human\Resurrect\ResurrectCaster.mdl";
        static public readonly string NecromancerMissle = @"Abilities\Weapons\NecromancerMissile\NecromancerMissile.mdl";
        static public readonly string SkullBrazier = @"Doodads\Ashenvale\Props\Brazier\Brazier.mdl";
        static public readonly string Fireball = @"Abilities\Weapons\FireBallMissile\FireBallMissile.mdl";
        static public readonly string BuildingFireLarge = @"Environment\LargeBuildingFire\LargeBuildingFire1.mdl";
        static public readonly string Taunt = @"Abilities\Spells\NightElf\Taunt\TauntCaster.mdl";
        static public readonly string Replenish = @"Abilities\Spells\Undead\ReplenishHealth\ReplenishHealthCasterOverhead.mdl";
        static public readonly string Illusion = @"Abilities\Spells\Items\AIil\AIilTarget.mdl";
        static public readonly string Avatar = @"Abilities\Spells\Human\Avatar\AvatarCaster.mdl";
        static public readonly string HolyLight = @"Abilities\Spells\Human\HolyBolt\HolyBoltSpecialArt.mdl";
        static public readonly string FarseerMissile = @"Abilities\Weapons\FarseerMissile\FarseerMissile.mdl";
        static public readonly string Ressurection = @"Abilities\Spells\Human\Resurrect\ResurrectTarget.mdl";
        static public readonly string ManaShield = @"Abilities\Spells\Human\ManaShield\ManaShieldCaster.mdl";
        static public readonly string NagaDeath = @"Objects\Spawnmodels\Naga\NagaDeath\NagaDeath.mdl";
        static public readonly string DarkRitual = @"Abilities\Spells\Undead\DarkRitual\DarkRitualTarget.mdl";
        static public readonly string VictoryFlag = @"Objects\InventoryItems\BattleStandard\BattleStandard.mdl";
        static public readonly string ManaBurn = @"Abilities\Spells\NightElf\ManaBurn\ManaBurnTarget.mdl";
        static public readonly string DemolisherFireMissile = @"Abilities\Weapons\DemolisherFireMissile\DemolisherFireMissile.mdl";
        static public readonly string FountainSouls = @"Models\FountainSouls.mdx";
        static public readonly string SoulDischarge = @"Models\SoulDischargeRed.mdx";
        static public readonly string PossessionMissile = @"Abilities\Spells\Undead\Possession\PossessionMissile.mdl";
        static public readonly string InvisibilityTarget = @"Abilities\Spells\Human\Invisibility\InvisibilityTarget.mdl";
        static public readonly string ChimaeraLightningMissile = @"Abilities\Weapons\ChimaeraLightningMissile\ChimaeraLightningMissile.mdl";
        static public readonly string LightningShieldTarget = @"Abilities\Spells\Orc\LightningShield\LightningShieldTarget.mdl";
        static public readonly string VoidSpear = @"Models\VoidSpear.mdx";

        static public readonly string ImageAlly = @"ReplaceableTextures\WorldEditUI\Editor-Ally-HighPriority.blp";
    }
}
