using System;
class Task1
{
    static void Main()
    {
        Console.WriteLine("enter your text : ");
        string input = Console.ReadLine();
        int words;
        int letters;

        CountWandL(input, out words, out letters);
        Console.WriteLine($"Words : {words}");
        Console.WriteLine($"Letters : {letters}");
        Console.ReadKey();




    }
    static void CountWandL(string text, out int words, out int letters)
    {
        words = 0;
        letters = 0;

        if (string.IsNullOrWhiteSpace(text))
        {
            return;
        }
        string[] wordsArray = text.Trim().Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
        words = wordsArray.Length;

        foreach (char x in text)
        {
            if (char.IsLetter(x))
            {
                letters++;
            }
        }
    }
}
