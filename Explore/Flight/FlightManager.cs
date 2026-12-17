using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

// Handle Flight mode.
public class FlightManager : MonoBehaviour
{ 

    [Header("Executives")]
    public FlightSpawner flightSpawner;
    public FlightUI flightUI;

    // Singleton.
    public static FlightManager I;

    // + Initialization
    public void Initialize()
    {
        // Singleton.
        I = this;

        // Disable what should not be.
        DisableFlightMaps();
        
        // Initialize.
        flightSpawner.Initialize();
        flightUI.Initialize();
    }

    // Disable all flight maps.
    public void DisableFlightMaps()
    {
        // Get all planets.
        List<Planet> allPlanets = StarManager.I.GetAllPlanets();

        // Disable each planet's flight map.
        foreach (Planet p in allPlanets)
        {
            if (p.flightMap != null)
                p.flightMap.gameObject.SetActive(false);
        }
    }

    // End Flight mode.
    public void EndFlight()
    {
        // Save!
        SaveData.I.SaveGame();
        
        // Campaign
        if (DM.I.gameMode == "Campaign")
        {
            // Arrive at next destination.
            StarManager.I.ArriveAtNextPlanet();

            // Disable current flight map.
            if (GetFlightMap() != null)
                GetFlightMap().gameObject.SetActive(false);

            // Disable flight manager.
            gameObject.SetActive(false);

            // Disable GM.
            GM.I.gameObject.SetActive(false);
        }
        // Skirmish
        else
        {
            // Return to main menu.
            Utility.LoadGameScene();
        }
            
    }

    // Prepare Flight mode.
    public void BeginFlight()
    {
        // Get flight map.
        FlightMap flightMap = GetFlightMap();

        // Move player into position.
        GM.I.player.transform.position = flightMap.startPositionMarker.transform.position;

        // Enable flight map.
        flightMap.gameObject.SetActive(true);

        // Activate flight manager.
        gameObject.SetActive(true);

        // Activate GM.
        GM.I.gameObject.SetActive(true);
    }

    // Get the current flight map.
    public FlightMap GetFlightMap()
    {
        // Get current planet.
        Planet p = StarManager.I.GetCurrentPlanet();

        // Return its flight map.
        return p.flightMap;
    }

    // + Flying!
    [Header("Boundaries")]
    public float upperBoundary = 5.5f;
    public float lowerBoundary = -6f;
    public float leftBoundary = 0f;
    public float rightBoundary = 9f;

    void FixedUpdate()
    {
        // Bound y.
        if (GM.I.player.transform.position.y < lowerBoundary)
            GM.I.player.transform.position = new Vector3(GM.I.player.transform.position.x,
                                                         upperBoundary - 0.5f,
                                                         GM.I.player.transform.position.z);
        if (GM.I.player.transform.position.y > upperBoundary)
            GM.I.player.transform.position = new Vector3(GM.I.player.transform.position.x,
                                                         lowerBoundary + 0.5f,
                                                         GM.I.player.transform.position.z);

        // Bound x.
        if (GM.I.player.transform.position.x < leftBoundary)
            GM.I.player.transform.position = new Vector3(leftBoundary,
                                                         GM.I.player.transform.position.y,
                                                         GM.I.player.transform.position.z);
        if (GM.I.player.transform.position.x > GetFlightMap().goal.transform.position.x + rightBoundary)
            GM.I.player.transform.position = new Vector3(GetFlightMap().goal.transform.position.x + rightBoundary,
                                                         GM.I.player.transform.position.y,
                                                         GM.I.player.transform.position.z);

    }
}
