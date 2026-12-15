using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// The dungeon master!
// Runs battles.
// See GM for running Explore mode!
public class DM : MonoBehaviour
{
    [Header("DM")]
    // The time elapsed of the current battle.
    public float gameTimer = 0f;

    // The maximum duration of the current battle.
    public float timeLimit = -1f;

    // Game Mode:
    // - Campaign
    // - Skirmish
    // - Goldfish
    // - Spectate
    public string gameMode = "Campaign";
    

    [Header("Violet Flowers")]
    public List<Unit> flowers = new List<Unit>();
    public float timePerFlower = 6f;
    public float flowerTimer = 0f;

    [Header("Leaders")]
    public Leader goodLeader;
    public Leader evilLeader;
    public int startingHealth = 250;
    public float secondsPerMana = 3f;
    
    // Units
    [System.NonSerialized]
    public List<List<Unit>> goodUnits = new List<List<Unit>>();
    [System.NonSerialized]
    public List<List<Unit>> evilUnits = new List<List<Unit>>();

    // Graveyards
    public List<Unit> goodGraveyard = new List<Unit>();
    public List<Unit> evilGraveyard = new List<Unit>();

    [Header("Grid")]
    [System.NonSerialized]
    public Tile [,] grid;

    // The world space canvas the tiles live on.
    public Canvas tilesCanvas;

    // How many tiles high the grid.
    public int gridHeight = 5;

    // How many tiles wide the grid is.
    public int gridWidth = 16;

    // How many world units each tile takes up.
    public int tileSize = 1;

    [Header("Machinery")]
    // Input.
    public InputBattle input;

    // UI.
    public UI ui;

    // The progenitor manager.
    public Progenitors progenitors;

    // A list of all cards in the air.
    public List<CardInHand> cardsInTheAir = new List<CardInHand>();


    // Merlin's grimoire!
    // Stores each card, with their name as their key.
    [System.NonSerialized]
    public Dictionary<string, Card> grimoire = new Dictionary<string, Card>();

    // Singleton.
    public static DM I;

    // + Initialization.

    // Initialize.
    public void Initialize()
    {
        // Singleton.
        if (I == null)
            I = this;
        else
            Destroy(this);

        // Disable what should not be.
        DisableBattleMaps();

        // Initialize progenitors.
        progenitors.Initialize();

        // // Initialize unit lists.
        // InitUnitLists();

        // Initialize grid.
        InitializeGrid();

        // Initialize UI.
        ui.Initialize();

        // Initialize input.
        input.Initialize();
    }

    // Disable all battle maps.
    public void DisableBattleMaps()
    {
        // Get all planets.
        List<Planet> allPlanets = StarManager.I.GetAllPlanets();

        // Disable each planet's battle map.
        foreach (Planet p in allPlanets)
        {
            if (p.battleMap != null)
                p.battleMap.SetActive(false);
        }
    }

    // Start a battle!
    public void BeginBattle()
    {
        // Reset unit lists.
        InitUnitLists();

        // Reset tile claims.
        foreach (Tile tile in grid)
        {
            tile.Claim(0);
        }
        
        // Reset game timer.
        gameTimer = 0f;

        // Set seconds per mana.
        secondsPerMana = StarManager.I.currentStar.secondsPerMana;
        timePerFlower = StarManager.I.currentStar.timePerFlower;

        // Turn on auto pilot for evil.
        evilLeader.autoPilot = true;

        // Turn off auto pilot for good.
        goodLeader.autoPilot = false;

        // + Tutorial
        if (gameMode == "Tutorial")
        {
            // timeLimit = 60;
            startingHealth = 100;
        }

        // + Campaign
        if (gameMode == "Campaign")
        {
            // Set time limit.
            // timeLimit = StarManager.I.GetTimeLimit();

            // Set starting health.
            startingHealth = StarManager.I.GetStartingHealth();

            // Load local evil leader's name and portrait.
            evilLeader.LoadLocalVillain();

            // Copy your decklist in.
            goodLeader.decklist = new List<string>(SaveData.I.campaignSave.decklist);

            // TBD: Give evil a random deck.
            // evilLeader.decklist = new List<string>();
            evilLeader.RandomizeDeck(MainMenu.I.difficulty);
        }

        // + Skirmish (and Spectate)
        if (gameMode == "Skirmish" || gameMode == "Spectate")
        {
            // Randomize time limit.
            // timeLimit = Random.Range(60, 300);

            // Randomize starting health.
            // Note: Difficulty adds to health in leader's NewBattle.
            startingHealth = Random.Range(500, 5000);
        }

        // + Goldfish
        if (gameMode == "Goldfish")
        {
            // timeLimit = Random.Range(180, 1200);
            startingHealth = Random.Range(100, 5000);
        }

        // Turn off evil's auto pilot when goldfishing.
        if (gameMode == "Goldfish")
            evilLeader.autoPilot = false;

        // + Spectate
        if (gameMode == "Spectate")
        {
            // Turn on good's auto pilot.
            goodLeader.autoPilot = true;
        }

        // + Difficulty
        // if (MainMenu.I.difficulty > 0)
        //     timeLimit *= 1f + (0.1f * MainMenu.I.difficulty);

        // +

        // Go to the battle map.
        MenuManager.I.GoToBattleMap();

        // Set time limit.
        timeLimit = DJ.I.musicSource.clip.length;

        // Leaders prepare for battle.
        goodLeader.NewBattle();
        evilLeader.NewBattle();

        // UI
        UI.I.BeginBattle();

        // Re-enable time.
        Time.timeScale = 1f;
    }

    // + Grimoire
    public Card Grimoire(string cardName)
    {
        // Split the name into parts.
        // Note: Level is available here in parts[1] but we don't need it.
        string[] parts = cardName.Split(' ', 3);

        // Check if the card name has a level.
        if (parts[0] == "Level")
            cardName = parts[2];

        // Check if card is is in grimoire.
        if (grimoire.ContainsKey(cardName))
        {
            return grimoire[cardName];
        }
        // Check if card is a summon.
        else if (grimoire.ContainsKey("Summon " + cardName))
        {
            return grimoire["Summon " + cardName];
        }
        else
        {
            return null;
        }
    }

    // + Running the game.
    // Fixed update!
    void FixedUpdate()
    {
        // Wait for battle.
        if (MenuManager.I.currentMenu != "Battle") return;

        // Increment time elapsed.
        gameTimer += Time.fixedDeltaTime;

        // Time limit?
        if (gameTimer >= timeLimit)
        {
            // GG!
            GameOver(true);

            // All good!
            return;
        }
        
        // Count down our flower timer.
        flowerTimer -= Time.fixedDeltaTime;

        // Time for a flower?
        if (flowerTimer <= 0f)
        {
            // Grow a flower!
            GrowFlower();

            // Reduce flower time?
            int d100 = Random.Range(1, 101);
            if (d100 == 100)
                timePerFlower *= 0.99f;

            // Reset flower timer
            flowerTimer = timePerFlower;
        }
    }

    // Spawn a violet flower in a random tile.
    public void GrowFlower()
    {
        // Pick a random column, excluding dragon statues.
        int column = Random.Range(1, gridWidth - 2);

        // Pick a random row.
        int row = Random.Range(0, gridHeight);

        // Get tile.
        Tile tile = grid[column, row];

        // Grow a new flower!
        Unit flower = SpawnItem("Violet Flower", tile);

        // Store in list of flowers, so we can clean up post game.
        flowers.Add(flower);
    }

    // + Tiles

    // Get a tile.
    public Tile GetTile(int x, int y)
    {
        // Validity checks.
        if (x < 0 || y < 0 || x >= gridWidth || y >= gridHeight) return null;

        // Return tile.
        return grid[x, y];
    }

    // Initialize the grid.
    void InitializeGrid()
    {
        // Create a new matrix.
        grid = new Tile[gridWidth, gridHeight];

        // Loop through the matrix.
        for (int i = 0; i < gridWidth; i++)
        {
            for (int j = 0; j < gridHeight; j++)
            {
                // Instantiate a new tile.
                grid[i, j] = CreateNewTile(i, j);
            }
        }

        // Connect dragon statues and vampire thrones to their tiles, and vice versa.
        for (int i = 0; i < gridHeight; i++)
        {
            // Good
            grid[0, i].structure = goodLeader.vitalUnits[i];
            goodLeader.vitalUnits[i].currentTile = grid[0, i];

            // Evil
            int endX = gridWidth - 1;
            grid[endX, i].structure = evilLeader.vitalUnits[i];
            evilLeader.vitalUnits[i].currentTile = grid[endX, i];
        }
    }

    // Create new tile at the specified coordinates.
    Tile CreateNewTile(int x, int y)
    {
        // Clone a new tile object.
        Tile newTile = Object.Instantiate(Progenitors.I.tile, tilesCanvas.transform);

        // Move tile into position.
        newTile.transform.position = new Vector3(x, y, 0);

        // Remember tile's coordinates.
        newTile.x = x;
        newTile.y = y;

        // Activate.
        newTile.gameObject.SetActive(true);

        // Return!
        return newTile;
    }

    // + Units

    // Spawn a new item in.
    public Unit SpawnItem(string unitName, Tile tile)
    {
        // Get the unit's card.
        Card card = Grimoire(unitName);

        // Get the progenitor for the card.
        Unit progenitor = Progenitors.I.GetProgenitor(card);

        // Instantiate a new copy of the unit, as a child of DM.
        Unit newUnit = Object.Instantiate(progenitor, transform);

        // Get unit's position offset (i.e. how far above the ground it stands).
        float offset = progenitor.transform.position.y % 1f;

        // Modify offset by a random factor, so stacked units can be seen.
        offset += Random.Range(-0.2f, 0.2f);

        // Get position.
        // (also offset horizontally by 0.5f to spawn in the center of the tile)
        Vector3 position = tile.transform.position + new Vector3 (0.5f, offset, 0);

        // Move unit into position.
        newUnit.transform.position = position;

        // Remember our lane.
        newUnit.laneIndex = tile.y;

        // Hide (to deploy in).
        Utility.SetOpacity(newUnit.spriteRenderer, 0f);

        // Activate!
        newUnit.gameObject.SetActive(true);

        // Return.
        return newUnit;
    }

    // Initialize the lists for each row for each side tracking each active unit.
    void InitUnitLists()
    {
        // Initialize lists.
        goodUnits = new List<List<Unit>>();
        evilUnits = new List<List<Unit>>();

        // Loop through each row.
        for (int i = 0; i < gridHeight; i++)
        {
            // Create a list for that row for good.
            goodUnits.Add(new List<Unit>());

            // Add good base.
            goodUnits[i].Add(goodLeader.vitalUnits[i]);

            // Create a list for that row for evil.
            evilUnits.Add(new List<Unit>());

            // Add evil base.
            evilUnits[i].Add(evilLeader.vitalUnits[i]);
        }
    }

    // Get the list of units for the given side in the given lane.
    public List<Unit> GetUnitsInLane(int lane, bool good)
    {
        if (good)
            return goodUnits[lane];
        else
            return evilUnits[lane];
    }

    // Get the list of enemies for the lane of the given unit.
    public List<Unit> GetEnemiesInLane(Unit unit)
    {
        // Good sees evil.
        if (unit.good)
        {
            return evilUnits[unit.laneIndex];
        } else {
            // Evil sees good.
            return goodUnits[unit.laneIndex];
        }
    }

    // Get a list of all good units.
    public List<Unit> GetAllGoodUnits()
    {
        // Initialize a new list.
        List<Unit> allGoodUnits = new List<Unit>();

        // Iterate through each lane.
        for (int i = 0; i < gridHeight; i++)
        {
            // Iterate through each good unit.
            foreach (Unit goodUnit in goodUnits[i])
            {
                allGoodUnits.Add(goodUnit);
            }
        }

        // Return.
        return allGoodUnits;
    }

    // Get a list of all evil units.
    public List<Unit> GetAllEvilUnits()
    {
        // Initialize a new list.
        List<Unit> allEvilUnits = new List<Unit>();

        // Iterate through each lane.
        for (int i = 0; i < gridHeight; i++)
        {
            // Iterate through each evil unit.
            foreach (Unit evilUnit in evilUnits[i])
            {
                allEvilUnits.Add(evilUnit);
            }
        }

        // Return.
        return allEvilUnits;
    }

    // Get a list of all friendly units, from the perspective of the given unit.
    public List<Unit> GetAllFriends(Unit protagonist)
    {
        if (protagonist.good)
            return GetAllGoodUnits();
        else
            return GetAllEvilUnits();
    }

    // Get a list of all enemy units, from the perspective of the given unit.
    public List<Unit> GetAllEnemies(Unit protagonist)
    {
        if (protagonist.good)
            return GetAllEvilUnits();
        else
            return GetAllGoodUnits();
    }

    // Get a list of all dead friends within range.
    public List<Unit> GetDeadFriends(Unit protagonist, float range)
    {
        // List of dead friends in range.
        List<Unit> returnList = new List<Unit>();

        // Initialize graveyard to good graveyard.
        List<Unit> graveyard = goodGraveyard;

        // Evil?
        if (!protagonist.good)
            graveyard = evilGraveyard;

        // Loop through each unit in graveyard.
        foreach (Unit unit in graveyard)
        {
            // Check if they are within range.
            float distance = Vector3.Distance(protagonist.transform.position, unit.transform.position);

            if (distance <= range)
                returnList.Add(unit);
        }

        // Return!
        return returnList;
    }

    // + Graveyard
    public void RemoveFromGraveyard(Unit unit)
    {
        if (unit.good)
            goodGraveyard.Remove(unit);
        else
            evilGraveyard.Remove(unit);
    }

    // + Cards
    // Turn a unit into a card.
    // Note: Unit is both a card type, and the meta class used for all card types.
    // If you're confused, you're gettin it!
    public Card MakeCard(Unit unit, string cardType)
    {
        // Return a new card!
        return new Card(unit.myName, cardType, unit.manaCost, unit.deployTime, unit.role);
    }

    // + Game Over
    public void GameOver(bool victory)
    {
        // DJ, hit it!
        if (victory)
            DJ.HitIt("Victory");
        else
            DJ.HitIt("Defeat");
        
        // Avoid repeat calls.
        if (MenuManager.I.currentMenu == "Post Game")
            return;
            
        // Set current menu.
        MenuManager.I.currentMenu = "Post Game";

        // // Pause time.
        // Time.timeScale = 0f;

        // Disable ai.
        goodLeader.autoPilot = false;
        evilLeader.autoPilot = false;
        // UI.I.B_AutoPilotOff();

        // Reset the battle map.
        ResetBattleMap();

        // Activate UI.
        UI.I.GameOver(victory);

        // Campaign?
        if (gameMode == "Campaign")
        {
            if (victory)
                StarManager.I.SetCourseForNextPlanet();
            else
                SaveData.I.ResetCampaignSave();
        }

        // Save.
        SaveData.I.SaveGame();
    }

    // Reset the battle map by clearing old units and cards in the air.
    // Called at the end of each battle.
    public void ResetBattleMap()
    {
        // Destroy all old units.
        // + Good

        // Units
        foreach (Unit unit in GetAllGoodUnits())
        {
            if (unit.role != "Base")
                Object.Destroy(unit.gameObject);
        }

        // Items
        foreach (Unit item in goodLeader.items)
        {
            Object.Destroy(item.gameObject);
        }
        goodLeader.items.Clear();

        // Graveyard
        foreach (Unit unit in goodGraveyard)
        {
            Object.Destroy(unit.gameObject);
        }
        goodGraveyard.Clear();

        // + Evil

        // Units
        foreach (Unit unit in GetAllEvilUnits())
        {
            if (unit.role != "Base")
                Object.Destroy(unit.gameObject);
        }

        // Items
        foreach (Unit item in evilLeader.items)
        {
            Object.Destroy(item.gameObject);
        }
        evilLeader.items.Clear();

        // Graveyard
        foreach (Unit unit in evilGraveyard)
        {
            Object.Destroy(unit.gameObject);
        }
        evilGraveyard.Clear();

        // Now that units are cleared, reset unit lists.
        InitUnitLists();

        // + Neutral

        // Flowers
        // (Need temp list so we don't edit the list while iterating through it.)
        List<Unit> tempFlowers = new List<Unit>(flowers);
        foreach (Unit flower in tempFlowers)
        {
            // flower.Death();
            Object.Destroy(flower.gameObject);
        }
        flowers.Clear();

        // Cards in the air.
        foreach (CardInHand cardInTheAir in cardsInTheAir)
        {
            if (cardInTheAir != null)
                Destroy(cardInTheAir.gameObject);
        }
        cardsInTheAir.Clear();

        // Clear selected card.
        if (InputBattle.I != null && InputBattle.I.selectedCard != null)
            InputBattle.I.selectedCard.Deselect();


        // Disable visual battle map!
        StarManager.I.GetCurrentPlanet().battleMap.SetActive(false);
    }

    // + Buttons

    // Button press: Continue!
    // Continue your adventure, after winning a battle.
    public void B_Continue()
    {
        // Close the victory screen.
        UI.I.postGame.gameObject.SetActive(false);

        // Close the battle map.
        gameObject.SetActive(false);

        // Open the star map.
        MenuManager.I.GoToStarMap();
    }

    // Button press: Return!
    // Return to the main menu, after losing a battle.
    public void B_Return()
    {
        // Re-load game scene.
        Utility.LoadGameScene();
    }
}