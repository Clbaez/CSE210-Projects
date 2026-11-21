class SimpleGoal : Goal
{
    // attributes
    private bool _isCompleted;

    // behaviors
    public SimpleGoal(string title, string description, int points, bool isCompleted) : base(title, description, points)
    {
        _isCompleted = isCompleted;
    }
    public override void Display()
    {
        if (_isCompleted == true)
        {
            Console.Write("[X] ");
        }
        else
        {
            Console.Write("[ ] ");
        }
        base.Display();
    }
    public override string GetSaveString()
    {
        string saveString = $"SimpleGoal:{base.GetSaveString()},{_isCompleted}";
        return saveString;
    }
    public override int ApplyPoints()
    {
        int pointsAwarded = 0;
        if (_isCompleted == true)
        {
            pointsAwarded = 0;
        }
        else
        {
            _isCompleted = true;
            pointsAwarded = base.ApplyPoints();
        }
        return pointsAwarded;
    }
}