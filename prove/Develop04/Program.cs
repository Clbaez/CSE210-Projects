using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the mindfulness activity program!");

        bool quit = false;
        while (quit == false)
        {
            Console.Write(@"
Which activity would you like to complete?

1. Breathing Activity
2. Listing Activity
3. Reflecting Activity
4. Quit

Please enter your choice: ");

            string response = Console.ReadLine();
            int choice;
            while (! int.TryParse(response, out choice))
            {
                Console.WriteLine("\nInvalid choice.");
                Console.Write("Please enter your choice: ");
                response = Console.ReadLine();
            }

            if (choice < 1 || choice > 4)
            {
                Console.WriteLine("\nChoice out of Range.");
            }
            else if (choice == 1)
            {
                Console.Clear();
                Breathing breathing = new Breathing();
                breathing.ShowPrologue();
                Console.Clear();
                breathing.BreathActivity();
                Console.Clear();
                breathing.ShowEpilogue();
                Console.Clear();
            }
            else if (choice == 2)
            {
                Console.Clear();
                Listing listing = new Listing();
                listing.ShowPrologue();
                Console.Clear();
                listing.ListActivity();
                Console.Clear();
                listing.ShowEpilogue();
                Console.Clear();
            }
            else if (choice == 3)
            {
                Console.Clear();
                Reflecting reflecting = new Reflecting();
                reflecting.ShowPrologue();
                Console.Clear();
                reflecting.ReflectActivity();
                Console.Clear();
                reflecting.ShowEpilogue();
                Console.Clear();
            }
            else if (choice == 4)
            {
                Console.Clear();
                Console.WriteLine("\nGoodbye!");
                Activity.ShowSpinner();
                Console.Clear();
                quit = true;
            }
        }
    }
}