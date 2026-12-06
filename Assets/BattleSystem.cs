using Unity.VisualScripting;
using System.Collections.Generic;
using UnityEngine;

public enum BattleState { START, PLAYERTURN, ENEMYTURN, PLAYERWON, PLAYERLOST }

public class BattleSystem : MonoBehaviour
{
    public BattleState state;

    // Stats (edit starting values in the Unity Inspector)
    public int playerHealth = 30;
    public int enemyHealth = 30;

    // Cards currently held or placed on the table
    public List<Card> playerHand = new List<Card>();
    public List<Card> playerTable = new List<Card>();
    public List<Card> enemyHand = new List<Card>();
    // Active shields saved from each side's last turn
    // Index matches CardType: 0 = Fire, 1 = Earth, 2 = Water, 3 = Air
    private float[] playerDefence = new float[4];
    private float[] enemyDefence = new float[4];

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
                Card newCard = CreateRandomCard();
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
    }

    // Connect this method to your UI "Submit / End Turn" button in Unity
    // Connect this method to your UI "Submit / End Turn" button in Unity
    public void OnSubmitHand()
    {
        if (state != BattleState.PLAYERTURN) return;

        int damage = ResolveHand(playerTable, enemyDefence, playerDefence);
        enemyHealth -= damage;

        Debug.Log("Player dealt " + damage + " HP damage! Enemy HP: " + enemyHealth);

        playerTable.Clear();
        EnemyTurn();
    }

    void EnemyTurn()
    {
        if (CheckGameEnded())
        {
            EndBattle();
            return;
        }

        state = BattleState.ENEMYTURN;
        Debug.Log("Enemy's turn!");

        // 1. Pick random cards from enemyHand
        // 2. Calculate enemy attacks vs player defence
        // 3. Subtract remaining damage from playerHealth
        // 4. Save enemy defence for the player's next turn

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
        Debug.Log("Game Over: " + state);
        // Show win or loss screen here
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