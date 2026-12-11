using UnityEngine;
using RogueMini.Core;


// Pickup
// a coin or potion lying on the floor (used by the Coin and Potion prefabs).
// when the player walks close enough it is collected and disappears.
// if the inventory refuses it (at max health potions), it stays on the floor.

public class Pickup : MonoBehaviour
{
    public LootType type = LootType.Coin;
    [Min(0f)] public float pickupRange = 0.6f;

    PlayerStats player;

    void Start()
    {
        player = GameManager.instance.player;
    }

    void Update()
    {
        if (player.IsDead())
            return;

        float distance = Vector2.Distance(transform.position, player.transform.position);

        // pickup range and the slots accepts it = collection
        if (CombatSystem.IsInRange(distance, pickupRange) && player.Collect(type))
        {
            Destroy(gameObject);
        }
    }
}
