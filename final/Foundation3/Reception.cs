class Reception : Event
{
    // attributes
    private string _email;

    // behaviors
    public Reception(string title, string description, string date, string time, Address address, string eventType, string email) : base (title, description, date, time, address, eventType)
    {
        _email = email;
    }
    public override void DisplayStandardDetails()
    {
        base.DisplayStandardDetails();
    }
    public override void DisplayFullDetails()
    {
        base.DisplayFullDetails();
        Console.WriteLine(_email);
    }
    public override void DisplaySimpleDetails()
    {
        base.DisplaySimpleDetails();
    }
}