using UnityEngine;

public class Gatherable : MonoBehaviour
{
    [Header("Treasure")]
    // How much stardust this gives when gathered.
    public int stardust = 0;

    // How likely is this to spawn?
    // Set to 1f for gatherables that are always there!
    // Set to at least a bit below 1f for most things, to provide variety!
    public float spawnRate = 0.8f;

    // This gatherable's description, if it has one.
    [TextArea(10, 30)]
    public string description = "";

    [Header("Movement")]
    public Vector3 rotation = Vector3.zero;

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
    }

    // + Life
    void FixedUpdate()
    {
        // Rotate.
        transform.eulerAngles += rotation * Time.fixedDeltaTime;
    }

    // + Gathering

    // Called when another collider enters this collider.
    void OnTriggerEnter2D(Collider2D col)
    {
        // Get explorer.
        Unit explorer = col.GetComponent<Unit>();

        // Ignore non-explorers.
        if (explorer == null) return;

        // Check if it was the player.
        if (explorer == GM.I.player)
        {
            GlobalUI.I.CreatePopup("Stardust", transform.position, stardust);

            // Gain stardust.
            SaveData.I.stardust += stardust;

            // Pop this item.
            gameObject.SetActive(false);
        }
    }
}
