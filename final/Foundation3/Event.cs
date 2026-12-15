class Event
{
    // attributes
    private string _title;
    private string _description;
    private string _date;
    private string _time;
    private Address _address;
    private string _eventType;

    // behaviors
    public Event(string title, string description, string date, string time, Address address, string eventType)
    {
        _title = title;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
        _eventType = eventType;
    }
    public virtual void DisplayStandardDetails()
    {
        Console.WriteLine();
        Console.WriteLine(_title);
        Console.WriteLine(_description);
        Console.WriteLine(_date);
        Console.WriteLine(_time);
        Console.WriteLine(_address.GetAddressString());
    }
    public virtual void DisplayFullDetails()
    {
        Console.WriteLine();
        Console.WriteLine(_title);
        Console.WriteLine(_description);
        Console.WriteLine(_date);
        Console.WriteLine(_time);
        Console.WriteLine(_address.GetAddressString());
        Console.WriteLine(_eventType);
    }
    public virtual void DisplaySimpleDetails()
    {
        Console.WriteLine();
        Console.WriteLine(_eventType);
        Console.WriteLine(_title);
        Console.WriteLine(_date);
    }
}