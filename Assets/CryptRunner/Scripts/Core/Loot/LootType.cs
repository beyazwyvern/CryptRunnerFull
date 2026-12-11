namespace RogueMini.Core
{
    // for context, this script lists all possible items an enemy can drop when it dies
    // created this script in advance to expand upon it later but I ended up working on LootTable more
    // didn't merge this with LootTable and didn't want to fiddle with the metadata just for 1 enum

    // can add all possible items here and adjust their drop rates from the LootTable script
    // in future if I decide to make this project a hobby, I can add types like Weapons/Armor/Upgrades and then give them their own randomizers and modularity
    // hence seperate scripts :PP
    public enum LootType { None, Coin, HealthPotion }
}
