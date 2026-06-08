using System;
using System.Collections.Generic;

public class Player : IGameParticipant
{
    protected string name;
    protected List<Card> hand;
    private decimal balance;
    private decimal currentBet;

    public Player(string name)
    {
        this.name = name;
        this.hand = new List<Card>();
        this.balance = 500m; 
        this.currentBet = 0;
    }

    public void AddCard(Card card)
    {
        hand.Add(card);
    }

    public int GetScore()
    {
        int score = 0;
        int aces = 0;

        foreach (Card card in hand)
        {
            score += card.Value;
            if (card.Rank == "A")
                aces++;
        }

        while (score > 21 && aces > 0)
        {
            score -= 10;
            aces--;
        }

        return score;
    }

    public string GetName()
    {
        return name;
    }

    public void ClearHand()
    {
        hand.Clear();
    }

    public bool IsBusted()
    {
        return GetScore() > 21;
    }

    public List<Card> GetHand()
    {
        return hand;
    }

    // Metode pentru pariuri
    public decimal GetBalance()
    {
        return balance;
    }

    public decimal GetCurrentBet()
    {
        return currentBet;
    }

    public bool PlaceBet(decimal amount)
    {
        if (amount <= 0 || amount > balance)
            return false;

        currentBet = amount;
        balance -= amount;
        return true;
    }

    public void WinBet()
    {
        balance += currentBet * 2;
        currentBet = 0;
    }

    public void TieBet()
    {
        balance += currentBet;
        currentBet = 0;
    }

    public void LoseBet()
    {
        currentBet = 0;
    }

    public bool HasMoney()
    {
        return balance > 0;
    }
}