namespace CsharpTraining;

public class Pangram
{

    public static bool SentenceIsAPangram(string sentence)
    {
        string letters = "abcdefghijklmnopqrstuvwxyz";
        
        foreach (char sentenceChar in sentence.ToLower())
        {
            if (letters.Contains(sentenceChar))
            {
                int letterIndex = letters.IndexOf(sentenceChar);
                letters = letters.Remove(letterIndex, 1);
            }
        }
        
        if (letters.Length == 0)
            return true;
        
        return false;
    }

    public static void TestPangram()
    {
        string example = "The quick brown fox jumps over a lazy dog.";
        bool result = SentenceIsAPangram(example);
        Console.WriteLine(result);
        
        example = "The quick brown fox.";
        result = SentenceIsAPangram(example);
        Console.WriteLine(result);
    }
}