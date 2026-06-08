using System;
using System.Threading;

public class GameEngine
{
    private Deck deck;
    private Player player;
    private Dealer dealer;
    private decimal currentBet;

    public GameEngine()
    {
        deck = new Deck();
        dealer = new Dealer();
        currentBet = 500m; 
    }

    public void SetBet(decimal amount)
    {
        currentBet = amount;
    }

    public decimal GetBet()
    {
        return currentBet;
    }

    public void StartNewGame(Player humanPlayer)
    {
        this.player = humanPlayer;

        player.ClearHand();
        dealer.ClearHand();

        /*  deck.Shuffle();

          player.AddCard(deck.DrawCard());
          dealer.AddCard(deck.DrawCard());
          player.AddCard(deck.DrawCard());
          dealer.AddCard(deck.DrawCard());*/
        dealer.AddCard(new Card("Spades", "A", 11));
        dealer.AddCard(new Card("Hearts", "K", 10));
        player.AddCard(new Card("Clubs", "10", 10));
        player.AddCard(new Card("Diamonds", "6", 6));
    }

    public void PlayerHit()
    {
        /*player.AddCard(deck.DrawCard());*/
        player.AddCard(new Card("Hearts", "K", 10));
    }

    public void DealerPlay()
    {
        while (dealer.ShouldHit())
        {
            dealer.AddCard(deck.DrawCard());
            Thread.Sleep(500);
        }
    }

    public string GetResult()
    {
        int playerScore = player.GetScore();
        int dealerScore = dealer.GetScore();

        if (player.IsBusted())
            return "LOSE";

        if (dealer.IsBusted())
            return "WIN";

        if (playerScore > dealerScore)
            return "WIN";

        if (playerScore < dealerScore)
            return "LOSE";

        return "TIE";
    }

    public void ProcessBet()
    {
        string result = GetResult();

        if (result == "WIN")
            player.WinBet();
        else if (result == "TIE")
            player.TieBet();
        else
            player.LoseBet();
    }

    public Player GetPlayer()
    {
        return player;
    }

    public Dealer GetDealer()
    {
        return dealer;
    }
}