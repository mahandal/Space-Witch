using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public partial class Leader : MonoBehaviour
{
    [Header("Meta")]
    // This leader's name.
    public string myName;

    // Whether this leader is using AI to play its cards automatically, or is manually controlled by the player.
    public bool autoPilot;

    // Whether this leader is good or evil.
    // Good is on the left, evil is on the right.
    public bool good = true;

    // The star this leader calls home.
    public Star homeStar;

    [Header("Stat Tracking")]
    // This side's current best MVP candidate.
    public Unit mvpCandidate;

    // + Mana
    // How much mana this leader has generated passively.
    public int manaGenerated = 0;

    // How much mana this leader has gathered.
    public int manaGathered = 0;

    // + Cards

    // How many units this leader has played.
    public int unitsPlayed = 0;

    // How many spells this leader has played.
    public int spellsPlayed = 0;

    // How many items this leader has played.
    public int itemsPlayed = 0;

    // How many structures this leader has played.
    public int structuresPlayed = 0;

    // + Combat
    // How much damage our side has dealt in total.
    public float damageDealt = 0;

    // How much healing our side has done in total.
    public float healingDone = 0;

    // How many units our side has slain in total.
    public int kills = 0;

    // How many units our side has lost in total.
    public int losses = 0;


    [Header("Health")]
    // How much health this leader has remaining.
    public float currentHealth = 100;

    // The maximum amount of health this leader may have.
    public int maxHealth = 500;

    // A list of vital units that share health with the leader.
    // Hard-coded to include dragon statues.
    public List<Unit> vitalUnits = new List<Unit>();


    [Header("Powers")]
    // How many power charges this leader currently has.
    public int powerCharges = 0;

    // How long it takes to charge up one use of our hero power.
    public float powerChargeTime = 13f;

    // The timer tracking how long until we charge up a new use of our hero power.
    public float powerChargeTimer = 0f;

    [Header("Mana")]
    // How much mana this leader currently has.
    public int mana = 0;

    // How many seconds it takes for this leader to generate mana.
    public float secondsPerMana;

    // The timer counting down until we generate mana.
    public float manaTimer = 1f;

    [Header("Signature Cards")]
    // This leader's signature cards, which they periodically play for free automatically.
    public List<string> signatureCards = new List<string>();

    // A list of cooldowns for this leader's signature cards.
    public List<float> signatureCooldowns = new List<float>();

    // A list of timers tracking the cooldowns for this leader's signature cards.
    public List<float> signatureTimers = new List<float>();

    // The mini cards showing the leader's signature cards cooling down.
    public List<CardInHand> signatureDisplayCards = new List<CardInHand>();

    [Header("Hand")]
    public List<CardInHand> hand = new List<CardInHand>();

    [Header("Deck")]
    // Our current deck.
    public List<string> deck = new List<string>();

    // Our full deck list.
    public List<string> decklist = new List<string>();

    [Header("Deployment")]
    public int numColumnsDeployable = 4;

    // [Header("Reinforcements")]
    // A list of which cards may reinforce this leader.
    // public List<string> reinforcements;

    // + Initialization

    // Fill in this leader from a bio, found by name.
    public void LoadBio(string leaderName)
    {
        // Get leader bio.
        LeaderBio bio = MainMenu.I.leaderBios[leaderName];
        
        // Delegate to below.
        LoadBio(bio);
    }

    // Fill in this leader from a bio.
    public void LoadBio(LeaderBio bio)
    {
        // Meta
        myName = bio.myName;
        homeStar = bio.homeStar;

        // Signature cards
        signatureCards = bio.signatureCards;
        signatureCooldowns = bio.signatureCooldowns;

        // Power charges
        powerChargeTime = bio.powerChargeTime;

        // Personality
        aggression = bio.aggression;
        fear = bio.fear;
        greed = bio.greed;
        chaos = bio.chaos;
    }

    // Load a random villain.
    public void LoadRandomVillain(int difficulty = 5)
    {
        // Get random planet.
        Planet p = StarManager.I.GetRandomPlanet(difficulty);

        // Get the local villain's name.
        string evilLeaderName = p.villain;

        // Get the bio for the evil leader using their name.
        LeaderBio evilBio = MainMenu.I.leaderBios[evilLeaderName];

        // Load evil bio.
        LoadBio(evilBio);
    }

    // Load the local villain.
    public void LoadLocalVillain()
    {
        // Get current planet.
        Planet p = StarManager.I.GetCurrentPlanet();

        // Get the local villain's name.
        string evilLeaderName = p.villain;

        // Get the bio for the evil leader using their name.
        LeaderBio evilBio = MainMenu.I.leaderBios[evilLeaderName];

        // Load evil bio.
        LoadBio(evilBio);
    }

    // Start a new battle:
    // Reset our health and mana, shuffle our deck, and draw a starting hand.
    public void NewBattle()
    {
        // + Reset stats.
        manaGenerated = 0;
        manaGathered = 0;
        unitsPlayed = 0;
        spellsPlayed = 0;
        itemsPlayed = 0;
        structuresPlayed = 0;
        damageDealt = 0;
        healingDone = 0;
        kills = 0;
        losses = 0;

        // Reset mvp
        mvpCandidate.manaGathered = 0;
        mvpCandidate.damageDealt = 0;
        mvpCandidate.kills = -1;

        // Reset lava maps.
        isLavaInLane = new List<bool>();
        for (int i = 0; i < DM.I.gridHeight; i++)
        {
            isLavaInLane.Add(false);
        }

        // + Starting health.
        maxHealth = DM.I.startingHealth;

        // + Difficulty
        // Gain +13% health per difficulty level.
        if (MainMenu.I.difficulty < 0 && good)
            maxHealth = Mathf.RoundToInt(maxHealth * (1 + 0.13f * -MainMenu.I.difficulty));
        if (MainMenu.I.difficulty > 0 && !good)
            maxHealth = Mathf.RoundToInt(maxHealth * (1 + 0.13f * MainMenu.I.difficulty));

        // + Hero Ability: Wubalin Brightforge
        // Gain +30% health.
        if (homeStar.myName == "Bedegraine")
            maxHealth = Mathf.RoundToInt(maxHealth * 1.3f);

        // +

        // Set our starting health.
        SetHealth(maxHealth);

        // Reset power charges.
        powerCharges = 0;
        powerChargeTimer = powerChargeTime;

        // Set our starting mana.
        mana = 0;

        // Tutorial
        if (DM.I.gameMode == "Tutorial")
            mana = 2;

        // Set our mana timer.
        ResetManaTimer();

        // Prevent empty decks.
        if (decklist.Count == 0)
            decklist.Add("Goblin Urchin");

        // Shuffle our deck!
        deck = Utility.Shuffle(decklist);

        // Draw our starting hand.
        DrawStartingHand();

        // Deploy base.
        for (int i = 0; i < vitalUnits.Count; i++)
        {
            // Re-deploy.
            vitalUnits[i].ReDeploy();

            // Set deploy timer.
            vitalUnits[i].deployTimer = vitalUnits[i].deployTime;
        }

        // + Signature cards
        // Reset timers.
        signatureTimers.Clear();

        // Loop through each of our signature cards.
        for (int i = 0; i < signatureCards.Count; i++)
        {
            // Set timer.
            signatureTimers.Add(signatureCooldowns[i]);

            // Load card.
            signatureDisplayCards[i].LoadCard(signatureCards[i]);

            // Hide card to begin with.
            signatureDisplayCards[i].canvasGroup.alpha = 0f;
        }
    }

    // Set our secondsPerMana for our manaTimer.
    public void ResetManaTimer()
    {
        // Set our secondsPerMana.
        // Both good and evil divide the base speed by the current star's mana scaling.
        // Evil also reduces their seconds per mana by 10% per planet index.
        // Note: Planet counts must not reach 10! Or we'll divide by 0 and break everything.
        if (good)
            secondsPerMana = DM.I.secondsPerMana / StarManager.I.currentStar.goodManaScaling;
        else
            secondsPerMana = DM.I.secondsPerMana / StarManager.I.currentStar.evilManaScaling * (1f - 0.1f * StarManager.I.planetIndex);

        // Difficulty.
        if (MainMenu.I.difficulty < 0 && good)
            secondsPerMana *= Mathf.Pow(0.87f, MainMenu.I.difficulty);
        if (MainMenu.I.difficulty > 0 && !good)
            secondsPerMana *= Mathf.Pow(0.87f, -MainMenu.I.difficulty);

        // Set mana timer.
        manaTimer = secondsPerMana;
    }

    public void DrawStartingHand()
    {
        // Draw 5 cards.
        for (int i = 0; i < 5; i ++)
        {
            // Hide each card to begin with, then reveal them one by one.
            // Note: Drawing replacement cards is handled in CardInHand.
            hand[i].Hide(0.1f + i * 0.1f);
        }
    }

    // + Running the game

    // Fixed update.
    void FixedUpdate()
    {
        // Wait for battle.
        if (MenuManager.I.currentMenu != "Battle") return;

        // Tutorial
        if (!good && DM.I.gameMode == "Tutorial") return;

        // + Signature Cards
        // Loop through each signature card.
        for (int i = 0; i < signatureCards.Count; i++)
        {
            // Count down timer.
            signatureTimers[i] -= Time.fixedDeltaTime;

            // Get percent cooled down.
            float percent = 1f - (signatureTimers[i] / signatureCooldowns[i]);

            // Set the opacity of the displayed signature card.
            signatureDisplayCards[i].canvasGroup.alpha = percent;

            // Time to play our signature card?
            if (signatureTimers[i] <= 0f)
            {
                // Reset timer.
                signatureTimers[i] = signatureCooldowns[i];

                // Get the card to play's name.
                string cardName = signatureCards[i];

                // Auto play the card.
                AutoPlayCard(cardName, true);
            }
        }

        // + Powers
        powerChargeTimer -= Time.fixedDeltaTime;

        if (powerChargeTimer <= 0f)
        {
            // Gain a power charge.
            powerCharges++;

            // Reset power charge timer.
            powerChargeTimer = powerChargeTime;
        }
            

        // + Mana

        // Count down mana timer.
        manaTimer -= Time.fixedDeltaTime;

        // Mana time?
        if (manaTimer <= 0f)
        {
            // Gain mana!
            GenerateMana();
            
            // Reset mana timer.
            manaTimer = secondsPerMana;
        }

        // + Auto Pilot
        if (autoPilot)
            AutoPilot();
    }

    // Get the other leader.
    public Leader GetOpposingLeader()
    {
        if (good)
            return DM.I.evilLeader;
        else
            return DM.I.goodLeader;
    }

    // + Drawing cards
    // Draw a card, into the given slot in your hand.
    public void DrawCard(int index)
    {
        // Get the cardInHand.
        CardInHand cardInHand = hand[index];

        // Card name
        string cardName = "Moose";

        // Have ye run out of cards?
        if (deck.Count == 0)
        {
            // Reshuffle deck.
            deck = Utility.Shuffle(decklist);

            // Increase seconds per mana.
            secondsPerMana *= 1.13f;
        }

        // Draw the top card off your deck.
        cardName = Utility.Pop(deck);

        // Load the card into your hand!
        cardInHand.LoadCard(cardName);
    }

    // Discard a card.
    public void Discard(int index)
    {
        // Get the card in hand.
        CardInHand cardInHand = hand[index];

        // Throw the card in the trash.
        cardInHand.Throw(UI.I.trashCan.transform.position);

        // Deselect card.
        if (cardInHand == InputBattle.I.selectedCard)
            InputBattle.I.selectedCard.Deselect();
    }

    // + Playing cards

    // Attempt to play a card from our hand to the given tile, using index to decide which card.
    // Returns true if the card was able to be played.
    // Returns false if the card was unable to be played. E.g:
    // - No card available.
    // - Insufficient mana.
    // - Invalid location.
    public bool AttemptPlayCard(int index, Tile tile)
    {
        // Check if the index is beyond our hand size.
        if (index >= hand.Count)
            return false;

        // Get our card in hand.
        CardInHand cardInHand = hand[index];

        // Check if we have a card available.
        if (cardInHand == null || cardInHand.hideTimer > 0f)
            return false;

        // Get the card from the grimoire.
        Card card = DM.I.Grimoire(cardInHand.myName);

        // Check if we have enough mana.
        if (mana < card.manaCost)
            return false;

        // Check card type to see if the tile is valid.
        if (card.cardType == "Spell")
        {
            // Spells may be played anywhere!
            // if (IsEnemyTerritory(tile))
            //     return false;
        }
        else
        {
            // Units, structures, and equipment must be played in your territory.
            if (!IsOurTerritory(tile))
                return false;

            // Structures may not be played on yer base.
            if (card.cardType == "Structure" && tile.structure != null && tile.structure.role == "Base")
                return false;
        }

        // Validity checks passed!

        // Spend mana!
        mana -= card.manaCost;

        // Play the card!
        PlayCard(index, tile);

        // Deselect card.
        if (cardInHand == InputBattle.I.selectedCard)
            InputBattle.I.selectedCard.Deselect();

        // Return successful.
        return true;
    }

    // Play a card from our hand to the given tile.
    // Note: Validity is checked already in AttemptPlayCard.
    public void PlayCard(int index, Tile tile)
    {
        // Get the card in hand.
        CardInHand cardInHand = hand[index];

        // Spawn the unit corresponding to the selected card.
        Unit newUnit = SpawnUnit(cardInHand.myName, tile);

        // Throw card toward unit.
        cardInHand.Throw(newUnit);

        // Remove card from hand, drawing a new card after 1 second.
        // Unless the card is cursed, in which case it takes half the deploy time instead.
        if (newUnit.keywords.Contains("Cursed"))
            cardInHand.Hide(newUnit.deployTime / 2f);
        else
            cardInHand.Hide(1f);

        // Activate!
        newUnit.gameObject.SetActive(true);
    }

    // Play one of our signature cards.
    public void PlaySignatureCard(string cardName, Tile tile)
    {
        // Get card.
        Card card = DM.I.Grimoire(cardName);

        // Get level.
        int level = 1;

        if (good && MainMenu.I.difficulty < 0)
            level = -MainMenu.I.difficulty;

        if (!good && MainMenu.I.difficulty > 0)
            level = MainMenu.I.difficulty;

        // Spawn the unit.
        Unit newUnit = SpawnUnit(cardName, tile, level);

        // Return here if we failed to play a card for whatever reason.
        if (newUnit == null) return;

        // Get index
        int index = signatureCards.IndexOf(cardName);

        // Throw card into play.
        signatureDisplayCards[index].Throw(newUnit);

        // Activate!
        newUnit.gameObject.SetActive(true);
    }

    // Spawn a new Unit.
    // Note: In this case Unit refers to the class which includes all card types: Units, Structures, Items, and Spells.
    // Used when playing a card, when production buildings produce, when leader abilities play free cards, etc...
    public Unit SpawnUnit(string unitName, Tile tile, int level = 1, float deployTime = -1)
    {
        // Null check.
        if (tile == null) return null;

        // Get the unit's card.
        Card card = DM.I.Grimoire(unitName);

        // Get the progenitor for the card.
        Unit progenitor = Progenitors.I.GetProgenitor(card);

        // Instantiate a new copy of the unit, as a child of this leader.
        Unit newUnit = Object.Instantiate(progenitor, transform);

        // Set name.
        newUnit.myName = unitName;

        // Get unit's position offset (i.e. how far above the ground it stands).
        float offset = progenitor.transform.position.y % 1f;
        if (offset >= 0.5f)
            offset = 1 - offset;

        // Modify offset by a slight random factor, so stacked units can be seen.
        if (newUnit.cardType != "Structure")
            offset += Random.Range(-0.1f, 0.1f);

        // Get position.
        // (also offset horizontally by 0.5f to spawn in the center of the tile)
        Vector3 position = tile.transform.position + new Vector3 (0.5f, offset, 0);

        // Move unit into position.
        newUnit.transform.position = position;

        // Remember our lane.
        newUnit.laneIndex = tile.y;

        // Set current tile.
        newUnit.currentTile = tile;

        // Set alignment.
        newUnit.good = good;

        // Evil is always aggressive!
        if (!good)
            newUnit.aggression = 1;

        // Set direction.
        if (good)
            newUnit.SetDirection(1);
        else
            newUnit.SetDirection(-1);

        // Hide (to deploy in).
        Utility.SetOpacity(newUnit.spriteRenderer, 0f);

        // + Level up?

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

        // Add slight variance to range so units don't stack up so much.
        newUnit.range = newUnit.range * Random.Range(0.9f, 1.1f);

        // Set deploy time.
        if (deployTime > 0)
            newUnit.deployTimer = deployTime;
        else
            newUnit.deployTimer = newUnit.deployTime;

        // OnPlayed triggers.
        OnPlayed(newUnit);

        // + Structures
        if (card.cardType == "Structure")
        {
            // Check if tile is available.
            if (tile.structure == null)
            {
                // Tile is available!
                tile.structure = newUnit;
            }
        }

        // + Items
        // If card is an item, remember it in our list of items.
        if (card.cardType == "Item")
            items.Add(newUnit);

        // Activate!
        newUnit.gameObject.SetActive(true);

        // Track card type played.
        if (newUnit.cardType == "Unit") unitsPlayed++;
        if (newUnit.cardType == "Spell") spellsPlayed++;
        if (newUnit.cardType == "Item") itemsPlayed++;
        if (newUnit.cardType == "Structure") structuresPlayed++;

        // SFX.
        DJ.I.PlaySound("Deploying", transform.position);

        // Return.
        return newUnit;
    }

    // Called when this leader plays a card.
    public void OnPlayed(Unit cardPlayed)
    {
        // + Leader Stats
        // Avalon:
        // +30% speed
        if (homeStar.myName == "Avalon")
            cardPlayed.speed *= 1.3f;

        // Bedegraine
        // +30% health
        if (homeStar.myName == "Bedegraine")
        {
            cardPlayed.maxHealth *= 1.3f;
            cardPlayed.currentHealth *= 1.3f;
        }

        // Sarras:
        // +30% vision
        if (homeStar.myName == "Sarras")
            cardPlayed.vision *= 1.3f;

        // Orkney:
        // +30% damage
        if (homeStar.myName == "Orkney")
            cardPlayed.damage *= 1.3f;

        // Logres:
        // -30% speed
        // +30% health
        // +30% damage
        // +30% size
        if (homeStar.myName == "Logres")
        {
            cardPlayed.speed *= 0.7f;
            cardPlayed.maxHealth *= 1.3f;
            cardPlayed.currentHealth *= 1.3f;
            cardPlayed.damage *= 1.3f;
            cardPlayed.transform.localScale *= 1.3f;
        }

        // Gorr:
        // -30% health
        // -30% size
        // +30% speed
        // +30% vision
        // +30% range
        if (homeStar.myName == "Gorr")
        {
            cardPlayed.maxHealth *= 0.7f;
            cardPlayed.currentHealth *= 0.7f;
            cardPlayed.speed *= 1.3f;
            cardPlayed.vision *= 1.3f;
            cardPlayed.range *= 1.3f;
            cardPlayed.transform.localScale *= 0.7f;
        }

        // Corbenic:
        // +2 armor
        if (homeStar.myName == "Corbenic")
            cardPlayed.armor += 2;

        // Lyonesse of the Lakes:
        // -2s deploy time in the river
        // -1s deploy time adjacent to river
        if (homeStar.myName == "Lyonesse of the Lakes")
        {
            // Check if we're in the river.
            if (cardPlayed.laneIndex == 2)
                cardPlayed.deployTime -= 2f;
            else if (cardPlayed.laneIndex == 1 || cardPlayed.laneIndex == 3)
                cardPlayed.deployTime -= 1f;

            // Minimum of 1.
            if (cardPlayed.deployTime < 1)
                cardPlayed.deployTime = 1;
        }

        // Dolorous Gard:
        // -1 mana cost
        // if (homeStar.myName == "Dolorous Gard")
        //     mana++;

        // + Keywords
        // Damned: Leader loses life equal to the card's mana cost.
        if (cardPlayed.keywords.Contains("Damned"))
            LoseHealth(cardPlayed.manaCost);

        // Chaotic: Deploy time varies
        if (cardPlayed.keywords.Contains("Chaotic"))
            cardPlayed.deployTime *= Random.Range(1f, 2f);
    }

    // + Territory
    // Returns true if the given unit is in our territory.
    public bool IsInOurTerritory(Unit unit)
    {
        // Return false for null units.
        if (unit == null) return false;

        // Return false if unit's current tile is null.
        // Note: This shouldn't really happen except for brief moments maybe?
        if (unit.currentTile == null) return false;

        // Check claim.
        if (good)
            return unit.currentTile.claim > 0;
        else
            return unit.currentTile.claim < 0;
    }

    // Returns true if the given unit is in our enemy's territory.
    public bool IsInEnemyTerritory(Unit unit)
    {
        if (good)
            return DM.I.evilLeader.IsInOurTerritory(unit);
        else
            return DM.I.goodLeader.IsInOurTerritory(unit);
    }

    // Returns true if the given tile is part of our territory.
    public bool IsOurTerritory(Tile tile)
    {
        if (good)
            return tile.claim > 0;
        else
            return tile.claim < 0;
    }

    // Returns true if the given tile is part of our enemy's territory.
    public bool IsEnemyTerritory(Tile tile)
    {
        if (good)
            return DM.I.evilLeader.IsOurTerritory(tile);
        else
            return DM.I.goodLeader.IsOurTerritory(tile);
    }

    // Claim tiles.
    public void ClaimTiles(Tile tile, int tilesClaimed)
    {
        // Get direction.
        int direction = 1;
        if (!good) direction = -1;

        // Loop once for each tile claimed.
        for (int i = 0; i < tilesClaimed; i++)
        {
            // Get tile.
            Tile claimedTile = DM.I.GetTile(tile.x + (direction * i), tile.y);

            // Ignore null tiles.
            if (claimedTile == null) continue;

            // Ignore tiles with enemy structures already in them.
            if (claimedTile.structure != null && claimedTile.structure.good != good) continue;

            // Claim tile.
            claimedTile.Claim(direction);
        }
    }

    // Claim what tiles we own in the given row.
    public void ClaimTilesInRow(int row)
    {
        // Get the x coordinate of our furthest out structure.
        int furthestStructureX = GetFurthestStructureX(row);

        // Good.
        if (good)
        {
            // Loop through each tile up to one past our furthest structure, starting from the left.
            for (int i = 0; i < furthestStructureX + 1; i++)
            {
                // Get tile.
                Tile tile = DM.I.GetTile(i, row);

                // Claim.
                tile.Claim(1);
            }
        }
        // Evil.
        else
        {
            // Loop through each tile up to one past our furthest structure, starting from the right.
            for (int i = DM.I.gridWidth - 1; i >= furthestStructureX - 1; i--)
            {
                // Get tile.
                Tile tile = DM.I.GetTile(i, row);

                // Claim.
                tile.Claim(-1);
            }
        }
    }

    // Lose claim of tiles in the row of the given tile.
    // Called when a structure dies.
    public void LoseClaim(Tile lostTile)
    {
        // Get the x coordinate of our furthest out structure.
        int furthestStructureX = GetFurthestStructureX(lostTile.y);

        // Good.
        if (good)
        {
            // Loop through each tile, starting 2 after our furthest out tile.
            for (int i = furthestStructureX + 2; i < DM.I.gridWidth; i++)
            {
                // Get tile.
                Tile tile = DM.I.GetTile(i, lostTile.y);

                // Unclaim, if claimed.
                if (tile.claim > 0)
                    tile.Claim(0);
            }
        }

        // Evil.
        if (!good)
        {
            // Loop through each tile, starting 2 after our furthest out tile.
            for (int i = furthestStructureX - 2; i >= 0; i--)
            {
                // Get tile.
                Tile tile = DM.I.GetTile(i, lostTile.y);

                // Unclaim, if claimed.
                if (tile.claim < 0)
                    tile.Claim(0);   
            }
        }
    }

    // Get the x coordinate of our furthest out structure in the given lane.
    public int GetFurthestStructureX(int row)
    {
        if (good)
        {
            // Good.
            // Loop through each tile from right to left.
            for (int i = DM.I.gridWidth - 1; i >= 0; i--)
            {
                // Get tile.
                Tile tile = DM.I.GetTile(i, row);

                // Structure?
                if (tile.structure != null && tile.structure.good == good)
                    return i;
            }
        } else {
            // Evil.
            // Loop through each tile from left to right.
            for (int i = 0; i < DM.I.gridWidth; i++)
            {
                // Get tile.
                Tile tile = DM.I.GetTile(i, row);

                // Structure?
                if (tile.structure != null && tile.structure.good == good)
                    return i;
            }
        }

        // Should not reach here, as we should always find our base structures at least.
        return -1;
    }

    // Returns true if the given tile is visible by at least one of our units.
    public bool IsTileVisible(Tile tile)
    {
        // Look through each one of our units
        List<Unit> units = GetAllUnits();
        foreach (Unit unit in units)
        {
            // Get their distance.
            float distance = Vector3.Distance(unit.transform.position, tile.transform.position);

            // Compare with their vision.
            if (distance <= unit.vision)
                return true;
        }

        // No units were close enough to see this tile, return false.
        return false;
    }

    // + Units
    // Get a list of all our units.
    public List<Unit> GetAllUnits()
    {
        if (good)
            return DM.I.GetAllGoodUnits();
        else
            return DM.I.GetAllEvilUnits();
    }

    // Sell a structure.
    public void Sell(Unit structure)
    {
        // Demolish structure.
        structure.BeginDying();

        // Regain half of the structure's cost.
        int manaGained = structure.manaCost / 2;

        // Dwarves regain full mana when selling structures.
        if (homeStar.myName == "Bedegraine")
            manaGained = structure.manaCost;

        // Structures below half health sell for half.
        if (structure.currentHealth / structure.maxHealth < 0.5f)
            manaGained /= 2;

        // Gain mana.
        GatherMana(manaGained, structure);
    }

    // + Mana
    
    // Generate a mana, with feedback at the location of the given unit.
    public void GenerateMana(int m = 1, Unit locationUnit = null)
    {
        // Increase mana.
        mana += m;

        // Track mana generated.
        manaGenerated += m;

        // Feedback for player.
        if (good && locationUnit != null)
            GlobalUI.I.CreatePopup("Mana", locationUnit.transform.position, m);
    }

    // Gather a mana.
    public void GatherMana(int m = 1, Unit locationUnit = null)
    {
        // Increase mana.
        mana += m;

        // Track mana gathered.
        manaGathered += m;

        // Feedback for player.
        if (good && locationUnit != null)
            GlobalUI.I.CreatePopup("Mana", locationUnit.transform.position, m);
    }


    // Gain power charges.
    public void GainPower(float power = 1f, Unit locationUnit = null)
    {
        // Feedback for player.
        if (good && locationUnit != null)
            GlobalUI.I.CreatePopup("Power", locationUnit.transform.position, power);

        // Full charges?
        while (power > powerChargeTime)
        {
            // Gain charge.
            powerCharges++;

            // Decrease by power charge time.
            power -= powerChargeTime;
        }

        // Complete a charge.
        if (power > powerChargeTimer)
        {
            // Gain charge.
            powerCharges++;

            // Decrease by power charge timer.
            power -= powerChargeTimer;

            // Reset power charge timer.
            powerChargeTimer = powerChargeTime;
        }

        // Partial charge
        powerChargeTimer -= power;
    }

    // + Health
    // Lose health.
    // Used whenever a unit deals damage to this leader.
    public void LoseHealth(float healthLost, Unit source = null)
    {
        // + Personality
        // Gain fear.
        fear += Mathf.CeilToInt(healthLost / 10f);

        // Opposing leader gains aggression.
        GetOpposingLeader().aggression += Mathf.CeilToInt(healthLost / 10f);

        // + Lancelot
        if (myName == "Lancelot" && source != null)
        {
            // Lose health.
            LoseHealth(source.currentHealth);

            // Charm (without healing).
            source.ChangeSides(false);
        }

        // Think faster when damaged.
        thinkTimer = 0f;

        // Lose health.
        currentHealth -= healthLost;

        // Set health for vital units.
        foreach (Unit unit in vitalUnits)
        {
            unit.currentHealth = currentHealth;
        }

        // Defeat?
        if (currentHealth <= 0f)
        {
            // Set health cleanly to 0.
            currentHealth = 0;

            // When a good leader dies, that's a loss!
            // When an evil leader dies, that's a win!
            if (good)
                DM.I.GameOver(false);
            else
                DM.I.GameOver(true);
        }
    }

    // Gain health.
    public void GainHealth(float healthGained)
    {
        // Track healing.
        healingDone += healthGained;

        // Gain health.
        currentHealth += healthGained;

        // Max health.
        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

        // Set health for vital units.
        foreach (Unit unit in vitalUnits)
        {
            unit.currentHealth = currentHealth;
        }
    }

    // Set health.
    // Used at the beginning of the game to initialize starting health.
    public void SetHealth(int newHealth)
    {
        // Set our health.
        currentHealth = newHealth;

        // Set health for vital units.
        foreach (Unit unit in vitalUnits)
        {
            unit.maxHealth = newHealth;
            unit.currentHealth = newHealth;
        }
    }

    // + Remember the dead.
    public bool MVP(Unit unit)
    {
        // Get score.
        int score = MVPScore(unit);

        // New MVP?
        if (score > MVPScore(mvpCandidate))
        {
            // Load unit.
            mvpCandidate.LoadUnit(unit);

            // Return.
            return true;
        } else {
            return false;
        }
    }

    // MVP!
    public int MVPScore(Unit unit)
    {
        // Initialize.
        int score = 0;

        // Add mana.
        score += unit.manaGathered;

        // Add damage dealt.
        score += Mathf.RoundToInt(unit.damageDealt / 100f);

        // Add kills.
        score += unit.kills;

        // Add tiles traveled.
        // score += unit.tilesTraveled;

        // Return.
        return score;
    }

    // + Deck
    // Generate a random deck.
    public void RandomizeDeck(int powerLevel = 0)
    {
        // Get leader bio.
        LeaderBio leaderBio = MainMenu.I.leaderBios[myName];

        // Get list of available cards.
        List<string> cards = leaderBio.UnlockedCards(StarManager.I.planetIndex, good);

        // Clear deck.
        decklist.Clear();

        // Roll deck size.
        int deckSize = Random.Range(1, 12 + Mathf.Max(2, powerLevel));

        // Loop once for each card.
        for (int i = 0; i < deckSize; i++)
        {
            // Roll random card.
            int index = Random.Range(0, cards.Count);
            string card = cards[index];

            // Get random level.
            int level = Constance.I.RandomLevel(powerLevel);

            // Add level to name.
            card = "Level " + level + " " + card;

            // Add to deck.
            decklist.Add(card);
        }

        // Set deck equal to decklist.
        deck = decklist;
    }
}
