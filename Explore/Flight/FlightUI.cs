
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FlightUI : MonoBehaviour
{
    // Text at the top displaying how much stardust we have.
    public TMP_Text stardustText;

    // Singleton.
    public static FlightUI I;

    // + Initialization
    public void Initialize()
    {
        // Singleton.
        I = this;
    }

    // + Flying!
    void FixedUpdate()
    {
        // Count stardust.
        Utility.IncrementText(stardustText, SaveData.I.stardust);
    }
}