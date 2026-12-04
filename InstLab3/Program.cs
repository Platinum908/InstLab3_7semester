public class ArticleMemento(string text)
{
    public string Text { get; } = text;
}

public class Article(string title, string text)
{
    public string Title { get; } = title;
    public string Text { get; set; } = text;

    public ArticleMemento Save()
    {
        return new ArticleMemento(Text);
    }

    public void Restore(ArticleMemento memento)
    {
        Text = memento.Text;
    }
}

public class Wiki
{
    private readonly Dictionary<string, Article> _articles = new Dictionary<string, Article>();
    private readonly Dictionary<string, ArticleMemento> _originals = new Dictionary<string, ArticleMemento>();

    public void AddArticle(Article article)
    {
        _articles[article.Title] = article;
    }

    public Article GiveForEdit(string title)
    {
        var article = _articles[title];
        if (!_originals.ContainsKey(title))
        {
            _originals[title] = article.Save();
        }
        Console.WriteLine($"Статья \"{title}\" выдана для изменения.");
        return article;
    }

    public void RestoreOriginal(string title)
    {
        _articles[title].Restore(_originals[title]);
        Console.WriteLine($"Статья \"{title}\" восстановлена в исходном виде.");
    }
}

public class Program
{
    public static void Main()
    {
        var wiki = new Wiki();
        wiki.AddArticle(new Article("C#", "C# - объектно-ориентированный язык программирования."));
        wiki.AddArticle(new Article("Kotlin", "Kotlin - язык программирования от JetBrains."));

        var article = wiki.GiveForEdit("C#");
        Console.WriteLine("Исходный текст: " + article.Text);

        article.Text = "Здесь кто-то изменил статью.";
        Console.WriteLine("После изменения: " + article.Text);

        wiki.RestoreOriginal("C#");
        Console.WriteLine("После восстановления: " + article.Text);
    }
}