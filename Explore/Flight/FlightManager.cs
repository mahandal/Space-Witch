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
        Debug.Log("Ending flight!");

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

    // Prepare Flight mode.
    public void BeginFlight()
    {
        // Enable flight map.
        GetFlightMap().gameObject.SetActive(true);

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
    void FixedUpdate()
    {
        // Bound y.
        if (GM.I.player.transform.position.y < -6f)
            GM.I.player.transform.position = new Vector3(GM.I.player.transform.position.x,
                                                         5f,
                                                         GM.I.player.transform.position.z);
        if (GM.I.player.transform.position.y > 5.5f)
            GM.I.player.transform.position = new Vector3(GM.I.player.transform.position.x,
                                                         -5.5f,
                                                         GM.I.player.transform.position.z);
    }
}
