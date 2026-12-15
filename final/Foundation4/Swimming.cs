class Swimming : Activity
{
    // Attributes
    private double _laps;

    // Behaviors
    public Swimming(string date, double duration, string activityName, double laps) : base(date, duration, activityName)
    {
        _laps = laps;
    }
    public override double GetDistance()
    {
        double distance = (_laps * 50) / 1000 * 0.62;
        return distance;
    }
    public override double GetSpeed()
    {
        double distance = GetDistance();
        double duration = GetDuration();
        double speed = (distance / duration) * 60;
        return speed;
    }
    public override double GetPace()
    {
        double duration = GetDuration();
        double distance = GetDistance();
        double pace = duration / distance;
        return pace;
    }
}