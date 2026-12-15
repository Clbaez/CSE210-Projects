class Lecture : Event
{
    // attributes
    private string _speaker;
    private int _capacity;

    // behaviors
    public Lecture(string title, string description, string date, string time, Address address, string eventType, string speaker, int capacity) : base(title, description, date, time, address, eventType)
    {
        _speaker = speaker;
        _capacity = capacity;
    }
    public override void DisplayStandardDetails()
    {
        base.DisplayStandardDetails();
    }
    public override void DisplayFullDetails()
    {
        base.DisplayFullDetails();
        Console.WriteLine(_speaker);
        Console.WriteLine(_capacity);
    }
    public override void DisplaySimpleDetails()
    {
        base.DisplaySimpleDetails();
    }
}