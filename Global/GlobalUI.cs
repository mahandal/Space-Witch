using UnityEngine;

// Handle global UI elements.
public class GlobalUI : MonoBehaviour
{
    [Header("Progenitors")]
    // Feedback for gaining stardust.
    public Popup stardustPopup;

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

        // Stardust
        if (myType == "Stardust")
            newPopup = Object.Instantiate(stardustPopup, MenuManager.I.transform);

        // Mana
        else if (myType == "Mana")
            newPopup = Object.Instantiate(manaPopup, MenuManager.I.transform);

        // Power
        else if (myType == "Power")
            newPopup = Object.Instantiate(powerPopup, MenuManager.I.transform);

        // ???
        else
            return null;

        // In explore, move toward player.
        if (GM.I.gameObject.activeSelf)
            newPopup.target = GM.I.player;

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
