using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class StarManager : MonoBehaviour
{
    [Header("Stars")]
    // The parent object of all stars.
    public Transform starParent;

    // A list of all stars.
    public List<Star> stars;

    // Which star you have selected.
    public Star selectedStar;

    // Which star you are currently on.
    public Star currentStar;

    // Which star you start on.
    public Star startingStar;

    // The final star you must beat to win!
    public Star finalStar;

    // The name of the star you are currently on.
    public string currentStarName;

    [Header("Fly Buttons")]
    public GameObject flyButtons;

    [Header("Tooltip")]
    // The parent of the tooltip.
    public CanvasGroup tooltip;

    // The name of the star system you have selected.
    public TMP_Text tooltipName;

    // The description of the star system you have selected.
    public TMP_Text tooltipDescription;

    // The image for the star system you have selected.
    public Image tooltipImage;

    // A list of images previewing which cards will be available in the star you have selected.
    public List<Image> cardHints;

    [Header("Planet")]
    // The index of the planet we're currently on.
    public int planetIndex = 0;

    // The parent object for the planet screen.
    public GameObject planetScreen;

    // The parent object for the planet preview subscreen.
    public GameObject planetPreview;

    // The parent object for the planet arrival subscreen.
    public GameObject planetArrival;

    // The text object for the planet's name.
    public TMP_Text planetName;

    // The text object for the planet's description.
    public TMP_Text planetDescription;

    // The background image for the planet.
    public Image planetBackground;

    [Header("Other Screens")]
    // Recruitment screen.
    public Recruitment recruitment;

    // Victory screen (for the whole campaign).
    public CanvasGroup victory;

    // Singleton.
    public static StarManager I;

    // + Initialization

    // Initialize the star manager.
    public void Initialize()
    {
        // Singleton.
        if (I == null)
            I = this;
        else
            Destroy(this);

        // Hide what should not be.
        planetScreen.SetActive(false);
        victory.gameObject.SetActive(false);
        recruitment.gameObject.SetActive(false);
        recruitment.viewDeck.gameObject.SetActive(false);
    }

    // Open the star map screen.
    public void OpenStarMap(bool fromMainMenu = false)
    {
        // Disable what should not be.
        recruitment.gameObject.SetActive(false);

        // Find which star we are on.
        currentStar = FindCurrentStar();

        // Check if we just beat the final planet on this star and should return to the star map.

        // Check if we have more planets at this star.
        if (planetIndex < currentStar.planets.Count)
        {
            // Get the next planet.
            Planet p = currentStar.planets[planetIndex];

            // DISABLED. RE-ENABLE FLIGHT MODE HERE!
            // View planet preview.
            // PreviewPlanet(p);

            // Arrive at the next planet.
            ArriveAtNextPlanet();
            MenuManager.I.GoToRecruitment();
        } else {
            // We completed the current star!
            // Let's save our progress.
            // Note: This is expected to trigger the first time you go to a star map also.
            // A bit redundant but nbd. Only noting it in case something weird happens cause of it!
            SaveData.I.SaveGame();

            // Hide the planet screen.
            planetScreen.SetActive(false);

            // Final victory?
            if (currentStar == finalStar)
                Victory();
        }

        // Set star opacity.
        startingStar.SetStarOpacity();

        // Clear star selection.
        Deselect();

        // Enable star map.
        gameObject.SetActive(true);
    }

    // + Stars

    // Find which star we are on.
    // In order:
    // 1 - Keeps the currentStarName if it is already set.
    // 2 - Looks in our save file for a star name.
    // 3 - Defaults to startingStar if no save is found.
    public Star FindCurrentStar()
    {
        // Check if we already have a star name set.
        if (currentStarName == "")
        {
            // Set name from save data, if it exists.
            if (SaveData.I.campaignSave != null && SaveData.I.campaignSave.currentStarName != "")
                currentStarName = SaveData.I.campaignSave.currentStarName;
            else
                // Default to starting star.
                currentStarName = startingStar.myName;
        }

        // Look through each star.
        foreach (Transform t in starParent)
        {
            // Get star.
            Star star = t.GetComponent<Star>();

            // Ignore non-stars.
            if (star == null) continue;

            // Compare star name.
            if (star.myName == currentStarName)
                return star;
        }

        // No star found, return null.
        return null;
    }

    // Select a star and load into the tooltip.
    // Note: Stars handle their own selection.
    public void SelectStar(Star star)
    {
        // Deselect previous star.
        if (selectedStar != null)
            selectedStar.Deselect();

        // Set as selected star.
        selectedStar = star;

        // ++ Load tooltip.

        // Get planet prime.
        // (Last planet in list.)
        Planet prime = star.planets[star.planets.Count - 1];

        // Load name
        tooltipName.text = star.myName;

        // Load description.
        tooltipDescription.text = star.description;

        // Load image.
        Utility.LoadImage(tooltipImage, "Planets/" + prime.myName);

        // + Card hints
        // Loop through each card hint.
        for (int i = 0; i < cardHints.Count; i++)
        {
            // Check if there is a card available for this slot.
            if (i < prime.cards.Count)
            {
                // Get the card name.
                string cardName = prime.cards[i];

                // Load the image.
                Utility.LoadImage(cardHints[i], "Cards/" + cardName);

                // Enable the game object.
                cardHints[i].gameObject.SetActive(true);
            } else {
                // Disable the game object.
                cardHints[i].gameObject.SetActive(false);
            }
        }

        // Set the tooltip's alpha to 1 so it is visible.
        tooltip.alpha = 1f;

        // If selecting the current star, hide fly buttons. Otherwise, reveal them.
        if (star == currentStar)
            flyButtons.SetActive(false);
        else
            flyButtons.SetActive(true);
    }

    // Deselect any star.
    public void Deselect()
    {
        // Deselect previous star.
        if (selectedStar != null)
            selectedStar.Deselect();

        // Hide tooltip.
        tooltip.alpha = 0f;

        // Hide fly button.
        flyButtons.SetActive(false);
    }

    // Enter Flight mode, flying to yer next destination!
    public void B_Fly()
    {
        // SFX
        DJ.I.PlaySound("Snap 2");

        // Set course for our next planet.
        // SetCourseForNextPlanet();

        // Open flight map.
        FlightManager.I.BeginFlight();

        // Close star map.
        gameObject.SetActive(false);
    }

    // Warp jump ahead to yer next destination.
    // AKA skip Flight mode.
    public void B_WarpJump()
    {
        // SFX
        DJ.I.PlaySound("Snap 2");

        // Go to selected star.
        // GoToSelectedStar();

        // Set course for next planet.
        // SetCourseForNextPlanet();

        // Arrive!
        ArriveAtNextPlanet();
    }

    // + Planets

    // Go to a specific planet.
    public void GoToPlanet(string planetName)
    {
        // Loop through each star.
        for (int i = 0; i < stars.Count; i++)
        {
            // Get star.
            Star s = stars[i];

            // Loop through each planet.
            for (int j = 0; j < s.planets.Count; j++)
            {
                // Get planet.
                Planet p = s.planets[j];

                // Check if this is the one we're looking for.
                if (p.myName == planetName)
                {
                    // Set star.
                    currentStar = s;
                    currentStarName = s.myName;

                    // Set planet index.
                    planetIndex = j;
                    
                    // Return.
                    return;
                }
            }
        }
    }

    // Go to a random planet.
    public void GoToRandomPlanet(int difficulty = 2)
    {
        // Roll a random star, limited by difficulty.
        int endOfStarRange = difficulty;
        if (difficulty < 0)
            endOfStarRange = 0;
        if (difficulty > 4)
            endOfStarRange = 4;

        int starIndex = Random.Range(0, endOfStarRange);

        // Choose star.
        currentStar = stars[starIndex];
        currentStarName = currentStar.myName;

        // Roll random planet.
        int endOfPlanetRange = difficulty;
        if (difficulty < 0)
            endOfPlanetRange = 0;
        if (difficulty > 4)
            endOfPlanetRange = 4;

        int pIndex = Random.Range(0, endOfPlanetRange);

        // Set planet index.
        planetIndex = pIndex;
    }

    // Get a random planet.
    public Planet GetRandomPlanet(int difficulty = 2)
    {
        // Roll a random star, limited by difficulty.
        int endOfStarRange = difficulty;
        if (difficulty < 0)
            endOfStarRange = 0;
        if (difficulty > 4)
            endOfStarRange = 4;

        int starIndex = Random.Range(0, endOfStarRange);

        // Choose star.
        Star s = stars[starIndex];

        // Roll random planet.
        int endOfPlanetRange = difficulty;
        if (difficulty < 0)
            endOfPlanetRange = 0;
        if (difficulty > 4)
            endOfPlanetRange = 4;

        int pIndex = Random.Range(0, endOfPlanetRange);

        // Return planet.
        return s.planets[pIndex];
    }

    // Get a list of all planets in the current sector.
    public List<Planet> GetAllPlanets()
    {
        // Recursively find planets at each star, starting with the starting star.
        return startingStar.GetAllPlanetsRecursively();
    }

    // Get the current planet.
    public Planet GetCurrentPlanet()
    {
        // Get current planet.
        Planet p = currentStar.planets[planetIndex];

        // Return.
        return p;
    }

    // Get the name of the current planet.
    public string GetCurrentPlanetName()
    {
        // Null check?
        if (currentStar == null) return "";

        // Get current planet.
        Planet p = GetCurrentPlanet();

        // Return name.
        return p.myName;
    }

    // Load the given planet into the planet screen.
    // Used both when previewing and arriving at a planet.
    public void LoadPlanet(Planet p)
    {
        // DJ, hit it!
        DJ.HitIt(p);

        // Set name.
        planetName.text = p.myName;

        // Set description.
        // planetDescription.text = p.description;

        // Load background image.
        Utility.LoadImage(planetBackground, "Planets/" + p.myName);

        // Go to the planet screen.
        planetScreen.SetActive(true);
    }

    // Preview the given planet.
    public void PreviewPlanet(Planet p)
    {
        // Reveal preview stuff.
        planetPreview.SetActive(true);

        // Hide arrival stuff.
        planetArrival.SetActive(false);

        // Load planet.
        LoadPlanet(p);
    }

    // Arrive at the given planet.
    public void ArriveAtPlanet(Planet p)
    {
        // Hide preview stuff.
        planetPreview.SetActive(false);

        // Reveal arrival stuff.
        planetArrival.SetActive(true);

        // Load planet.
        LoadPlanet(p);
    }

    // Calculate the starting health for each leader, using the current star and planet.
    public int GetStartingHealth()
    {
        // Start with the current star's starting health.
        int startingHealth = currentStar.startingHealth;

        // Add more for deeper planets.
        startingHealth += currentStar.startingHealth * planetIndex;

        // Return.
        return startingHealth;
    }

    // Get the time limit for the current planet.
    public float GetTimeLimit()
    {
        // Get current planet.
        Planet p = GetCurrentPlanet();

        // Return time limit.
        return p.timeLimit;
    }

    // + Travel
    // Move on from our current planet and prepare for a new one!
    public void SetCourseForNextPlanet()
    {
        // Increment planet index.
        planetIndex++;

        // Onto a new star?
        if (planetIndex >= currentStar.planets.Count)
        {
            // TEMP: REMOVE WHEN ADDING STARS BEYOND AVALON!
            if (DM.I.gameMode == "Campaign")
            {
                Victory();
                return;
            }
            
            // Go to next star.
            currentStar = selectedStar;
            currentStarName = currentStar.myName;

            // Reset planet index.
            planetIndex = 0;
        }
    }

    // Arrive at yer next planet.
    public void ArriveAtNextPlanet()
    {
        // Load planet.
        ArriveAtPlanet(GetCurrentPlanet());

        // Enable Star Manager, for when returning from Flight mode.
        StarManager.I.gameObject.SetActive(true);
    }

    // + End game

    // Final Victory!
    // Open the victory screen.
    public void Victory()
    {
        // Activate our victory game object.
        victory.gameObject.SetActive(true);
    }

    // Restart the campaign from the beginning.
    public void RestartCampaign()
    {
        // Reset save data.
        SaveData.I.ResetCampaignSave();

        // Re-load game.
        Utility.LoadGameScene();
    }

    // + Buttons
    // Travel to the currently selected star.
    public void B_Travel()
    {
        // Set course for next planet.
        SetCourseForNextPlanet();

        // DISABLED. RE-ENABLE FLIGHT MODE HERE!
        // Preview planet.
        // PreviewPlanet(GetCurrentPlanet());

        // Arrive at the next planet.
        ArriveAtNextPlanet();
    }

    // Explore the current planet.
    public void B_Explore()
    {
        // Go to explore!
        MenuManager.I.GoToExplore();
    }

    // Skip exploring, jump straight to the action!
    public void B_Fight()
    {
        // Set up the recruitment screen!
        MenuManager.I.GoToRecruitment();
    }

    // Exit the game.
    public void B_Exit()
    {
        Utility.ExitGame();
    }
}
