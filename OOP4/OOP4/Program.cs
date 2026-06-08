using System;
using System.Windows.Forms;

class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();

        StartDialog dialog = new StartDialog();
        if (dialog.ShowDialog() == DialogResult.OK)
        {
            GameForm game = new GameForm(dialog.PlayerName);
            Application.Run(game);
        }
    }
}
