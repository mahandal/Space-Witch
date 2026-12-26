using UnityEngine;
using System.Collections.Generic;

public class LeaderBio : MonoBehaviour
{
    [Header("Leader Bio")]
    // Can ye play as this leader?
    public bool playable = false;

    // Which star this leader calls home.
    public Star homeStar;

    // The leader's name.
    public string myName;

    // The leader's description.
    [TextArea(10, 30)]
    public string description;

    // The description of the leader's passive ability.
    [TextArea(5, 30)]
    public string statsDescription;

    [Header("Personality")]
    public int aggression = 30;
    public int fear = 30;
    public int greed = 30;
    public int chaos = 10;

    [Header("Explore")]
    // The unit this leader plays as.
    public string leaderUnit;

    [Header("Power")]
    // The description of the leader's active ability.
    [TextArea(5, 30)]
    public string abilityDescription;

    // The number of seconds it takes to charge a use of this hero's power.
    public float powerChargeTime = 13f;

    [Header("Signature Cards")]
    // This leader's signature cards.
    public List<string> signatureCards = new List<string>();

    // A list of cooldowns for this leader's signature cards.
    public List<float> signatureCooldowns = new List<float>();

    [Header("Cards")]
    // Card collection connecting with stored data in json.
    public CardCollection cardCollection;

    // This leader's tier one cards.
    public List<string> t1_cards = new List<string>();

    // This leader's tier two cards.
    public List<string> t2_cards = new List<string>();

    // This leader's tier three cards.
    public List<string> t3_cards = new List<string>();

    // This leader's tier four cards.
    public List<string> t4_cards = new List<string>();

    // This leader's tier five cards.
    public List<string> t5_cards = new List<string>();


    // + Initialization
    // Start
    void Start()
    {
        // Connect with main menu's dictionary of leader bios.
        MainMenu.I.leaderBios[myName] = this;

        // Load card collection.
        if (playable)
            cardCollection = SaveData.LoadCardCollection(myName);
    }

    // + Cards
    // Get which tier the given card is for this leader.
    // Returns -1 if the card is not in any tier.
    public int GetTier(Unit unit)
    {
        // Find tier of unit for leader.
        int tier = -1;

        if (t1_cards.Contains(unit.GetBaseName())) tier = 1;
        if (t2_cards.Contains(unit.GetBaseName())) tier = 2;
        if (t3_cards.Contains(unit.GetBaseName())) tier = 3;
        if (t4_cards.Contains(unit.GetBaseName())) tier = 4;
        if (t5_cards.Contains(unit.GetBaseName())) tier = 5;

        // Return!
        return tier;
    }
    // Return a list of this leader's unlocked cards.
    // Combine tier lists up to the given tier.
    // Note: Input parameter tminusone is 0 indexed, whereas tiers are 1-indexed.
    public List<string> UnlockedCards(int tminusone = 4, bool good = true)
    {
        // Initialize list.
        List<string> cardList = new List<string>();

        // Non check.
        if (tminusone < 0) return cardList;

        // Tier one.
        if (tminusone >= 0) cardList.AddRange(t1_cards);

        // Tier two.
        if (tminusone >= 1) cardList.AddRange(t2_cards);

        // Tier three.
        if (tminusone >= 2) cardList.AddRange(t3_cards);

        // Tier four.
        if (tminusone >= 3) cardList.AddRange(t4_cards);

        // Tier five!
        if (tminusone >= 4) cardList.AddRange(t5_cards);

        // Good looks through cardList for unlocked cards.
        if (good)
        {
            List<string> returnList = new List<string>();
            foreach (string s in cardList)
            {
                if (cardCollection.unlockedCards.Contains(s))
                    returnList.Add(s);
            }

            // If no cards are available, default to goblin urchins.
            if (returnList.Count == 0)
                returnList.Add("Goblin Urchin");

            // Return.
            return returnList;
        } else {
            // Evil returns full card list.
            return cardList;
        }    
    }


    // Return a list of this leader's cards.
    public List<string> AllCards(int tminusone = 4)
    {
        // Initialize list.
        List<string> cardList = new List<string>();

        // Non check.
        if (tminusone < 0) return cardList;

        // Tier one.
        if (tminusone >= 0) cardList.AddRange(t1_cards);

        // Tier two.
        if (tminusone >= 1) cardList.AddRange(t2_cards);

        // Tier three.
        if (tminusone >= 2) cardList.AddRange(t3_cards);

        // Tier four.
        if (tminusone >= 3) cardList.AddRange(t4_cards);

        // Tier five!
        if (tminusone >= 4) cardList.AddRange(t5_cards);

        // Return!
        return cardList;  
    }
}
