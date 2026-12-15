using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class Star : MonoBehaviour
{
    [Header("Mana")]
    // How long it takes to generate a mana passively.
    public float secondsPerMana = 3f;

    // How long between violet flowers growing.
    public float timePerFlower = 3f;

    // Good and evil.
    public float goodManaScaling = 1f;
    public float evilManaScaling = 1f;

    [Header("Max Health")]
    // How much max health each leader starts with on the first planet in this star in battle mode.
    // Also added to the starting health of each planet afterward.
    // E.g. if Avalon has maxHealth == 100 then Camelot will start each leader's health at 5x that, so 500.
    // Note: Health could be decided a bunch of different ways. This is just one idea! It's easy to change if ye want!
    public int startingHealth = 100;

    [Header("Star")]
    // This star's name.
    public string myName;

    // This star's description.
    [TextArea]
    public string description;

    // This star's list of planets.
    public List<Planet> planets;

    // This star's list of stars that can be traveled to, after completing this star.
    public List<Star> nextStars;


    [Header("Machinery")]
    // This star's image.
    public Image image;

    // This star's highlight.
    public GameObject highlight;

    // Tips
    public GameObject tip;
    public GameObject selectedTip;

    void Awake()
    {
        // Get image.
        image = GetComponent<Image>();

        // Hide highlight.
        highlight.SetActive(false);
    }

    // Recursively set the opacity for each star, to show its status:
    // - Opaque: Available to fly to.
    // - Faded: Completed/No longer available.
    // - Hidden: Locked.
    public void SetStarOpacity()
    {
        // Set to active, then deactivate stars that are not available.
        gameObject.SetActive(true);

        // Check if this is the current star
        if (this == StarManager.I.currentStar)
        {
            // Alpha.
            image.color = new Color (1f, 1f, 1f, 0.5f);

            // Disable tips.
            if (tip != null) tip.SetActive(false);
            if (selectedTip != null) selectedTip.SetActive(false);
        }
        // Check if this star is in the list of stars we can fly to.
        else if (StarManager.I.currentStar.nextStars.Contains(this))
        {
            // Alpha.
            image.color = new Color (1f, 1f, 1f, 1f);

            // Enable tips.
            if (tip != null) tip.SetActive(true);
            if (selectedTip != null) selectedTip.SetActive(true);
        }
        else
        {
            gameObject.SetActive(false);
        }

        // Recurse on next stars.
        foreach (Star child in nextStars)
        {
            child.SetStarOpacity();
        }
    }

    // Recursively return all planets of this star and each star after it in the sector.
    public List<Planet> GetAllPlanetsRecursively()
    {
        // Initialize a new list of planets.
        List<Planet> allPlanets = new List<Planet>();

        // Add each of this star's planets.
        foreach (Planet p in planets)
        {
            allPlanets.Add(p);
        }

        // Recurse on each of this planet's next stars.
        foreach (Star s in nextStars)
        {
            // Add each planet to allPlanets.
            foreach(Planet p in s.GetAllPlanetsRecursively())
            {
                allPlanets.Add(p);
            }
        }

        return allPlanets;
    }

    // Clicked on.
    public void B_Click()
    {
        // Select this star, unless it was already select, in which case deselect it!
        if (StarManager.I.selectedStar != this)
            Select();
        else
            Deselect();
    }

    // Select this star.
    public void Select()
    {
        // Tell our manager we're selected.
        StarManager.I.SelectStar(this);

        // Highlight.
        highlight.SetActive(true);

        // Hide tip.
        if (tip != null) tip.SetActive(false);
    }

    // Deselect this star.
    public void Deselect()
    {
        // Clear selection.
        StarManager.I.selectedStar = null;

        // Clear highlight.
        highlight.SetActive(false);

        // Hide fly buttons.
        StarManager.I.flyButtons.SetActive(false);

        // Reveal tip.
        if (tip != null) tip.SetActive(true);
    }
}
