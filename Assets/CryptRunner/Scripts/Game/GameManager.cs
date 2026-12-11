using UnityEngine;
using UnityEngine.SceneManagement;
using RogueMini.Core;


// GameManager
// 
// >finds the enemies and moves them to random places at the start
// >drops loot from the table where an enemy dies
// >keeps the combat log messages
// >checks if the player has won or lost
// >restarts the scene when R is pressed

public class GameManager : MonoBehaviour
{
    // singleton style: any script can reach this object with GameManager.instance
    public static GameManager instance;

    [Header("References (set in the scene)")]
    public PlayerStats player;
    public GameObject coinPrefab;
    public GameObject potionPrefab;

    [Header("Level Boundaries")]
    [Min(0f)] public float arenaHalfWidth = 8f;
    [Min(0f)] public float arenaHalfHeight = 4.5f;

    [Header("Level Randomizer")]
    [Tooltip("Moves the enemies to random places with each level. Can also untick to keep them where you placed them at all times.")]
    public bool randomizeEnemyPositions = true;
    [Tooltip("Level seed. Set to 0 = different run, enemies and drops every time. Set to any other number = the same run, enemies and drops as that particular seed number every time.")]
    public int seed = 0;

    // game state
    // other scripts read these, but only the GameManager can change them

    [HideInInspector] public Enemy[] enemies;   
    // every enemy in the scene
    [HideInInspector] public bool gameOver;     
    // true after winning or losing
    [HideInInspector] public bool playerWon;
    // true if the player won

    // one "random" number generator for the whole game
    // used System.Random instead of Unity's Random.value because Random.value can return exactly "1.0" which the loot table does not accept (incident INC-01 in the report)
    // System.Random.NextDouble() always returns a number from 0 up to (not equal) 1
    System.Random random;

    // Tthe message line shown by the HUD
    string message = "";
    float messageTimer = 0f;
    const float MessageTime = 2.5f;     
    // seconds a message stays on screen

    // awake runs first, setting everything that other scripts need here
    void Awake()
    {
        instance = this;

        if (seed == 0)
            random = new System.Random();       
        // randomized (as intended) runs
        else
            random = new System.Random(seed);   
        // the same level, enemies and drops every run for specific testing or speedruns :P
    }

    // starting the scene
    void Start()
    {
        // find every enemy in the scene, to add or delete enemies in the editor.
        enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);

        if (randomizeEnemyPositions)
            PlaceEnemiesRandomly();

        ShowMessage("Defeat all enemies!");
    }

    // update runs every frame
    void Update()
    {
        // message visibility time countdown
        if (messageTimer > 0f)
            messageTimer -= Time.deltaTime;

        // R = start a new run
        if (Input.GetKeyDown(KeyCode.R))
            RestartGame();

        // check for the end of the run once
        if (gameOver)
            return;

        if (player.IsDead())
        {
            gameOver = true;
            playerWon = false;
        }
        else if (EnemiesLeft() == 0)
        {
            gameOver = true;
            playerWon = true;
        }
    }

    // moves every enemy to a random spot in the right part of the arena
    // so no enemy starts next to the player (player starts on the left side)
    void PlaceEnemiesRandomly()
    {
        foreach (Enemy enemy in enemies)
        {
            float x = Mathf.Lerp(-1f, arenaHalfWidth, (float)random.NextDouble());
            float y = Mathf.Lerp(-arenaHalfHeight, arenaHalfHeight, (float)random.NextDouble());
            enemy.transform.position = new Vector3(x, y, 0f);
        }
    }

    // how many enemies are still alive
    // destroyed enemy counts as "null"
    public int EnemiesLeft()
    {
        int count = 0;
        foreach (Enemy enemy in enemies)
        {
            if (enemy != null && !enemy.IsDead())
                count++;
        }
        return count;
    }

    // CRITICAL HITS CRITICAL HITS CRITICAL HITS CRITICAL HITS CRITICAL HITS 
    // a random number from 0 up to 1 (not equal)
    public double RandomNumber()
    {
        return random.NextDouble();
    }

    // called by an enemy when it dies
    // roll the loot table and spawn the item where the enemy died
    public void DropLoot(Vector3 position)
    {
        LootType loot = LootTable.Roll(random.NextDouble());

        if (loot == LootType.Coin && coinPrefab != null)
            Instantiate(coinPrefab, position, Quaternion.identity);

        if (loot == LootType.HealthPotion && potionPrefab != null)
            Instantiate(potionPrefab, position, Quaternion.identity);

        if (loot == LootType.None)
            ShowMessage("Enemy defeated! It dropped nothing.");
        else
            ShowMessage("Enemy defeated! It dropped a " + loot + ".");
    }

    // short message in the HUD for a few seconds
    public void ShowMessage(string text)
    {
        message = text;
        messageTimer = MessageTime;
    }

    // HUD asks these two to draw the message line
    public bool HasMessage()
    {
        return messageTimer > 0f;
    }

    public string GetMessage()
    {
        return message;
    }

    // loads this scene again, so everything starts fresh
    // heed the log alert
    void RestartGame()
    {
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (sceneIndex < 0)
        {
            Debug.LogWarning("Restart needs this scene in File / Build Profiles / Scene List");
            return;
        }
        SceneManager.LoadScene(sceneIndex);
    }
}
