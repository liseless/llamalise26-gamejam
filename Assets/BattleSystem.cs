using Unity.VisualScripting;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public enum BattleState { START, PLAYERTURN, ENEMYTURN, PLAYERWON, PLAYERLOST }

public class BattleSystem : MonoBehaviour
{
    public BattleState state;

    // Stats (edit starting values in the Unity Inspector)
    public int playerHealth = 30;
    public int enemyHealth = 30;
    public CardType enemyElement = CardType.EARTH;

    [Range(0f, 1f)]
    public float enemyBiasChance = 0.6f;

    // Cards currently held or placed on the table
    public List<Card> playerHand = new List<Card>();
    public List<Card> playerTable = new List<Card>();
    public List<Card> enemyHand = new List<Card>();
    // Active shields saved from each side's last turn
    // Index matches CardType: 0 = Fire, 1 = Earth, 2 = Water, 3 = Air
    private float[] playerDefence = new float[4];
    private float[] enemyDefence = new float[4];
    // UI references (dragged in via the Unity Inspector)
    public Button[] cardButtons;
    public TMP_Text playerHpText;
    public TMP_Text enemyHpText;

    // Shield UI references
    public Slider playerShieldBar;
    public Slider enemyShieldBar;
    public TMP_Text playerShieldText;
    public TMP_Text enemyShieldText;
    public float maxShieldBar = 20f; // Adjust in Inspector if shields get bigger
    [Header("End of Battle")]
    public string nextSceneName = ""; // Exact scene name, or leave blank to load the next scene in Build Profiles
    public float nextSceneDelay = 1.5f; // Short pause so the player sees 0 HP before switching
    public GameObject restartButton;
    [Header("Card Art")]
    public Sprite fireAttackSprite;
    public Sprite earthAttackSprite;
    public Sprite waterAttackSprite;
    public Sprite airAttackSprite;

    public Sprite fireDefenceSprite;
    public Sprite earthDefenceSprite;
    public Sprite waterDefenceSprite;
    public Sprite airDefenceSprite;
    public bool hideCardText = true;
    // Remembers which of the 5 hand slots are currently selected
    private bool[] selectedSlots = new bool[5];

    // Row = Attacking element, Column = Defending element
    // Order matches CardType: 0 = Fire, 1 = Earth, 2 = Water, 3 = Air
    // Replace the 1.0f placeholders with your real multipliers
    private float[,] modeTruth = {
        //  F     E     W     A   (Defence)
        { 1.0f, 1.0f, 0.5f, 1.5f }, // Fire attack
        { 1.0f, 1.0f, 1.0f, 1.0f }, // Earth attack
        { 1.5f, 1.0f, 1.0f, 0.5f }, // Water attack (1.5x vs Fire defence)
        { 0.5f, 1.0f, 1.5f, 1.0f }  // Air attack
    };

    void Start()
    {
        state = BattleState.START;
        SetupBattle();
        
    }

    void SetupBattle()
    {
        if (restartButton != null)
            restartButton.SetActive(false);

        // Give the player 5 random cards
        for (int i = 0; i < 5; i++)
            {
                Card newCard = CreateRandomCard();
                playerHand.Add(newCard);
                Debug.Log("Player Card " + (i + 1) + ": " + newCard.thisCardType + " " + newCard.thisCardMode + " (" + newCard.modeAmount + ")");
            }

            // Give the enemy 5 random cards
            for (int i = 0; i < 5; i++)
            {
                Card newCard = CreateEnemyCard();
                enemyHand.Add(newCard);

                Debug.Log("Enemy Card " + (i + 1) + ": " + newCard.thisCardType + " " + newCard.thisCardMode + " (" + newCard.modeAmount + ")");

            }

            StartPlayerTurn();
        
    }

        Card CreateRandomCard()
        {
            CardType randomType = (CardType)Random.Range(0, 4); // Picks 0, 1, 2, or 3
            CardMode randomMode = (CardMode)Random.Range(0, 2); // Picks 0 or 1
            int amount = 5; // Keeps strength at 5 while testing

            return new Card(randomType, randomMode, amount);
        }
    Card CreateEnemyCard()
    {
        CardType chosenType;

        if (Random.Range(0f, 1f) < enemyBiasChance)
        {
            chosenType = enemyElement;
        }
        else
        {
            // Keep rolling until we get one of the other 3 elements
            do
            {
                chosenType = (CardType)Random.Range(0, 4);
            } while (chosenType == enemyElement);
        }

        CardMode randomMode = (CardMode)Random.Range(0, 2);
        int amount = 5;

        return new Card(chosenType, randomMode, amount);
    }


    void StartPlayerTurn()
    {
        if (CheckGameEnded())
        {
            EndBattle();
            return; // Stops the method here so the turn doesn't run

        }

        state = BattleState.PLAYERTURN;

        Debug.Log("Player's turn! Waiting for card selection...");

        // Show/enable card selection buttons here, then STOP and wait for input
        UpdateUI();

    }
    Sprite GetCardSprite(Card card)
    {
        bool isAttack = (card.thisCardMode == CardMode.ATTACK);
        switch (card.thisCardType)
        {
            case CardType.FIRE: return isAttack ? fireAttackSprite : fireDefenceSprite;
            case CardType.EARTH: return isAttack ? earthAttackSprite : earthDefenceSprite;
            case CardType.WATER: return isAttack ? waterAttackSprite : waterDefenceSprite;
            case CardType.AIR: return isAttack ? airAttackSprite : airDefenceSprite;
            default: return null;
        }
    }
    // Connect this method to your UI "Submit / End Turn" button in Unity
    // Connect this method to your UI "Submit / End Turn" button in Unity
    // Connect your 5 card buttons to this in Unity, passing 0, 1, 2, 3, or 4
    public void OnCardClicked(int slotIndex)
    {
        if (state != BattleState.PLAYERTURN) return;
        if (slotIndex < 0 || slotIndex >= playerHand.Count) return;

        // Flip between selected and unselected (so you can undo a misclick)
        selectedSlots[slotIndex] = !selectedSlots[slotIndex];
        UpdateUI();
    }

    // Connect your Submit Button to this in Unity
    public void OnSubmitHand()
    {
        if (state != BattleState.PLAYERTURN) return;

        playerTable.Clear();

        // Move every selected card to the table and draw a new one in its place
        for (int i = 0; i < playerHand.Count; i++)
        {
            if (selectedSlots[i])
            {
                playerTable.Add(playerHand[i]);
                playerHand[i] = CreateRandomCard();
                selectedSlots[i] = false;
            }
        }

        int damage = ResolveHand(playerTable, enemyDefence, playerDefence);
        enemyHealth -= damage;

        Debug.Log("Player dealt " + damage + " HP damage! Enemy HP: " + enemyHealth);

        
        playerTable.Clear();
        UpdateUI();

        if (enemyHealth <= 0)
        {
            EndBattle();
            return;
        }

       
        EnemyTurn();
    }

    void UpdateUI()
    {
        if (playerHpText != null)
            playerHpText.text = "Player HP: " + Mathf.Max(0, playerHealth);

        if (enemyHpText != null)
            enemyHpText.text = enemyElement + " Enemy HP: " + Mathf.Max(0, enemyHealth);

        if (playerShieldBar != null)
        {
            playerShieldBar.maxValue = maxShieldBar;
            playerShieldBar.value = GetTotalShield(playerDefence);
        }

        if (enemyShieldBar != null)
        {
            enemyShieldBar.maxValue = maxShieldBar;
            enemyShieldBar.value = GetTotalShield(enemyDefence);
        }

        if (playerShieldText != null)
            playerShieldText.text = FormatShieldText(playerDefence);

        if (enemyShieldText != null)
            enemyShieldText.text = FormatShieldText(enemyDefence);

        for (int i = 0; i < cardButtons.Length; i++)
        {
            if (i >= playerHand.Count || cardButtons[i] == null) continue;

            Card card = playerHand[i];

            Image buttonImage = cardButtons[i].GetComponent<Image>();
            if (buttonImage != null)
            {
                Sprite cardSprite = GetCardSprite(card);
                if (cardSprite != null)
                {
                    buttonImage.sprite = cardSprite;
                    buttonImage.preserveAspect = true;
                }

                Color baseColor = (cardSprite != null) ? Color.white : GetElementColor(card.thisCardType);
                if (selectedSlots[i])
                {
                    baseColor = Color.Lerp(baseColor, Color.black, 0.35f);
                }
                buttonImage.color = baseColor;
            }

            TMP_Text buttonText = cardButtons[i].GetComponentInChildren<TMP_Text>();
            if (buttonText != null)
            {
                if (hideCardText)
                {
                    buttonText.text = "";
                }
                else
                {
                    string status = selectedSlots[i] ? "\n[SELECTED]" : "";
                    buttonText.text = card.thisCardType + "\n" + card.thisCardMode + " (" + card.modeAmount + ")" + status;
                }
            }
        }
    }

    float GetTotalShield(float[] defence)
    {
        float total = 0f;
        for (int i = 0; i < 4; i++)
        {
            total += defence[i];
        }
        return total;
    }

    string FormatShieldText(float[] defence)
    {
        string result = "";
        for (int i = 0; i < 4; i++)
        {
            int rounded = Mathf.RoundToInt(defence[i]);
            if (rounded > 0)
            {
                if (result != "") result += " | ";
                result += (CardType)i + ": " + rounded;
            }
        }
        return result == "" ? "Shield: None" : "Shield: " + result;
    }

    Color GetElementColor(CardType type)
    {
        switch (type)
        {
            case CardType.FIRE: return new Color(1f, 0.45f, 0.45f); // Soft red
            case CardType.EARTH: return new Color(0.65f, 0.85f, 0.5f); // Earthy green
            case CardType.WATER: return new Color(0.45f, 0.75f, 1f); // Soft blue
            case CardType.AIR: return new Color(0.9f, 0.95f, 1f);  // Light grey-blue
            default: return Color.white;
        }
    }
    void EnemyTurn()
    {
        if (CheckGameEnded())
        {
            EndBattle();
            return;
        }

        state = BattleState.ENEMYTURN;
        Debug.Log("--- Enemy's turn! ---");

        // 1. Pick random cards from enemyHand and move them to the table
        List<Card> enemyTable = new List<Card>();
        int cardsToPlay = Random.Range(2, 4); // Change this number to adjust how many cards the enemy plays

        for (int i = 0; i < cardsToPlay && enemyHand.Count > 0; i++)
        {
            int randomIndex = Random.Range(0, enemyHand.Count);
            Card chosenCard = enemyHand[randomIndex];

            enemyTable.Add(chosenCard);
            enemyHand.RemoveAt(randomIndex); // Stops the enemy picking the same card twice

            Debug.Log("Enemy plays: " + chosenCard.thisCardType + " " + chosenCard.thisCardMode + " (" + chosenCard.modeAmount + ")");
        }

        // 2. Run the combat math (notice playerDefence and enemyDefence are swapped!)
        int damage = ResolveHand(enemyTable, playerDefence, enemyDefence);
        playerHealth -= damage;

        Debug.Log("Enemy dealt " + damage + " HP damage! Player HP: " + playerHealth);

        // 3. Refill the enemy's hand back up to 5 cards for its next turn
        while (enemyHand.Count < 5)
        {
            enemyHand.Add(CreateEnemyCard());
        }

        // 4. Pass the turn back (StartPlayerTurn will check if playerHealth hit 0)
        StartPlayerTurn();
    }

    // One-line replacement for the big if/else chain
    float GetMultiplier(CardType attackElement, CardType defenceElement)

    {
        return modeTruth[(int)attackElement, (int)defenceElement];
    }
    int ResolveHand(List<Card> playedCards, float[] defenderDefence, float[] attackerNewDefence)
    {
        // 1. Add up all played cards into 4 element buckets: [Fire, Earth, Water, Air]
        float[] attacks = new float[4];

        // Clear the attacker's old shield so block resets each turn
        for (int i = 0; i < 4; i++)
        {
            attackerNewDefence[i] = 0f;
        }

        foreach (Card card in playedCards)
        {
            int elementIndex = (int)card.thisCardType;

            if (card.thisCardMode == CardMode.ATTACK)
            {
                attacks[elementIndex] += card.modeAmount;
            }
            else
            {
                attackerNewDefence[elementIndex] += card.modeAmount;
            }
        }

        // 2. Clash attacks against shields, always picking the highest multiplier first
        while (true)
        {
            int bestAtk = -1;
            int bestDef = -1;
            float bestMult = -1f;

            for (int a = 0; a < 4; a++)
            {
                if (attacks[a] <= 0.001f) continue;

                for (int d = 0; d < 4; d++)
                {
                    if (defenderDefence[d] <= 0.001f) continue;

                    float mult = modeTruth[a, d];
                    if (mult > bestMult)
                    {
                        bestMult = mult;
                        bestAtk = a;
                        bestDef = d;
                    }
                }
            }

            // Stop if no attacks, no shields, or no damaging matchups remain
            if (bestAtk == -1 || bestMult <= 0f)
            {
                break;
            }

            float effectiveDamage = attacks[bestAtk] * bestMult;

            if (effectiveDamage <= defenderDefence[bestDef])
            {
                // Shield absorbs the whole attack
                defenderDefence[bestDef] -= effectiveDamage;
                attacks[bestAtk] = 0f;
            }
            else
            {
                // Attack breaks the shield; convert leftover back to base attack
                float baseAttackUsed = defenderDefence[bestDef] / bestMult;
                attacks[bestAtk] -= baseAttackUsed;
                defenderDefence[bestDef] = 0f;
            }
        }

        // 3. Any leftover unblocked attack hits HP directly (no multiplier)
        float totalHpDamage = 0f;
        for (int i = 0; i < 4; i++)
        {
            totalHpDamage += attacks[i];
        }

        return Mathf.RoundToInt(totalHpDamage);
    }
    bool CheckGameEnded()
    {
        if (playerHealth <= 0)
        {
            state = BattleState.PLAYERLOST;
            return true;
        }

        if (enemyHealth <= 0)
        {
            state = BattleState.PLAYERWON;
            return true;
        }

        return false; // Both sides are still alive
    }

    void EndBattle()
    {
        UpdateUI();

        if (enemyHealth <= 0)
        {
            Debug.Log("Victory! Loading next scene...");
            Invoke(nameof(LoadNextScene), nextSceneDelay);
        }
        else if (playerHealth <= 0)
        {
            Debug.Log("Defeat! Showing restart button.");
            if (restartButton != null)
                restartButton.SetActive(true);
        }
    }

    public void LoadNextScene()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
            return;
        }

        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextIndex);
        }
        else
        {
            Debug.LogWarning("No next scene in Build Profiles Scene List!");
        }
    }

    public void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}




/*
public class BattleSystem : MonoBehaviour
{

    public Battlestate state;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        state = Battlestate.START;

        //Card firstCard = new("fire");
        //SetupBattle();


    }

    //void SetupBattle {
    //generate 5 hand cards each
    //at end of setupbattle, trigger PlayerTurn()
    //    Public 


    void PlayerTurn()
    {
        if (checkGameEnded() == true)
        {
            //play game end screen
        }
        else
        {
            //play the turn

            //show card select buttons to move from hand to table




        }

        //submit the complete hand, trigger EnemyTurn()

        //calculate full hand effects

        //plan the handcalc against the enemydefence

        //remove health from the enemy based on defense/offense calcualtions

    }

    void ProcessHandCalc(List<Card> cards)
    {
        //calculate full result of all 4 elements for BOTH attack and defense
        // FA:2 WA:0 EA:1 AA:0 attacking for this hand
        // FD:1  WD:0 ED:0 AD:0 defense for this hand
    }

    void EnemyTurn()
    {
        if (checkGameEnded() == true)
        {
            //play game end screen
        }
        else
        {
            //auto select random cards from hand to table
            //play the turn
        }

        //auto submit the complete hand, trigger PlayerTurn()
    }

    bool checkGameEnded()
    {
        // if player health <=0 {
        return true;
        //if enemy health <= 0
        return true;

    }




}*/