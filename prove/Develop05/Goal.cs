using System.ComponentModel.DataAnnotations;

class Goal
{
    // attributes
    protected string _title;
    protected string _description;
    protected int _points;

    // behaviors
    public Goal(string title, string description, int points)
    {
        _title = title;
        _description = description;
        _points = points;
    }
    public virtual void Display()
    {
        Console.Write($"{_title} ({_description})");
    }
    public virtual string GetSaveString()
    {
        string saveString = $"{_title},{_description},{_points}";
        return saveString;
    }
    public virtual int ApplyPoints()
    {
        return _points;
    }
}