using UnityEngine;

// Popups are UI elements that are generated runtime, fading out and possibly moving toward a given location.
public class Popup : MonoBehaviour
{
    [Header("Speed")]
    // How quickly to move.
    public float speed = 5f;

    [Header("Rotation")]
    // How much to rotate.
    public Vector3 rotation;

    [Header("Duration")]
    // How long to last.
    public float duration = 3f;

    [Header("Destination")]
    // Where are we going?
    public Vector3 destination;

    // Are we following a unit?
    public Unit target;
    

    [Header("Machinery")]
    // Timer tracking how we've existed.
    public float timeExtant = 0f;

    // Sprite renderer to fade alpha.
    public SpriteRenderer spriteRenderer;

    // + Initialization
    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // + Life
    // Fixed update!
    void FixedUpdate()
    {
        // Pop when game is over.
        // if (MenuManager.I.currentMenu == "Post Game")
        // {
        //     Destroy(gameObject);
        //     return;
        // }

        // Track time alive.
        timeExtant += Time.fixedDeltaTime;

        // Follow target?
        if (target != null)
            destination = target.transform.position;

        // Move.
        transform.position -= (transform.position - destination).normalized * speed * Time.fixedDeltaTime;

        // Rotate.
        transform.eulerAngles += rotation * Time.fixedDeltaTime;

        // Scale
        transform.localScale *= 0.99f;

        // Set opacity.
        float percentRemaining = 1f - (timeExtant / duration);
        Utility.SetOpacity(spriteRenderer, percentRemaining);

        // Duration.
        if (timeExtant >= duration)
        {
            // Pop goes the weasel!
            Destroy(gameObject);
        }
    }
}
