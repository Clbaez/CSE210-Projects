class OutdoorGathering : Event
{
    // attributes
    private string _forecast;

    // behaviors
    public OutdoorGathering(string title, string description, string date, string time, Address address, string eventType, string forecast) : base(title, description, date, time, address, eventType)
    {
        _forecast = forecast;
    }
    public override void DisplayStandardDetails()
    {
        base.DisplayStandardDetails();
    }
    public override void DisplayFullDetails()
    {
        base.DisplayFullDetails();
        Console.WriteLine(_forecast);
    }
    public override void DisplaySimpleDetails()
    {
        base.DisplaySimpleDetails();
    }
}