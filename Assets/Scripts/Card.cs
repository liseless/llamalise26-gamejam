using UnityEngine;


    public enum CardType { FIRE, EARTH, WATER, AIR }
    public enum CardMode { ATTACK, DEFENCE}
    [System.Serializable] // Lets Unity show Card fields inside the Inspector if needed
    public class Card
    {
        public CardType thisCardType;
        public CardMode thisCardMode;
        public int modeAmount;

        // Constructor: lets you create a card in code with new Card(...)
        public Card(CardType type, CardMode mode, int amount)
        {
            thisCardType = type;
            thisCardMode = mode;
            modeAmount = amount;
        }
    }

    /*
    public int[,] modeTruth= { 
        ///                Row 1 F, E, W, A  
                               { 1, 2, 3, 4 }, //F
                               { 1, 2, 3, 4 }, //E
                               { 1, 2, 3, 4 }, //W
                               { 1, 2, 3, 4 }  //A 
    };
   

    public CardType thisCardType;

    public CardMode thisCardMode;
    public int modeAmount = 5;
    //public string cardType;

    public void setType(CardType type)
    {
        thisCardType = type;
    }

    public void attack()
    {
        if (thisCardType == CardType.FIRE)
        {
            if (thisCardMode == CardMode.ATTACK)
            {
                //health = health-modeAmount;
            }
            else //DEFENCE
            {

            }
            // if previous card == watershield, then damage * 1.25
        }
        else if (thisCardType == CardType.EARTH)
        {
            
        }
        else if (thisCardType == CardType.WATER)
        {

        }
        else if (thisCardType == CardType.AIR)
        {

        }
    }

    //public Card(string cardType)
    //{
    //    this.cardType = cardType;
    //}


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}*/
