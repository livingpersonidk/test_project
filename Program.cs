enum Frequency
{
    Weekly, 
    Monthly,
    Yearly
}
class Article
{
    public string Person { get; set; }
    public string Title { get; set; }
    public double Rate { get; set; }

    public Article() 
    {
        Person = "Unnamed";
        Title = "NoTitled";
        Rate = 0;
    }
    public Article(string person, string title, double rate)
    {
        Person = person;
        Title = title;
        Rate = rate;
    }
    public override string ToString()
    {
        return $"Автор статьи: {Person}, Название статьи {Title}, рейтинг статьи {Rate}";
    }
}