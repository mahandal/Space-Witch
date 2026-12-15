using UnityEngine;
using System.Collections.Generic;

public class Planet : MonoBehaviour
{
    [Header("Cards")]
    // A list of the cards that are local to this planet.
    // Used for local pack generation.
    // TBD: Add to evil decks?
    public List<string> cards;

    [Header("Planet")]
    // This planet's name.
    public string myName;

    // Which song plays at this planet.
    public string themeSong = "Bimblebrook";

    // Which evil leader ye fight at this planet.
    public string villain = "Morgause le Fey";

    // How long ye need to survive in battle on this planet to earn victory.
    public float timeLimit = 60f;

    // This planet's description.
    [TextArea(10, 30)]
    public string description;

    // This planet's list of cards ye may choose from to add to your deck.
    // public List<string> availableCards;

    // The flight map used to get here.
    public FlightMap flightMap;

    // This planet's tilemap shown for its big battle.
    public GameObject battleMap;

    // This planet's explore map.
    public GameObject exploreMap;

    // Where the player starts on this planet's explore map.
    public Transform exploreStart;
}
