class Video
{
    // attributes
    private string _title;
    private string _author;
    private int _length;
    private List<Comment> _comments;

    // behaviors
    public Video(string title, string author, int length, List<Comment> comments)
    {
        _title = title;
        _author = author;
        _length = length;
        _comments = comments;
    }
    public List<Comment> GetComments()
    {
        return _comments;
    }

    public void DisplayTitle()
    {
        Console.WriteLine(_title);
    }
    public void DisplayAuthor()
    {
        Console.WriteLine(_author);
    }
    public void DisplayLength()
    {
        Console.WriteLine($"{_length} seconds");
    }
}