class Breathing : Activity
{
    // behaviors
    public Breathing() : base("Breathing", "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
        
    }
    public void BreatheIn()
    {
        Console.Write("\nBreathe in...");
        Console.Write("5");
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
        Console.Write("\b ");
    }
    public void BreatheOut()
    {
        Console.Write("\n\nNow breathe out...");
        Console.Write("5");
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
        Console.Write("\b \n");
    }
    public void BreathActivity()
    {
        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(_duration);
        while (DateTime.Now < endTime)
        {
            BreatheIn();
            BreatheOut();
        }
    }
}