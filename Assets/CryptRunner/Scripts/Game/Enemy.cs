using UnityEngine;
using RogueMini.Core;


// EnemyBrain state machine decides every frame between states idle and chase
// touching hurts the player at most once per Hit Cooldown
// colors header shows the states by default red = Idle, orange = Chase, grey = Ded :(.

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    [Min(1)] public int maxHealth = 30;              
    //3 normal hits, or 2 if one is critical
    [Min(0f)] public float speed = 2.5f;             
    // enemy speed is half the player's speed
    [Min(0)] public int touchDamage = 10;

    [Tooltip("Starts chasing when the player enters this range. Gives up at 1.5 times of this entered distance.")]
    [Min(0.01f)] public float detectionRange = 5f;
    // starting from 6 and onwards it becomes nearly impossible to get out of chase range

    [Tooltip("The enemy touches the player at this distance")]
    [Min(0f)] public float touchDistance = 0.8f;

    [Tooltip("Seconds between enemy hits that can happen as long as the enemy is touching the player.")]
    [Min(0.01f)] public float hitCooldown = 1f;

    [Header("Colors")]
    public Color idleColor = new Color(0.55f, 0.10f, 0.10f);
    // enemy has a red color while idle
    public Color chaseColor = new Color(1.00f, 0.55f, 0.10f);
    // enemy has an oranG color while chasing
    public Color deadColor = new Color(0.40f, 0.40f, 0.40f);
    // enemy has a red color when ded

    Health health;
    EnemyBrain brain;
    AttackCooldown touchTimer;

    PlayerStats player;
    SpriteRenderer spriteRenderer;

    void Awake()
    {
        health = new Health(maxHealth);
        brain = new EnemyBrain(detectionRange);
        touchTimer = new AttackCooldown(hitCooldown);
        spriteRenderer = GetComponent<SpriteRenderer>();

        // when health reaches 0, Health calls the Die() method once
        health.Died += Die;
    }

    void Start()
    {
        player = GameManager.instance.player;
        spriteRenderer.color = idleColor;
    }

    void Update()
    {
        // let the touch timer run
        touchTimer.Tick(Time.deltaTime);

        // freeze when the run is over
        if (GameManager.instance.gameOver)
            return;

        // Measure the distance, ask the brain what to do, do it
        float distance = Vector2.Distance(transform.position, player.transform.position);
        EnemyAction action = brain.Update(distance, !health.IsDead);

        if (action == EnemyAction.MoveTowardPlayer)
        {
            transform.position = Vector3.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
            TryToTouchPlayer(distance);
        }

        UpdateColor();
    }

    // damages the player if touching them and the cooldown is primed
    void TryToTouchPlayer(float distance)
    {
        if (player.IsDead())
            return;

        if (!CombatSystem.IsInRange(distance, touchDistance))
            return;

        if (!touchTimer.TryAttack())
            return;

        player.TakeDamage(CombatSystem.CalculateDamage(touchDamage, false));
    }

    // shows the brain's state as the colors set up above in "Colors" header, so we can see actively get feedback about the enemy states
    void UpdateColor()
    {
        if (brain.State == EnemyState.Idle)
            spriteRenderer.color = idleColor;
        else if (brain.State == EnemyState.Chase)
            spriteRenderer.color = chaseColor;
        else
            spriteRenderer.color = deadColor;
    }

    // called by the player's sword when the player attacks
    public void TakeDamage(int amount)
    {
        health.TakeDamage(amount);
    }

    public bool IsDead()
    {
        return health.IsDead;
    }

    // runs once when enemy health reaches 0 :(((
    // changes color to ded state, drops loot and the enemy GameObject gets sent into machine afterlife
    void Die()
    {
        spriteRenderer.color = deadColor;
        GameManager.instance.DropLoot(transform.position);
        Destroy(gameObject, 0.5f);      // remove the body after half a second
    }
}
