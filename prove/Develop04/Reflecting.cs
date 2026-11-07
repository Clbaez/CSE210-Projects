class Reflecting : Activity
{
    // attributes
    private List<string> _promptList;
    private List<string> _questonList;

    // behaviors
    public Reflecting() : base("Reflecting", "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.")
    {
        _promptList = new List<string>();
        _promptList.Add("Think of a time when you stood up for someone else.");
        _promptList.Add("Think of a time when you did something really difficult.");
        _promptList.Add("Think of a time when you helped someone in need.");
        _promptList.Add("Think of a time when you did something truly selfless.");

        _questonList = new List<string>();
        _questonList.Add("Why was this experience meaningful to you?");
        _questonList.Add("Have you ever done anything like this before?");
        _questonList.Add("How did you get started?");
        _questonList.Add("How did you feel when it was complete?");
        _questonList.Add("What made this time different than other times when you were not as successful?");
        _questonList.Add("What is your favorite thing about this experience?");
        _questonList.Add("What could you learn from this experience that applies to other situations?");
        _questonList.Add("What did you learn about yourself through this experience?");
        _questonList.Add("How can you keep this experience in mind in the future?");
    }

    public void ReflectActivity()
    {
        Random random = new Random();
        int promptIndex = random.Next(_promptList.Count);

        Console.WriteLine("\nConsider the following prompt:");
        Console.WriteLine($"\n --- {_promptList[promptIndex]} --- ");
        Console.WriteLine("\nWhen you have something in mind, press enter to continue.");
        Console.ReadLine();
        Console.WriteLine("Now ponder on each of the following questions as they related to this experience.");

        Console.Write("You may begin in: 5");
        Thread.Sleep(1000);
        Console.Write("\b");
        Console.Write("4");
        Thread.Sleep(1000);
        Console.Write("\b");
        Console.Write("3");
        Thread.Sleep(1000);
        Console.Write("\b");
        Console.Write("2");
        Thread.Sleep(1000);
        Console.Write("\b");
        Console.Write("1");
        Thread.Sleep(1000);
        Console.Write("\b\b\b\b\b\b\b\b\b\b\b\b\b\b\b\b\b\b\b                   ");

        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(_duration);
        while (DateTime.Now < endTime)
        {
            int questionIndex = random.Next(_questonList.Count);
            Console.WriteLine($"\n>{_questonList[questionIndex]}");
            ShowSpinner();
        }
    }
}