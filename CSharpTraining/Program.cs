namespace CsharpTraining
{
    class Program
    {
        static void Main(string[] args)
        {
            string exampleInput1 = 
                "X\n" +
                "XXE\n" +
                "EOO\n" +
                "OXX";
            string exampleInput2 = 
                "O\n" +
                "OXX\n" +
                "EOO\n" +
                "OXX";

            (TicTacToeAI.ChessBoard board, char player) = TicTacToeAI.SetupBoard(exampleInput2);
            string result=TicTacToeAI.FindWinningMove(board, player);
            Console.WriteLine(result);

            //StudentGradebookManager.RunManager();

            // Pangram
            //Pangram.TestPangram();

            // Drivers dilemma
            //DriversDilemma.TestDriversDilemma();

            // FizzBuss
            //Fizzbuss.TestFizzBuzz(0, 3, 7); // wrong input
            //Fizzbuss.TestFizzBuzz(2, 3, 7); 
        }
    }
}