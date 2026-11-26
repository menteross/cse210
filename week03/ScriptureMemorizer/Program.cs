using System;

class Program
{
    static void Main(string[] args)
    {
        Reference reference = new Reference("Romans", 8, 18);
        Scripture scripture = new Scripture(reference, "The pain that you've been feeling can't compare to the joy that's coming.");

        string userInput = "";

        while (userInput.ToLower() != "quit")
        {
            Console.Clear();
            Console.WriteLine(scripture.GetDisplayText());
            Console.WriteLine();

            if (scripture.IsCompletelyHidden())
            {
                break;
            }

            Console.WriteLine("Press enter to continue or type 'quit' to finish: ");
            userInput = Console.ReadLine();

            if (userInput.ToLower() != "quit")
            {
                scripture.HideRandomWords(3);
            }
        }
        
    }
}