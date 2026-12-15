class Running : Activity
{
    // Attributes
    private double _distance;

    // Behaviors
    public Running(string date, double duration, string activityName, double distance) : base(date, duration, activityName)
    {
        _distance = distance;
    }
    public override double GetDistance()
    {
        return _distance;
    }
    public override double GetSpeed()
    {
        double duration = GetDuration();
        double speed = (_distance / duration) * 60;
        return speed;
    }
    public override double GetPace()
    {
        double duration = GetDuration();
        double pace = (duration / _distance);
        return pace;
    }
}