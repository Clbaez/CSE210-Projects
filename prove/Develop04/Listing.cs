class Listing : Activity
{
    // attributes
    private List<string> _promptList;
    private List<string> _itemList;

    // behaviors
    public Listing() : base("Listing", "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.")
    {
        _promptList = new List<string>();
        _promptList.Add("Who are people that you appreciate?");
        _promptList.Add("What are personal strengths of yours?");
        _promptList.Add("Who are people that you have helped this week?");
        _promptList.Add("When have you felt the Holy Ghost this month?");
        _promptList.Add("Who are some of your personal heroes?");

        _itemList = new List<string>();
    }
    public void ListActivity()
    {
        Random random = new Random();
        int listIndex = random.Next(_promptList.Count);
        Console.WriteLine("\nList as many responses as you can to the following prompt:");
        Console.WriteLine($" --- {_promptList[listIndex]} --- ");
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
        Console.Write("\b\b\b\b\b\b\b\b\b\b\b\b\b\b\b\b\b\b\b                   \n");

        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(_duration);
        while (DateTime.Now < endTime)
        {
            Console.Write(">");
            string item = Console.ReadLine();
            _itemList.Add(item);
        }

        int count = ListCount();
        Console.WriteLine($"You listed {count} items!");
        ShowSpinner();
    }
    public int ListCount()
    {
        return _itemList.Count;
    }
    public void ClearList()
    {
        
    }
}