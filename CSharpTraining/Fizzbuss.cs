namespace CsharpTraining;

public class Fizzbuss
{
    public static bool CheckInputValues(int x, int y, int n)
    {
        if (x >= 1 && x < y && y <= n && n<= 100)
            return true;
        
        return false;
    }
    
    public static string[] CalculateFizzBuzz(int x, int y, int n)
    {
        string[] result = new string[n];
        
        for (int i = 1; i <= n; i++)
        {
            if (i % x == 0 && i % y == 0)
                result[i-1] = "FizzBuzz";
            else if (i % x == 0)
                result[i-1] = "Fizz";
            else if (i % y == 0)
                result[i-1] = "Buzz";
            else
                result[i-1] = i.ToString();
        }
        return result;
    }
    
    public static void TestFizzBuzz(int x, int y, int n)
    {
        bool valuesOk = Fizzbuss.CheckInputValues(x, y, n);
        if (!valuesOk)
        {
            Console.WriteLine("Wrong input values x={0}, y={1}, n={2}", x, y, n);
            return;
        }

        string[] resultValues = Fizzbuss.CalculateFizzBuzz(x, y, n);
            
        foreach (string value in resultValues)
            Console.WriteLine(value);
    }
}