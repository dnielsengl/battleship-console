using System;

namespace battleship_console
{
    internal class Program
    {
        const int BOARD_SIZE = 5;  // constant integer representing the size of the board (5x5), 'const' for fixed value that cannot be changed
        const char WATER = '~';
        const char SHIP = 'S';
        const char HIT = 'X';
        const char MISS = 'O';
        static void Main(string[] args)
        {
            char[,] board = CreateEmptyBoard();  // board is a 2D array of characters representing the game board, initialized by calling CreateEmptyBoard()
            PlaceShips(board);
            
            while (!AllShipsSunk(board))
            {
                Console.Clear();
                PrintBoard(board);  // methods are called to print the board to the console

                Console.Write("Enter row (0-4): ");
                int row = int.Parse(Console.ReadLine());

                Console.Write("Enter column (0-4):");
                int col = int.Parse(Console.ReadLine());

                Shoot(board, row, col);
            }
            
            PrintBoard(board);
            Console.WriteLine("Congratulations! You sank all the ships!");
            Console.ReadLine();
        }
        
        // Create an empty 5x5 grid board with water symbols represented by '~'
        // This method is static, meaning it belongs to the Program class itself
        // rather than to an instance of it, so it can be called without using "new".
        // If not static, it would require creating an instance of the Program class
        // to call it, which is unnecessary for this simple program.
        static char[,] CreateEmptyBoard()  // static method that returns a 2D array of characters, representing the game board
        {
            char[,] board = new char[BOARD_SIZE, BOARD_SIZE];  // Allocates memory for a 5x5 grid of characters
            // Loop that fills the board with water symbols
            // outer loop iterates over each row, inner loop over each column
            for (int row = 0; row < BOARD_SIZE; row++)
            {
                for (int col = 0; col < BOARD_SIZE; col++)  // BOARD_SIZE = 5, so it goes from 0 to 4
                {
                    board[row, col] = WATER; // WATER = '~'
                }
            }
            // Returns the finished board
            return board;
        }

        static void PlaceShips(char[,] board)
        {
            // ship1
            board[0, 0] = SHIP;
            board[0, 1] = SHIP;

            // ship2

            board[1, 4] = SHIP;
            board[2, 4] = SHIP;

            // Ship3
            board[3, 1] = SHIP;
            board[3, 2] = SHIP;
            board[3, 3] = SHIP;
        }

        static void Shoot(char[,] board, int row, int col)
        {
            if(board[row, col] == SHIP)
            {
                board[row, col] = HIT;
                Console.WriteLine("HIT!");
            }
            else
            {
                board[row, col] = MISS;
                Console.WriteLine("MISS!");
            }
        }

        static bool AllShipsSunk(char[,] board)
        {
            for(int row = 0; row < BOARD_SIZE; row++)
            {
                for(int col = 0; col < BOARD_SIZE; col++)
                {
                    if (board[row, col] == SHIP)
                    {
                        return false; // found a ship cell that hasn't been hit yet
                    }
                }
            }
            return true; // no more ship cells found - all ships are sunk
        }

        // Prints the board to the console with a space between each character for better readability
        static void PrintBoard(char[,] board)
        {
            for(int row = 0; row < BOARD_SIZE; row++)
            {
                for (int col = 0; col < BOARD_SIZE; col++)
                {
                    Console.Write(board[row, col] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}