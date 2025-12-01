using System.Windows;
using System.Windows.Controls;

namespace TicTacToe
{
    public partial class MainWindow : Window
    {
        private string currentPlayer = "X";
        private bool gameActive = true;

        
        private string[,] board = new string[3, 3];

        public MainWindow()
        {
            InitializeComponent();
            NewGame();
        }

        private void Cell_Click(object sender, RoutedEventArgs e)
        {
            if (!gameActive) return;

            Button button = sender as Button;
            if (button.Content != null && !string.IsNullOrEmpty(button.Content.ToString()))
                return; 

            
            button.Content = currentPlayer;

           
            string name = button.Name;
            int row = int.Parse(name[1].ToString());
            int col = int.Parse(name[2].ToString());
            board[row, col] = currentPlayer;

            
            if (CheckWin(currentPlayer))
            {
                status.Text = $"Победа {currentPlayer}!";
                gameActive = false;
                return;
            }

            
            if (IsBoardFull())
            {
                status.Text = "Победила дружба!";
                gameActive = false;
                return;
            }

            
            currentPlayer = currentPlayer == "X" ? "O" : "X";
            status.Text = $"Ход {currentPlayer}";
        }

        private bool CheckWin(string player)
        {
           
            for (int row = 0; row < 3; row++)
            {
                if (board[row, 0] == player && board[row, 1] == player && board[row, 2] == player)
                    return true;
            }

            
            for (int col = 0; col < 3; col++)
            {
                if (board[0, col] == player && board[1, col] == player && board[2, col] == player)
                    return true;
            }

            if (board[0, 0] == player && board[1, 1] == player && board[2, 2] == player)
                return true;
            if (board[0, 2] == player && board[1, 1] == player && board[2, 0] == player)
                return true;

            return false;
        }

        private bool IsBoardFull()
        {
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    if (board[i, j] == null)
                        return false;
            return true;
        }

        private void NewGame()
        {
            currentPlayer = "X";
            gameActive = true;
            status.Text = "X";

            
            foreach (var child in ((Grid)this.Content).Children)
            {
                if (child is Button btn && btn.Name.StartsWith("b"))
                {
                    btn.Content = "";
                }
            }

           
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    board[i, j] = null;
        }

        private void NewGame_Click(object sender, RoutedEventArgs e)
        {
            NewGame();
        }
    }
}