class Comment
{
    // attributes
    private string _name;
    private string _text;

    // behaviors
    public Comment(string name, string text)
    {
        _name = name;
        _text = text;
    }
    public void DisplayComment()
    {
        Console.WriteLine(_name);
        Console.WriteLine(_text);
    }
}