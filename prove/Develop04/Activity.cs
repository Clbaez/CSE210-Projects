class Activity
{
    // attributes
    protected string _name;
    protected string _description;
    protected int _duration;

    // behaviors
    protected Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }
    public void ShowPrologue()
    {
        Console.WriteLine($"\nWelcome to the {_name} Activity.\n");
        Console.WriteLine($"{_description}\n");
        Console.Write("How long, in seconds, would you like for your session? ");
        string time = Console.ReadLine();
        int parsed;
        int.TryParse(time, out parsed);
        _duration = parsed;

        Console.Write("\nGet ready...\n");
        ShowSpinner();
    }
    public static void ShowSpinner()
    {
        Console.Write("|");
        Thread.Sleep(500);
        Console.Write("\b/");
        Thread.Sleep(500);
        Console.Write("\b-");
        Thread.Sleep(500);
        Console.Write("\b\\");
        Thread.Sleep(500);
        Console.Write("\b|");
        Thread.Sleep(500);
        Console.Write("\b/");
        Thread.Sleep(500);
        Console.Write("\b-");
        Thread.Sleep(500);
        Console.Write("\b\\");
        Thread.Sleep(500);
        Console.Write("\b|");
        Thread.Sleep(500);
        Console.Write("\b/");
        Thread.Sleep(500);
        Console.Write("\b-");
        Thread.Sleep(500);
        Console.Write("\b\\");
        Thread.Sleep(500);
        Console.Write("\b ");
    }
    public void ShowEpilogue()
    {
        Console.WriteLine("\nWell done!");
        ShowSpinner();
        Console.WriteLine($"\nYou have completed another {_duration} seconds of the {_name} Activity.");
        ShowSpinner();
    }
}