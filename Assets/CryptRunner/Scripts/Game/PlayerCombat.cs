using UnityEngine;
using RogueMini.Core;

// SPACE = swing the sword. Every living enemy that is
// >within attack range and in front 180 degrees of the player takes damage
// >every attack has a chance to crit and critical hits do double damage
// sword script only manages the attack-swing visibility

public class PlayerCombat : MonoBehaviour
{
    [Min(0)] public int damage = 10;
    // player damage value
    [Range(0f, 1f)] public float critChance = 0.15f;        
    // player crit chance value, 0.15f = 15% chance

    [Tooltip("How far the sword reaches. The sword is drawn exactly this long, so a bigger number = a bigger sword.")]
    [Min(0f)] public float attackReach = 1.5f;

    [Tooltip("Seconds you must wait between two swings")]
    [Min(0.01f)] public float attackCooldown = 0.4f;

    public Sword sword;     
    // the sword sprite/image

    AttackCooldown cooldown;        
    // tested timer class from Core
    PlayerMovement movement;        
    // to get player's facing direction

    void Start()
    {
        cooldown = new AttackCooldown(attackCooldown);
        movement = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        // player attack cooldown timer
        cooldown.Tick(Time.deltaTime);

        if (GameManager.instance.gameOver)
            return;

        // SPACE = attack
        if (Input.GetKeyDown(KeyCode.Space))
            Attack();
    }

    void Attack()
    {
        // do nothing on cooldown
        if (!cooldown.TryAttack())
            return;

        Vector2 facing = movement.facing;

        // the sword swing becomes visible during an attack
        if (sword != null)
            sword.Swing(facing);

        // check every enemy inside the attack range
        int enemiesHit = 0;
        foreach (Enemy enemy in GameManager.instance.enemies)
        {
            // skip enemies corpses
            if (enemy == null || enemy.IsDead())
                continue;

            // range vector arrow
            Vector2 toEnemy = enemy.transform.position - transform.position;

            bool closeEnough = CombatSystem.IsInRange(toEnemy.magnitude, attackReach);
            bool inFront = CombatSystem.IsInFront(new Vec2(facing.x, facing.y), new Vec2(toEnemy.x, toEnemy.y));

            if (closeEnough && inFront)
            {
                // critical hit roll and damage calculation
                bool critical = GameManager.instance.RandomNumber() < critChance;
                int hitDamage = CombatSystem.CalculateDamage(damage, critical);

                if (critical)
                    GameManager.instance.ShowMessage("CRITICAL HIT! Dealt " + hitDamage + " damage");
                else
                    GameManager.instance.ShowMessage("Struck the enemy! Dealt " + hitDamage + " damage");

                enemy.TakeDamage(hitDamage);
                enemiesHit++;
            }
        }

        if (enemiesHit == 0)
            GameManager.instance.ShowMessage("Attack missed...");
    }
}
