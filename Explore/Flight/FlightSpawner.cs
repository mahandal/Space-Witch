using UnityEngine;

// Procedurally spawn stuff in Flight mode.
public class FlightSpawner : MonoBehaviour
{
    [Header("Spawning")]
    public float xOffset;
    public float yBottom;
    public float yTop;

    [Header("Items")]
    // Time between spawning items.
    public float itemTime = 3f;

    // Timer tracking how long until we spawn an item.
    public float itemTimer = 0f;

    [Header("Enemies")]
    // Time between spawning an enemy.
    public float enemySpawnRate = 2f;

    // Timer tracking how long until we spawn another enemy.
    public float enemySpawnTimer = 0f;

    [Header("Allies")]
    // Time between spawning an ally.
    public float allySpawnRate = 2f;

    // Timer tracking how long until we spawn another ally.
    public float allySpawnTimer = 0f;

    // Singleton.
    public static FlightSpawner I;


    // + Initialization
    public void Initialize()
    {
        // Singleton.
        I = this;
    }

    // + Timers
    void FixedUpdate()
    {
        // // Increment timers.
        // itemTimer += Time.fixedDeltaTime;
        // enemySpawnTimer += Time.fixedDeltaTime;
        // allySpawnTimer += Time.fixedDeltaTime;

        // // Item
        // if (itemTimer >= itemTime)
        //     SpawnItem();

        // // Enemy
        // if (enemySpawnTimer >= enemySpawnRate)
        //     SpawnEnemy();

        // // Ally
        // if (allySpawnTimer >= allySpawnRate)
        //     SpawnAlly();
    }

    // + Spawning

    // Spawn an item!
    public void SpawnItem()
    {
        // Reset item timer.
        itemTimer = 0f;

        // Get position.
        Vector3 position = new Vector3(Camera.main.transform.position.x + xOffset,
                                       Camera.main.transform.position.y + Random.Range(yBottom, yTop),
                                       0f);

        // Spawn a cookie!
        GM.I.SpawnUnit("Chocolate Chip Cookie", position, -1, 1f);
    }

    // Spawn an enemy!
    public void SpawnEnemy()
    {
        // Reset spawn timer.
        enemySpawnTimer = 0f;

        // Get position.
        Vector3 position = new Vector3(Camera.main.transform.position.x + xOffset,
                                       Camera.main.transform.position.y + Random.Range(yBottom, yTop),
                                       0f);

        // Spawn an enemy!
        Unit newEnemy = GM.I.SpawnUnit("Roaming Warrior", position, -1, 1f);

        // Make sure they're evil!
        newEnemy.good = false;
    }

    // Spawn an ally.
    public void SpawnAlly()
    {
        // Reset spawn timer.
        allySpawnTimer = 0f;

        // Get position.
        Vector3 position = new Vector3(Camera.main.transform.position.x + xOffset,
                                       Camera.main.transform.position.y + Random.Range(yBottom, yTop),
                                       0f);

        // Spawn an ally!
        Unit newAlly = GM.I.SpawnUnit("Sword Fighter", position, -1, 1f);

        // Make sure they're good!
        newAlly.good = true;
    }
}
