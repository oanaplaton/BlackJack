using System;
using System.Drawing;
using System.Windows.Forms;

public class StartDialog : Form
{
    private TextBox nameBox;
    public string PlayerName { get; private set; }

    public StartDialog()
    {
        this.Text = "Welcome";
        this.Size = new Size(350, 200);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(30, 30, 30);

        Label title = new Label
        {
            Text = "Enter Your Name:",
            Font = new Font("Arial", 14, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(80, 30),
            AutoSize = true
        };
        this.Controls.Add(title);

        nameBox = new TextBox
        {
            Location = new Point(50, 70),
            Size = new Size(250, 30),
            Font = new Font("Arial", 12),
            Text = "Player"
        };
        this.Controls.Add(nameBox);

        Button startBtn = new Button
        {
            Text = "Start Playing",
            Font = new Font("Arial", 12, FontStyle.Bold),
            Location = new Point(90, 110),
            Size = new Size(170, 40),
            BackColor = Color.Green,
            ForeColor = Color.White
        };
        startBtn.Click += (s, e) =>
        {
            PlayerName = nameBox.Text;
            if (string.IsNullOrWhiteSpace(PlayerName))
                PlayerName = "Player";
            this.DialogResult = DialogResult.OK;
            this.Close();
        };
        this.Controls.Add(startBtn);
    }
}
