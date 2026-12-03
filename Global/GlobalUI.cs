using UnityEngine;

// Handle global UI elements.
public class GlobalUI : MonoBehaviour
{
    [Header("Progenitors")]
    // Feedback for gathering mana.
    public Popup manaPopup;

    // Feedback for gaining power.
    public Popup powerPopup;

    // Singleton
    public static GlobalUI I;

    // Initialization
    public void Initialize()
    {
        // Singleton.
        I = this;

        // Disable progenitors.
        manaPopup.gameObject.SetActive(false);
        powerPopup.gameObject.SetActive(false);
    }

    // Create a new popup.
    // Types:
    // Mana
    // Power
    public Popup CreatePopup(string myType, Vector3 position, float size = 1f, float speed = 1f, float duration = 3f)
    {
        // Initialize new popup.
        Popup newPopup;

        // Mana
        if (myType == "Mana")
            newPopup = Object.Instantiate(manaPopup, MenuManager.I.transform);

        // Power
        else if (myType == "Power")
            newPopup = Object.Instantiate(powerPopup, MenuManager.I.transform);

        // ???
        else
            return null;


        // Move into position.
        newPopup.transform.position = position;

        // Set size.
        newPopup.transform.localScale *= 1f + size * 0.1f;

        // Set speed.
        newPopup.speed = speed;

        // Set duration.
        newPopup.duration = duration;

        // Activate.
        newPopup.gameObject.SetActive(true);

        // Return.
        return newPopup;
    }
}
