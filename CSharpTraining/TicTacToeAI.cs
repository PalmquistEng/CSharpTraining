namespace CsharpTraining;

public class TicTacToeAI
{
    // Find the final winning move

    public class ChessBoard
    {
        public char[,] Board { get; } = new char[3, 3];
    }

    public static (ChessBoard, char) SetupBoard(string textInput)
    {
        string[] inputLines = textInput.Split("\n");
        
        ChessBoard cheesBoard = new ChessBoard();

        char player = char.Parse(inputLines[0]);
        for (int row = 1; row < inputLines.Length; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                cheesBoard.Board[row-1, col] = inputLines[row][col];
            }
        }
        
        return (cheesBoard, player);
    }
    
    public static string FindWinningMove(ChessBoard board, char Player)
    {
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                char input = board.Board[row, col];
                if (input != 'E')
                    continue;
                
                bool win = ThreeInARow(board, Player, new[] { row, col });
                if (win)
                {
                    return $"{row + 1} {col + 1}";
                }
            }
        }
        
        return "";
    }

    private static bool ThreeInARow(ChessBoard board, char player, int[] coordinates)
    {
        // Add player to empty position
        board.Board[coordinates[0], coordinates[1]] = player;
        
        // Check row
        if (board.Board[coordinates[0], 0] == player && 
            board.Board[coordinates[0], 1] == player && 
            board.Board[coordinates[0], 2] == player)
            return true;
        
        // check column
        if (board.Board[0, coordinates[1]] == player && 
            board.Board[1, coordinates[1]] == player && 
            board.Board[2, coordinates[1]] == player)
            return true;
        
        // Check diagonal 1
        if (board.Board[0, 0] == player && 
            board.Board[1, 1] == player && 
            board.Board[2, 2] == player)
            return true;
        
        // Check diagonal 2
        if (board.Board[0, 2] == player && 
            board.Board[1, 1] == player && 
            board.Board[2, 0] == player)
            return true;
        
        return false;
    }
    
}