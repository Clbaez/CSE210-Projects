class ChecklistGoal : Goal
{
    // attributes
    private int _completed;
    private int _required;
    private int _bonusPoints;

    // behaviors
    public ChecklistGoal(string title, string description, int points, int completed, int required, int bonusPoints) : base(title, description, points)
    {
        _completed = completed;
        _required = required;
        _bonusPoints = bonusPoints;
    }
    public override void Display()
    {
        bool isCompleted = CompletionStatus(_completed, _required);
        if (isCompleted == true)
        {
            Console.Write("[X] ");
        }
        else
        {
            Console.Write("[ ] ");
        }
        base.Display();
        Console.Write($" -- Currently completed: {_completed}/{_required}");
    }
    public override string GetSaveString()
    {
        string saveString = $"ChecklistGoal:{base.GetSaveString()},{_completed},{_required},{_bonusPoints}";
        return saveString;
    }
    public override int ApplyPoints()
    {
        int basePoints = base.ApplyPoints();
        int bonus = 0;
        _completed += 1;
        if (_completed == _required)
        {
            bonus = _bonusPoints;
        }

        int points = basePoints + bonus;
        return points;
    }
    public bool CompletionStatus(int completed, int required)
    {
        completed = _completed;
        required = _required;
        if (completed >= required)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}