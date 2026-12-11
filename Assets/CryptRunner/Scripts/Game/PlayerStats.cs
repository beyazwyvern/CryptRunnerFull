using UnityEngine;
using RogueMini.Core;

// game side of player's health, coins and potions
// The actual rules are in the tested Core classes Health and Inventory
// this script only connects them to Unity: keys, colour and messages

public class PlayerStats : MonoBehaviour
{
    [Min(1)] public int maxHealth = 100;
    public Color deadColor = Color.gray;    
    // the player turns to this color on death

    // created in Awake and are not shown in the Inspector
    public Health health;
    public Inventory inventory;

    SpriteRenderer spriteRenderer;

    void Awake()
    {
        health = new Health(maxHealth);
        inventory = new Inventory();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // prevent game inputs after the run has ended
        if (GameManager.instance.gameOver)
            return;

        // E = chug a potion
        if (Input.GetKeyDown(KeyCode.E))
            DrinkPotion();
    }

    // called by an enemy that touches the player.
    public void TakeDamage(int amount)
    {
        int lostHP = health.TakeDamage(amount);
        GameManager.instance.ShowMessage("OUCH! An enemy hit you: -" + lostHP + " HP");

        if (health.IsDead)
            spriteRenderer.color = deadColor;
    }

    // E = drink one potion, refuse at full health or with no potions
    // this script is only the Unity side playable calculation, for rule checks the functional potion code is in Inventory script for testability reasons
    void DrinkPotion()
    {
        int healthBefore = health.Current;
        if (inventory.UsePotion(health))
        {  
            GameManager.instance.ShowMessage("Potion Consumed: +" + (health.Current - healthBefore) + " HP received.");
        }
        else if (inventory.Potions == 0 && health.Current == health.Max)
        {
            GameManager.instance.ShowMessage("I don't have any potions or the need to drink them...");
            return;
        }
        else if (health.Current == health.Max)
        {
            GameManager.instance.ShowMessage("I can't drink this... I am already feeling well and I am not an addict.");
            return;
        }
        else if (inventory.Potions == 0)
        {
            GameManager.instance.ShowMessage("I can't drink any potions, I have none!");
            return;
        }
    }

    // called by a pickup on the floor. Returns true if the item was taken.
    public bool Collect(LootType type)
    {
        bool willSell = type == LootType.HealthPotion && inventory.PotionsFull;   // checked before picking up

        if (!inventory.Collect(type))
            return false;

        if (willSell)
            GameManager.instance.ShowMessage("I can't carry any more potions, I have sold this one for " + Inventory.PotionSellPrice + " coin.");
        else
            GameManager.instance.ShowMessage("Picked up a " + type);
        return true;
    }

    public bool IsDead()
    {
        return health.IsDead;
    }
}
