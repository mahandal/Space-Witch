using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// The game master!
// Runs Explore mode.
// See DM for running battles.
public class GM : MonoBehaviour
{
    [Header("Player")]
    // Whichever unit the player is currently controlling, aka the squad leader.
    public Unit player;

    // The main unit for the player that persists between explore maps.
    // public Unit mainPlayer;

    // The units that are exploring in the player's squad.
    public List<string> exploring;

    // The rest of the cards in the player's deck, resting for the next big battle.
    public List<string> resting;

    [Header("Interact")]
    // The nearest interactable object, if there is one within the player's vision range.
    public Interactable nearestInteractable;

    // The nearest other explorer, if there is one within the player's vision range.
    public Unit exploree;

    [Header("Flight")]
    // Flight manager. Also parent of the flight map.
    public FlightManager flightManager;

    [Header("Planet")]
    // Which planet we are currently exploring.
    public Planet currentPlanet;

    [Header("UI")]
    public ExploreUI exploreUI;

    // Singleton
    public static GM I;

    // +++ Initialization

    // Initialize.
    // Called once when the game is loaded.
    public void Initialize()
    {
        // Singleton.
        if (I == null || I == this)
            I = this;
        else
            Destroy(gameObject);

        // Disable what should not be.
        flightManager.gameObject.SetActive(false);
        DisableExploreMaps();

        // Initialize.
        exploreUI.Initialize();
        flightManager.Initialize();
    }

    // Disable all explore maps.
    public void DisableExploreMaps()
    {
        // Get all planets.
        List<Planet> allPlanets = StarManager.I.GetAllPlanets();

        // Disable each planet's explore map.
        foreach (Planet p in allPlanets)
        {
            if (p.exploreMap != null)
                p.exploreMap.SetActive(false);
        }
    }

    // Set up the given planet for the player to explore!
    public void LandOnPlanet(Planet p)
    {
        // Set current planet.
        currentPlanet = p;

        // Set resting.
        resting = new List<string>(SaveData.I.campaignSave.decklist);

        // Pop leader(?) into exploring.
        exploring = new List<string>();
        exploring.Add(resting[0]);
        resting.RemoveAt(0);

        // Reset player to main player unit.
        // player = mainPlayer;

        // Load squad leader aka player character.
        player.LoadUnit(exploring[0]);

        // Set squad.
        player.squad = new List<Unit>();
        player.squad.Add(player);

        // Deploy.
        Deploy(player);

        // UI.
        ExploreUI.I.Explore(p);
    }

    // Set a unit to deploying and move it to the current planet's spawn position.
    public void Deploy(Unit unit)
    {
        // Set deploying.
        unit.deployTimer = unit.deployTime;
        unit.state = 0;
        unit.animator.SetInteger("State", unit.state);

        // Show full deployment.
        unit.showFullDeployment = true;

        // Move into position.
        // unit.transform.position = currentPlanet.exploreStart.position;

        // Reset rotation.
        unit.transform.eulerAngles = Vector3.zero;

        // Reset hurt timer.
        unit.hurtTimer = 0f;

        // Activate game object(?)
        unit.gameObject.SetActive(true);
    }

    // +++ Exploring!

    // Fixed update
    void FixedUpdate()
    {
        // Wait for player to finish deploying.
        if (player.deployTimer > 0f) return;

        // Find the nearest interactable object, if there is one within the player's vision range.
        FindNearestInteractable();
    }

    // Find the nearest interactable object, and/or the nearest explorer we can talk to.
    // Note: Done together to condense calls to overlapcircle.
    public void FindNearestInteractable()
    {
        // Reset nearest explorer and nearest interactable.
        exploree = null;
        nearestInteractable = null;

        // Remember nearest distances.
        float exploreeDistance = float.MaxValue;
        float interactableDistance = float.MaxValue;

        // Use overlapcircle to find nearby colliders.
        Collider2D[] colliders = Physics2D.OverlapCircleAll(player.transform.position, player.vision);

        // Look through each collider.
        foreach (Collider2D col in colliders)
        {
            // Explorer?
            Unit e = col.GetComponent<Unit>();
            if (e != null)
            {
                // Exclude self.
                if (e == player) continue;

                // Exclude squad members.
                if (e.squadLeader == player) continue;

                // Get distance.
                float distance = Vector3.Distance(player.transform.position, e.transform.position);

                // Have to get close enough they can see us.
                if (distance > e.vision) continue;

                // Check if distance is closer than any other.
                if (distance < exploreeDistance)
                {
                    // Set exploree.
                    exploree = e;

                    // Remember distance.
                    exploreeDistance = distance;
                }
            }

            // Interactable
            Interactable interactable = col.GetComponent<Interactable>();
            if (interactable != null)
            {
                // Get distance.
                float distance = Vector3.Distance(player.transform.position, interactable.transform.position);
                if (distance < exploreeDistance)
                {
                    // Set nearest interactable.
                    nearestInteractable = interactable;

                    // Remember distance.
                    interactableDistance = distance;
                }
            }
        }

        // Show hint to interact?
        if (exploree != null || nearestInteractable != null)
            ExploreUI.I.HintInteract();
        else
            ExploreUI.I.HideBottomHint();
    }

    // + Interact
    // Attempt to interact with the nearest explorer or interactable object.
    public void Interact()
    {
        // Nothing to interact with.
        if (exploree == null && nearestInteractable == null)
            return;

        // + Interact.

        // Pause time.
        Time.timeScale = 0f;

        // UI.
        if (exploree != null)
            ExploreUI.I.Interact(exploree);
        else
            ExploreUI.I.Interact(nearestInteractable);
    }

    // End an interaction.
    public void EndInteract()
    {
        // Clear exploree(?)
        // exploree = null;

        // Resume time.
        Time.timeScale = 1f;
    }

    // Recruit a new explorer, added as a card to your deck.
    // Returns false if you are unable to afford them.
    // Returns true if you have credits equal to their credit cost.
    public bool Recruit()
    {
        // Check credit cost.
        // if (MenuManager.I.saveData.credits < exploree.creditCost) return false;

        // Spend credits.
        // MenuManager.I.saveData.credits -= exploree.creditCost;

        // Add card to deck.
        SaveData.I.campaignSave.decklist.Add(exploree.myName);

        // Add to player's squad.
        player.AddToSquad(exploree);

        // // Add to exploring list.
        // exploring.Add(exploree.myName);

        // Return successful.
        return true;
    }

    // + Spawning
    // Spawn a new unit.
    public Unit SpawnUnit(string unitName, Vector3 position, int level = -1, float deployTime = -1f)
    {
        // Get the progenitor for the unit.
        Unit progenitor = Progenitors.I.GetProgenitor(unitName);

        // Instantiate a new copy of the unit, as a child of GM.
        Unit newUnit = Object.Instantiate(progenitor, transform);

        // Set name.
        newUnit.myName = unitName;

        // Level via name.
        newUnit.LevelTo(newUnit.GetLevel());

        // Level via parameter.
        if (newUnit.level < level)
        {
            // Level up.
            newUnit.LevelTo(level);

            // Update name.
            newUnit.myName = "Level " + level + " " +  newUnit.GetBaseName();
        }

        // Set deploy time.
        if (deployTime > 0)
            newUnit.deployTimer = deployTime;
        else
            newUnit.deployTimer = newUnit.deployTime;

        // Move unit into position.
        newUnit.transform.position = position;

        // Show full deployment.
        newUnit.showFullDeployment = true;

        // Activate.
        newUnit.gameObject.SetActive(true);

        // SFX.
        DJ.I.PlaySound("Deploying", transform.position);

        // Return.
        return newUnit;
    }
}