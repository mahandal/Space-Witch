using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

// Yer grimoire manages yer card collection.
// Unlock, favorite, and hide cards here.
public class Grimoire : MonoBehaviour
{
    [Header("Mini-Cards")]
    // The mini cards in the middle.
    public List<MiniCard> minicards;

    // The index of the currently selected card.
    public int selectedCardIndex = -1;

    // The name of the currently selected card.
    public string selectedCardName = "";

    // The index of the current page.
    public int pageIndex = 0;

    [Header("Cards")]
    // A list of all the cards we are currently looking at.
    // (Including other pages!)
    public List<string> cards;

    [Header("Buttons")]
    // The button taking you to the previous page of cards.
    public Button previousPage;

    // The button taking you to the next page of cards.
    public Button nextPage;

    // Parent object of the buttons that show up when ye select a card.
    public GameObject selectedParent;

    // The button to learn a card.
    public Button learnButton;

    // The button to forget a card.
    public Button forgetButton;

    [Header("Stardust")]
    // The amount of stardust ye'll either gain or lose for learning or forgetting the selected card.
    public int stardustChange = 0;

    // Text object for yer stardust count.
    public TMP_Text stardustText;

    // Text object for stardust cost.
    public TMP_Text stardustCost;

    // Text object for stardust refund.
    public TMP_Text stardustRefund;

    [Header("Choose Hero")]
    // The portrait of yer currently selected hero.
    public Image heroPortrait;

    // Parent object of the choose hero screen.
    public GameObject chooseHeroScreen;

    // Singleton
    public static Grimoire I;

    // + Initialization
    public void Initialize()
    {
        // Singleton.
        I = this;

        // Hide what should not be.
        chooseHeroScreen.SetActive(false);
    }

    // Open the Grimoire.
    public void OpenGrimoire()
    {
        // SFX
        DJ.I.PlaySound("Snap");

        // Deselect.
        Deselect();

        // Pull hero from skirmish settings.
        B_ChooseHero(MainMenu.I.skirmishHero);

        // Load first page.
        LoadFirstPage();

        // Reset stardust count.
        stardustText.text = "0";

        // Enable game object.
        gameObject.SetActive(true);
    }

    // Load the first page of cards.
    public void LoadFirstPage()
    {
        // + Card list
        // Get leader bio.
        LeaderBio bio = MainMenu.I.leaderBios[MainMenu.I.skirmishHero];

        // Get card list.
        cards = bio.AllCards();

        // + Load mini cards.
        // Set page index to 0.
        pageIndex = 0;

        // Load cards.
        LoadCards();  
    }

    // Load the mini-cards in the middle.
    public void LoadCards()
    {
        // Get current card collection.
        CardCollection cardCollection = CardCollection.Get(MainMenu.I.skirmishHero);

        // Loop through each mini card.
        for (int i = 0; i < minicards.Count; i++)
        {
            // Use page index to access pages beyond the first.
            int cardIndex = i + (pageIndex * minicards.Count);

            // Check if there is a card to load.
            if (cardIndex < cards.Count)
            {
                // Get card name.
                string cardName = cards[cardIndex];

                // Load card.
                minicards[i].LoadCard(cardName);

                // Check if card is unlocked.
                bool isUnlocked = cardCollection.unlockedCards.Contains(cardName);

                // Locked cards are faded out.
                if (isUnlocked)
                    minicards[i].canvasGroup.alpha = 1f;
                else
                    minicards[i].canvasGroup.alpha = 0.5f;

                // Reveal card.
                minicards[i].gameObject.SetActive(true);
            } else {
                // Hide card.
                minicards[i].gameObject.SetActive(false);
            }
        }

        // Next/Previous page buttons
        RevealPageButtons();
    }

    // + Activity
    void Update()
    {
        // Right click deselects.
        if (Mouse.current.rightButton.wasPressedThisFrame)
            Deselect();

        // Escape also deselects.
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
            Deselect();
    }

    void FixedUpdate()
    {
        // Stardust
        Utility.IncrementText(stardustText, SaveData.I.stardust);
    }

    // Deselect
    public void Deselect()
    {
        // Reset selected card.
        if (selectedCardIndex >= 0)
            minicards[selectedCardIndex].Unhighlight();
        selectedCardIndex = -1;
        selectedCardName = "";
        selectedParent.SetActive(false);
    }

    // Reveal or hide the previous page and next page buttons, depending on if we have enough cards to use them.
    public void RevealPageButtons()
    {
        // + Previous
        // Can't go back from the first page.
        if (pageIndex == 0)
            previousPage.gameObject.SetActive(false);
        else
            previousPage.gameObject.SetActive(true);

        // + Next
        // To use the next page button, you need at least this many cards.
        int cardsNeeded = (pageIndex + 1) * minicards.Count + 1;

        if (cards.Count >= cardsNeeded)
            nextPage.gameObject.SetActive(true);
        else
            nextPage.gameObject.SetActive(false);
    }

    // + Stardust costs
    public int GetStardustCost(Unit unit)
    {
        // Get leader bio.
        LeaderBio leaderBio = MainMenu.I.leaderBios[MainMenu.I.skirmishHero];

        // Get tier of unit.
        int tier = leaderBio.GetTier(unit);

        // Tier costs:
        // Tier 1:   250
        // Tier 2:   500
        // Tier 3:  1500
        // Tier 4:  5000
        // Tier 5: 25000
        if (tier == 1) return 250;
        if (tier == 2) return 500;
        if (tier == 3) return 1500;
        if (tier == 4) return 5000;
        if (tier == 5) return 25000;

        // No tier, invalid card. Shouldn't happen!
        return 0;
    }

    // + Buttons

    // Open the screen to choose which hero yer choosing cards fer.
    public void B_OpenHeroScreen()
    {
        // SFX
        DJ.I.PlaySound("Snap");

        // Open hero screen.
        chooseHeroScreen.SetActive(true);
    }

    // Choose a hero!
    public void B_ChooseHero(string heroName)
    {
        // SFX
        DJ.I.PlaySound("Snap");

        // Set current hero.
        MainMenu.I.skirmishHero = heroName;

        // Load hero portrait.
        Utility.LoadImage(heroPortrait, "Leaders/" + heroName);

        // Go to the first page for this hero.
        LoadFirstPage();

        // Close hero screen.
        B_CloseHeroScreen();
    }

    // Close the choose hero screen.
    public void B_CloseHeroScreen()
    {
        // SFX
        DJ.I.PlaySound("Snap");

        // Close hero screen.
        chooseHeroScreen.SetActive(false);
    }

    // Unlock the currently selected card.
    public void B_Learn()
    {
        // Null check.
        if (selectedCardName == "") return;

        // Get leader bio.
        LeaderBio leaderBio = MainMenu.I.leaderBios[MainMenu.I.skirmishHero];

        // Avoid adding card twice.
        if (leaderBio.cardCollection.unlockedCards.Contains(selectedCardName)) return;

        // Check if ye've enough stardust.
        if (SaveData.I.stardust < stardustChange)
        {
            DJ.I.PlaySound("Meep Merp");
            return;
        }

        // Spend stardust.
        SaveData.I.stardust -= stardustChange;

        // SFX
        DJ.I.PlaySound("Snap 2");

        // Unlock card.
        leaderBio.cardCollection.unlockedCards.Add(selectedCardName);

        // Save.
        SaveData.I.SaveGame();

        // Re-load cards.
        LoadCards();

        // Re-select.
        SelectCard(selectedCardIndex);
    }

    // Lock the currently selected card.
    public void B_Forget()
    {
        // Null check.
        if (selectedCardName == "") return;

        // Get leader bio.
        LeaderBio leaderBio = MainMenu.I.leaderBios[MainMenu.I.skirmishHero];

        // Avoid forgetting twice.
        if (!leaderBio.cardCollection.unlockedCards.Contains(selectedCardName)) return;

        // Refund stardust!
        SaveData.I.stardust += stardustChange;

        // SFX
        DJ.I.PlaySound("Snap 2");

        // Lock card.
        leaderBio.cardCollection.unlockedCards.Remove(selectedCardName);

        // Save.
        SaveData.I.SaveGame();

        // Clear selection.
        Deselect();

        // Re-load card.
        LoadCards();
    }

    // Select the mini card at the given index.
    // Called when ye click on a card.
    public void SelectCard(int index)
    {
        // SFX
        DJ.I.PlaySound("Snap");

        // Deselect previous card.
        Deselect();

        // Set selected card index.
        selectedCardIndex = index;

        // Set card name.
        selectedCardName = minicards[index].nameText.text;

        // Get card's progenitor.
        Unit progenitor = Progenitors.I.GetProgenitor(selectedCardName);

        // Remember how much stardust this card costs.
        stardustChange = GetStardustCost(progenitor);

        // Reveal buttons.
        LeaderBio leaderBio = MainMenu.I.leaderBios[MainMenu.I.skirmishHero];
        bool cardUnlocked = leaderBio.cardCollection.unlockedCards.Contains(selectedCardName);
        
        if (cardUnlocked)
        {
            // Unlocked cards.
            stardustRefund.text = stardustChange.ToString();
            learnButton.gameObject.SetActive(false);
            forgetButton.gameObject.SetActive(true);
        } else {
            // Locked cards.
            stardustCost.text = stardustChange.ToString();
            learnButton.gameObject.SetActive(true);
            forgetButton.gameObject.SetActive(false);
        }
        selectedParent.SetActive(true);

        // Highlight
        minicards[selectedCardIndex].Highlight();
    }

    // Inspect the currently selected card.
    public void B_Inspect()
    {
        // SFX
        DJ.I.PlaySound("Snap");

        // Open inspection screen.
        Inspection.I.InspectCard(selectedCardName);
    }

    // Go back to the main menu.
    public void B_Back()
    {
        // SFX
        DJ.I.PlaySound("Snap");

        // Close grimoire.
        gameObject.SetActive(false);
    }

    // Go to the next page of cards.
    public void B_NextPage()
    {
        // Can't go forward past the last page.
        int cardsNeeded = (pageIndex + 1) * minicards.Count;

        if (cardsNeeded > cards.Count) return;

        // SFX
        DJ.I.PlaySound("Snap");

        // Deselect.
        Deselect();

        // Increment pageIndex.
        pageIndex++;

        // Re-load cards.
        LoadCards();
    }

    // Go to the previous page of cards.
    public void B_PreviousPage()
    {
        // Can't go back from the first page.
        if (pageIndex == 0) return;

        // SFX
        DJ.I.PlaySound("Snap");

        // Deselect.
        Deselect();
        
        // Decrement page index.
        pageIndex--;

        // Re-load cards.
        LoadCards();
    }
}
