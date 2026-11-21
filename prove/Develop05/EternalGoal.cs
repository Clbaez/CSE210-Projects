class EternalGoal : Goal
{
    // behaviors
    public EternalGoal(string title, string description, int points) : base(title, description, points)
    {

    }
    public override void Display()
    {
        Console.Write("[ ] ");
        base.Display();
    }
    public override string GetSaveString()
    {
        string saveString = $"EternalGoal:{base.GetSaveString()}";
        return saveString;
    }
    public override int ApplyPoints()
    {
        return base.ApplyPoints();
    }
}