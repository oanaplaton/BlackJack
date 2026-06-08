using System;
using System.Collections.Generic;

public class Deck
{
    private Card[,] cardMatrix;
    private List<Card> cards;
    private Random random;

    public Deck()
    {
        random = new Random();
        InitializeDeck();
    }

    private void InitializeDeck()
    {
        cardMatrix = new Card[4, 13];
        cards = new List<Card>();

        string[] suits = { "Hearts", "Diamonds", "Clubs", "Spades" };
        string[] ranks = { "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K", "A" };
        int[] values = { 2, 3, 4, 5, 6, 7, 8, 9, 10, 10, 10, 10, 11 };

        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 13; j++)
            {
                Card card = new Card(suits[i], ranks[j], values[j]);
                cardMatrix[i, j] = card;
                cards.Add(card);
            }
        }
    }
  
    public void Shuffle()
    {
        for (int i = cards.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            Card temp = cards[i];
            cards[i] = cards[j];
            cards[j] = temp;
        }
    }

    public Card DrawCard()
    {
        if (cards.Count == 0)
        {
            InitializeDeck();
             Shuffle();
        }

        Card card = cards[0];
        cards.RemoveAt(0);
        return card;
    }
}

  
  
