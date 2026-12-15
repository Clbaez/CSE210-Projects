class Cycling : Activity
{
    // Attributes
    private double _speed;

    // Behaviors
    public Cycling(string date, double duration, string activityName, double speed) : base(date, duration, activityName)
    {
        _speed = speed;
    }
    public override double GetDistance()
    {
        double duration = GetDuration();
        double distance = _speed * (duration / 60);
        return distance;
    }
    public override double GetSpeed()
    {
        return _speed;
    }
    public override double GetPace()
    {
        double duration = GetDuration();
        double distance = GetDistance();
        double pace = duration / distance;
        return pace;
    }
}