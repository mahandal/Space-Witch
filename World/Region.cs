using UnityEngine;

// Terrain & stuff
public class Region : MonoBehaviour
{
    [Header("Terrain")]
    // What type of region is this?
    // Types of region:
    // Plains = Non.
    // Water = Slow field.
    // Flora = Slow field.
    // -EXPLORE MODE ONLY-
    // Battle = The path of battle.
    // Harmony = The path of harmony.
    public string myType;

    // How likely is this region to spawn?
    // Set to 1f for regions that are always there, e.g. End.
    // Set to at least a bit below 1f for most things, to provide variety!
    public float spawnRate = 0.8f;

    // How much does this rotate passively?
    public Vector3 rotation;

    // This region's description, if it has one.
    [TextArea(10, 30)]
    public string description = "";

    [Header("Machinery")]
    // A sprite renderer to show this region visually.
    public SpriteRenderer spriteRenderer;

    // A unique id.
    public int id;

    // Count up the total number of regions, so each one has a unique id.
    public static int regionCount = 0;


    // + Initialization
    void Awake()
    {
        // Spawn(?)
        float spawnRoll = Random.Range(0f, 1f);
        if (spawnRoll < spawnRate)
        {
            // Enable.
            gameObject.SetActive(true);
        } else {
            // Disable.
            gameObject.SetActive(false);
            return;
        }

        // Do we have a visual?
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            // Set sprite sorting order.
            spriteRenderer.sortingOrder = 600 - Mathf.RoundToInt(transform.position.y * 100f);

            // Set opacity
            spriteRenderer.color = new Color (1f, 1f, 1f, 0.8f);
        }

        // Increment region count.
        regionCount++;

        // Set id.
        id = regionCount;
    }

    // + Life
    void FixedUpdate()
    {
        if (rotation.magnitude > 0)
            transform.eulerAngles += rotation;
    }

    // + Triggers

    // Detect when a unit enters this region.
    // Called when another collider enters this collider.
    void OnTriggerEnter2D(Collider2D col)
    {
        // Get unit.
        Unit unit = col.GetComponent<Unit>();

        // Ignore non-unit.
        if (unit == null) return;

        // + Slow fields

        // Water
        if (myType == "Water")
        {
            // Aquatic creatures gain speed instead of losing it.
            if (unit.keywords.Contains("Aquatic"))
                unit.speedModifiers[GetUID()] = 2f;
            else
                unit.speedModifiers[GetUID()] = 0.5f;
        }

        // Sand
        if (myType == "Sand")
            unit.speedModifiers[GetUID()] = 0.5f;

        // Flora
        if (myType == "Flora")
            unit.speedModifiers[GetUID()] = 0.7f;
        if (myType == "Thick Flora")
            unit.speedModifiers[GetUID()] = 0.3f;

        // Rocks
        if (myType == "Rock")
            unit.speedModifiers[GetUID()] = 0.7f;
        if (myType == "Big Rock")
            unit.speedModifiers[GetUID()] = 0.3f;

        // Furniture
        if (myType == "Furniture")
            unit.speedModifiers[GetUID()] = 0.7f;
        if (myType == "Heavy Furniture")
            unit.speedModifiers[GetUID()] = 0.3f;

        // Lava
        if (myType == "Lava")
            unit.speedModifiers[GetUID()] = 0.3f;

        // + Explore

        // Planet
        if (unit == GM.I.player && myType == "Planet")
            FlightManager.I.EndFlight();

        // Battle
        if (unit == GM.I.player && myType == "Battle")
            DM.I.BeginBattle();
    }


    void OnTriggerStay2D(Collider2D col)
    {
        // Get unit.
        Unit unit = col.GetComponent<Unit>();

        // Ignore non-units.
        if (unit == null) return;

        // Ignore deploying and dead units.
        if (unit.state <= 0) return;

        // Ignore bases.
        if (unit.role == "Base") return;

        // Fire & Lava
        if (myType == "Fire" || myType == "Lava")
        {
            // Dragonblood
            if (unit.keywords.Contains("Dragonblood"))
                unit.GainHealth(2f * Time.fixedDeltaTime);
            else
                unit.LoseHealth(2f * Time.fixedDeltaTime, null, true);

            // Leader lava map.
            unit.GetLeader().isLavaInLane[unit.laneIndex] = true;
        }
    }

    void OnTriggerExit2D(Collider2D col)
    {
        // Get unit.
        Unit unit = col.GetComponent<Unit>();

        // Ignore non-units.
        if (unit == null) return;

        // Slow fields: Water, Lava, Rocks, Flora, Furniture
        if (myType == "Water" || myType == "Lava" || myType == "Rock" || myType == "Big Rock" || 
            myType == "Flora" || myType == "Thick Flora" || myType == "Furniture" || myType == "Heavy Furniture")
            unit.speedModifiers.Remove(GetUID());
    }

    // Return a unique identifer for this region.
    public string GetUID()
    {
        return myType + id;
    }
}