using System;

public class Card
{
    
    private string suit;
    private string rank;
    private int value;

  
    public string Suit { get { return suit; } }
    public string Rank { get { return rank; } }
    public int Value { get { return value; } }

   
    public Card(string suit, string rank, int value)
    {
        this.suit = suit;
        this.rank = rank;
        this.value = value;
    }

    
    public string GetSymbol()
    {
        if (suit == "Hearts") return "♥";
        if (suit == "Diamonds") return "♦";
        if (suit == "Clubs") return "♣";
        if (suit == "Spades") return "♠";
        return "";
    }

  
    public bool IsRed()
    {
        return suit == "Hearts" || suit == "Diamonds";
    }
}

