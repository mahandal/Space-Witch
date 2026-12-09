using UnityEngine;
using UnityEngine.UI;

// Visually display timers for farms and productions.
public class ProgressTimer : MonoBehaviour
{
    [Header("Manual Machinery")]
    // The unit this progress timer is attached to.
    public Unit unit;

    // The main image to fill up as the timer progresses.
    public Image fill;

    // The background behind the main fill.
    public Image bg;

    // What are we tracking the progress for?
    // Options:
    // - Farm
    // - Production
    public string myType = "Farm";

    // + Upkeep
    void FixedUpdate()
    {
        // Hide if evil, or going home.
        if (!unit.good || unit.state == 4)
        {
            fill.fillAmount = 0f;
            bg.fillAmount = 0f;
            return;
        }

        // Initialize percent to 0.
        float percent = 0f;

        // Farm
        if (myType == "Farm" && unit.farmTime > 0)
            percent = 1f - (unit.farmTimer / unit.farmTime);

        if (myType == "Production" && unit.timePerSpawn > 0)
            percent = 1f - (unit.spawnTimer / unit.timePerSpawn);

        // Set fill using percent.
        fill.fillAmount = percent;
        bg.fillAmount = percent;
    }
}
