using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

public class GameForm : Form
{
    private GameEngine game;
    private Player player;

    private Panel dealerPanel;
    private Panel playerPanel;
    private Label dealerScoreLabel;
    private Label playerScoreLabel;
    private Label statusLabel;
    private Button hitButton;
    private Button standButton;
    private Button newGameButton;

    public GameForm(string playerName)
    {
        player = new Player(playerName);
        game = new GameEngine();

        SetupWindow();
        CreateControls();
    }

    private void SetupWindow()
    {
        this.Text = "Blackjack Game - Balance: $" + player.GetBalance();
        this.Size = new Size(900, 700);
        this.BackColor = Color.DarkGreen;
        this.StartPosition = FormStartPosition.CenterScreen;
    }

    private void CreateControls()
    {
        Label title = new Label
        {
            Text = "♠ BLACKJACK ♥",
            Font = new Font("Arial", 28, FontStyle.Bold),
            ForeColor = Color.Gold,
            Location = new Point(300, 20),
            AutoSize = true
        };
        this.Controls.Add(title);

        Label dealerLabel = new Label
        {
            Text = "DEALER",
            Font = new Font("Arial", 14, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(400, 80),
            AutoSize = true
        };
        this.Controls.Add(dealerLabel);

        dealerScoreLabel = new Label
        {
            Text = "0",
            Font = new Font("Arial", 24, FontStyle.Bold),
            ForeColor = Color.Yellow,
            Location = new Point(750, 100),
            Size = new Size(80, 40),
            TextAlign = ContentAlignment.MiddleCenter
        };
        this.Controls.Add(dealerScoreLabel);

       /* dealerPanel = new Panel
        {
            Location = new Point(100, 120),
            Size = new Size(700, 150),
            BackColor = Color.Transparent
        };*/
        this.Controls.Add(dealerPanel);

        statusLabel = new Label
        {
            Text = "Click NEW GAME (Bet: $10)",
            Font = new Font("Arial", 16, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(250, 300),
            AutoSize = true
        };
        this.Controls.Add(statusLabel);

        Label playerLabel = new Label
        {
            Text = player.GetName().ToUpper(),
            Font = new Font("Arial", 14, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(400, 360),
            AutoSize = true
        };
        this.Controls.Add(playerLabel);

        playerScoreLabel = new Label
        {
            Text = "0",
            Font = new Font("Arial", 24, FontStyle.Bold),
            ForeColor = Color.Yellow,
            Location = new Point(750, 380),
            Size = new Size(80, 40),
            TextAlign = ContentAlignment.MiddleCenter
        };
        this.Controls.Add(playerScoreLabel);

        playerPanel = new Panel
        {
            Location = new Point(100, 400),
            Size = new Size(700, 150),
            BackColor = Color.Transparent
        };
        this.Controls.Add(playerPanel);

        hitButton = new Button
        {
            Text = "HIT",
            Font = new Font("Arial", 18, FontStyle.Bold),
            Size = new Size(150, 60),
            Location = new Point(200, 580),
            BackColor = Color.Green,
            ForeColor = Color.White,
            Enabled = false
        };
        hitButton.Click += HitButton_Click;
        this.Controls.Add(hitButton);

        standButton = new Button
        {
            Text = "STAND",
            Font = new Font("Arial", 18, FontStyle.Bold),
            Size = new Size(150, 60),
            Location = new Point(380, 580),
            BackColor = Color.DarkRed,
            ForeColor = Color.White,
            Enabled = false
        };
        standButton.Click += StandButton_Click;
        this.Controls.Add(standButton);

        newGameButton = new Button
        {
            Text = "NEW GAME",
            Font = new Font("Arial", 18, FontStyle.Bold),
            Size = new Size(150, 60),
            Location = new Point(560, 580),
            BackColor = Color.DarkOrange,
            ForeColor = Color.White
        };
        newGameButton.Click += NewGameButton_Click;
        this.Controls.Add(newGameButton);
    }

    private void NewGameButton_Click(object sender, EventArgs e)
    {
        if (!player.HasMoney())
        {
            MessageBox.Show("Game Over! No more money!", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Application.Exit();
            return;
        }

        decimal betAmount = 10m;
        if (player.GetBalance() < 10)
            betAmount = player.GetBalance();

        if (!player.PlaceBet(betAmount))
        {
            MessageBox.Show("Cannot place bet!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        game.SetBet(betAmount);
        game.StartNewGame(player);
        UpdateDisplay();

        statusLabel.Text = "Your turn! (Bet: $" + betAmount + ")";
        statusLabel.ForeColor = Color.Yellow;

        hitButton.Enabled = true;
        standButton.Enabled = true;
        newGameButton.Enabled = false;

      
        this.Text = "Blackjack - Balance: $" + player.GetBalance() + " | Bet: $" + player.GetCurrentBet();
    }

    private void HitButton_Click(object sender, EventArgs e)
    {
        game.PlayerHit();
        UpdateDisplay();

        if (player.IsBusted())
        {
            EndGame();
        }
        else if (player.GetScore() == 21)
        {
            statusLabel.Text = "21! Auto stand!";
            hitButton.Enabled = false;
            standButton.Enabled = false;

            System.Threading.Tasks.Task.Delay(1000).ContinueWith(t =>
            {
                this.Invoke(new Action(() => {
                    game.DealerPlay();
                    UpdateDisplay();
                    EndGame();
                }));
            });
        }
    }

    private void StandButton_Click(object sender, EventArgs e)
    {
        hitButton.Enabled = false;
        standButton.Enabled = false;

        game.DealerPlay();
        UpdateDisplay();
        EndGame();
    }

    private void EndGame()
    {
        game.ProcessBet();
        string result = game.GetResult();

        if (result == "WIN")
        {
            statusLabel.Text = "🎉 YOU WIN! +$" + game.GetBet();
            statusLabel.ForeColor = Color.Lime;
        }
        else if (result == "LOSE")
        {
            statusLabel.Text = "YOU LOSE! -$" + game.GetBet();
            statusLabel.ForeColor = Color.Red;
        }
        else
        {
            statusLabel.Text = "TIE! (Bet returned)";
            statusLabel.ForeColor = Color.Yellow;
        }

        hitButton.Enabled = false;
        standButton.Enabled = false;
        newGameButton.Enabled = true;

       
        this.Text = "Blackjack - Balance: $" + player.GetBalance();
    }

    private void UpdateDisplay()
    {
        dealerPanel.Controls.Clear();
        playerPanel.Controls.Clear();

        List<Card> dealerHand = game.GetDealer().GetHand();
        for (int i = 0; i < dealerHand.Count; i++)
        {
            Label card = CreateCardLabel(dealerHand[i]);
            card.Location = new Point(i * 110, 10);
            dealerPanel.Controls.Add(card);
        }
        dealerScoreLabel.Text = game.GetDealer().GetScore().ToString();

        List<Card> playerHand = player.GetHand();
        for (int i = 0; i < playerHand.Count; i++)
        {
            Label card = CreateCardLabel(playerHand[i]);
            card.Location = new Point(i * 110, 10);
            playerPanel.Controls.Add(card);
        }
        playerScoreLabel.Text = player.GetScore().ToString();
    }

    private Label CreateCardLabel(Card card)
    {
        Label cardLabel = new Label
        {
            Size = new Size(90, 130),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            TextAlign = ContentAlignment.TopLeft,
            Font = new Font("Arial", 20, FontStyle.Bold)
        };

        Color color = card.IsRed() ? Color.Red : Color.Black;
        cardLabel.ForeColor = color;

        cardLabel.Text = card.Rank + "\n" + card.GetSymbol();

        return cardLabel;
    }
}
