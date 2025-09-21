using System;

class TicTacToe
{
    static char[] board = { '0','1','2','3','4','5','6','7','8','9' };
    static int player = 1; // Player 1 starts
    static int choice; 
    static int flag = 0;   // 0 = game running, 1 = win, -1 = draw

    static void Main()
    {
        do
        {
            Console.Clear();
            Console.WriteLine("🎮 Tic-Tac-Toe Game 🎮");
            Console.WriteLine("Player 1: X and Player 2: O\n");
            DrawBoard();

            Console.WriteLine($"\nPlayer {player}'s turn. Enter a number (1-9): ");
            bool validInput = int.TryParse(Console.ReadLine(), out choice);

            if (!validInput || choice < 1 || choice > 9)
            {
                Console.WriteLine("Invalid input! Please enter a number between 1 and 9.");
                Console.ReadKey();
                continue;
            }

            if (board[choice] != 'X' && board[choice] != 'O')
            {
                board[choice] = (player == 1) ? 'X' : 'O';
                player = (player == 1) ? 2 : 1;
            }
            else
            {
                Console.WriteLine("That spot is already taken! Try again.");
                Console.ReadKey();
            }

            flag = CheckWin();

        } while (flag != 1 && flag != -1);

        Console.Clear();
        DrawBoard();

        if (flag == 1)
            Console.WriteLine($"\n🎉 Player {(player == 1 ? 2 : 1)} wins!");
        else
            Console.WriteLine("\n😮 It's a draw!");

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    static void DrawBoard()
    {
        Console.WriteLine("     |     |      ");
        Console.WriteLine($"  {board[1]}  |  {board[2]}  |  {board[3]} ");
        Console.WriteLine("_____|_____|_____ ");
        Console.WriteLine("     |     |      ");
        Console.WriteLine($"  {board[4]}  |  {board[5]}  |  {board[6]} ");
        Console.WriteLine("_____|_____|_____ ");
        Console.WriteLine("     |     |      ");
        Console.WriteLine($"  {board[7]}  |  {board[8]}  |  {board[9]} ");
        Console.WriteLine("     |     |      ");
    }

    static int CheckWin()
    {
        // Winning Conditions
        int[,] winConditions = new int[,] {
            {1,2,3}, {4,5,6}, {7,8,9}, // Rows
            {1,4,7}, {2,5,8}, {3,6,9}, // Columns
            {1,5,9}, {3,5,7}           // Diagonals
        };

        for (int i = 0; i < winConditions.GetLength(0); i++)
        {
            if (board[winConditions[i,0]] == board[winConditions[i,1]] &&
                board[winConditions[i,1]] == board[winConditions[i,2]])
                return 1; // Win
        }

        // Draw check
        if (board[1] != '1' && board[2] != '2' && board[3] != '3' &&
            board[4] != '4' && board[5] != '5' && board[6] != '6' &&
            board[7] != '7' && board[8] != '8' && board[9] != '9')
            return -1; // Draw

        return 0; // Game continues
    }
}
