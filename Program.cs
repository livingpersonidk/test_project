internal class Person
{
    private string Name;
    private string LastName;
    private DateTime DateOfBirth;

    public Person()
    {
        Name = "Иван";
        LastName = "Иванов";
        DateOfBirth = new DateTime(2000, 1, 1);
    }
    public Person(string Name, string LastName, DateTime DateOfBirth)
    {
        this.Name = Name;
        this.LastName = LastName;
        this.DateOfBirth = DateOfBirth;
    }
    public string name
    {
        get => Name;
        set => Name = value;
    }
    public string lastName
    {
        get => LastName;
        set => LastName = value;
    }
    public int BirthYear
    {
        get => DateOfBirth.Year;
        set => DateOfBirth = new DateTime(value, DateOfBirth.Month, DateOfBirth.Day);
    }
    public DateTime dateOfBirth
    {
        get => DateOfBirth;
        set => DateOfBirth = value;
    }
    public override string ToString()
    {
        return $" Имя: {name}, Фамилия: {lastName}, Дата рождения: {DateOfBirth:dd.MM.yyyy}";
    }
    public virtual string ToShortString()
    {
        return $" Имя: {name}, Фамилия: {lastName}";
    }
}
enum Frequency
{
    Weekly,
    Monthly,
    Yearly
}
class Article
{
    public Person Person { get; set; }
    public string Title { get; set; }
    public double Rate { get; set; }

    public Article()
    {
        Person = new Person();
        Title = "NoTitled";
        Rate = 0;
    }
    public Article(Person person, string title, double rate)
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
class Magazine
{
    private string name;
    private Frequency frequency;
    private DateTime releaseDate;
    private int amount;
    private Article[] articles;
    public Magazine(string name, Frequency frequency, DateTime releaseDate, int amount)
    {
        this.name = name;
        this.frequency = frequency;
        this.releaseDate = releaseDate;
        this.amount = amount;
        this.articles = new Article[0];
    }
    public Magazine()
    {
        name = "Неизвестный журнал";
        frequency = Frequency.Monthly;
        releaseDate = DateTime.Today;
        amount = 1000;
        articles = new Article[0];
    }

    public string Name
    {
        get => name;
        set => name = value;
    }

    public Frequency Frequency
    {
        get => frequency;
        set => frequency = value;
    }

    public DateTime ReleaseDate
    {
        get => releaseDate;
        set => releaseDate = value;
    }
    public int Amount
    {
        get => amount;
        set => amount = value;
    }

    public Article[] Articles
    {
        get => articles;
        set
        {
            if (value != null)
                articles = value;
            else
                articles = new Article[0];
        }
    }
    public double AverageRate
    {
        get
        {
            if (articles == null || articles.Length == 0)
            {
                return 0.0;
            }
            double sum = 0.0;
            foreach (Article article in articles)
            {
                sum += article.Rate;
            }
            return sum / articles.Length;
        }

    }
    public bool this[Frequency index]
    {
        get => frequency == index;
    }
    public void AddArticles(params Article[] newArticles)
    {
        if (newArticles == null || newArticles.Length == 0)
            return;

        if (articles == null)
        {
            articles = new Article[0];
        }

        int oldLength = articles.Length;
        Array.Resize(ref articles, oldLength + newArticles.Length);
        for (int i = 0; i < newArticles.Length; i++)
        {
            articles[oldLength + i] = newArticles[i];
        }
    }
    public override string ToString()
    {
        return $"Название: {name}, Периодичность: {frequency}, Дата выхода: {releaseDate:dd.MM.yyyy}, Тираж: {amount}, Статьи: {string.Join("; ", (object[])articles)}";
    }


    public virtual string ToShortString()
    {
        return $"Журнал: {name}, Периодичность: {frequency}, Дата выхода: {releaseDate:dd.MM.yyyy}, Тираж: {amount}, Средний рейтинг: {AverageRate}";
    }
}
