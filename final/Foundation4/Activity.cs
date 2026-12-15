class Activity
{
    // Attributes
    private string _date;
    private double _duration;
    private string _activityName;

    // Behaviors
    public Activity(string date, double duration, string activityName)
    {
        _date = date;
        _duration = duration;
        _activityName = activityName;
    }
    public virtual string GetSummary()
    {
        double distance = GetDistance();
        double speed = GetSpeed();
        double pace = GetPace();
        string summary = $"{_date} {_activityName} ({_duration}) - Distance {distance:F2} miles, Speed {speed:F2} mph, Pace: {pace:F2} min per mile";
        return summary;
    }
    public virtual double GetDistance()
    {
        return 0;
    }
    public virtual double GetSpeed()
    {
        return 0;
    }
    public virtual double GetPace()
    {
        return 0;
    }
    public double GetDuration()
    {
        return _duration;
    }
}