using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;
public enum Battlestate { START, PLAYERTURN, ENEMYTURN, PLAYERWON, PLAYERLOST }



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




}