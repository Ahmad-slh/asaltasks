using System;

class Program
{
    static void Main()
    {
        string password = "77";   
        int tries = 5;            

        while (tries > 0)
        {
            Console.Write("Enter password: ");
            string input = Console.ReadLine();

            if (input == password)
            {
                Console.WriteLine("Login successful!");
                break;  
            }
            else
            {
                tries--; 

                if (tries > 1)
                {
                    Console.WriteLine("Wrong password, " + tries + " chances left");
                }
                else if (tries == 1)
                {
                    Console.WriteLine("Wrong password, Last chance left");
                }
                else
                {
                    Console.WriteLine("All tries are finished");
                }
            }
        }
    }
}
