using System;
using System.Linq;

enum Frequency
{
    Weekly,
    Monthly,
    Yearly
}
class Article
{
    public Person Author { get; set; }
    public string Title { get; set; }
    public double Rating { get; set; }

    public Article(Person author, string title, double rating)
    {
        Author = author;
        Title = title;
        Rating = rating;
    }

    public Article()
    {
        Author = new Person();
        Title = "Default Article";
        Rating = 5.0;
    }

    public override string ToString()
    {
        return $"{Title} | {Author.ToShortString()} | rating: {Rating}";
    }
}

class Program
{
    static void Main()
    {
        Magazine mag = new Magazine();
        Console.WriteLine("Short:");
        Console.WriteLine(mag.ToShortString());

        Console.WriteLine($"Weekly: {mag[Frequency.Weekly]}");
        Console.WriteLine($"Monthly: {mag[Frequency.Monthly]}");
        Console.WriteLine($"Yearly: {mag[Frequency.Yearly]}");

        mag.Title = "Tech World";
        mag.Freq = Frequency.Weekly;
        mag.Date = new DateTime(2026, 5, 10);
        mag.Copies = 5000;
        mag.Articles = new[]
        {
            new Article(new Person("Anna", "Smirnova", new DateTime(1998, 3, 12)), "C# Tips", 4.8)
        };

        Console.WriteLine("\nFull after set:");
        Console.WriteLine(mag.ToString());

        mag.AddArticles(
            new Article(new Person("Petr", "Petrov", new DateTime(1995, 7, 20)), "Arrays", 4.2),
            new Article(new Person("Oleg", "Sidorov", new DateTime(1992, 11, 2)), "LINQ", 5.0)
        );

        Console.WriteLine("\nFull after AddArticles:");
        Console.WriteLine(mag.ToString());

        Console.WriteLine("\nВведите число строк и столбцов (разделители: пробел, запятая, точка с запятой, слэш):");
        string line = Console.ReadLine();
        char[] sep = { ' ', ',', ';', '/' };
        string[] parts = line.Split(sep, StringSplitOptions.RemoveEmptyEntries);

        int n = int.Parse(parts[0]);
        int m = int.Parse(parts[1]);
        int total = n * m;

        Article[] a1 = new Article[total];
        for (int i = 0; i < total; i++)
            a1[i] = new Article();

        Article[,] a2 = new Article[n, m];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++)
                a2[i, j] = new Article();

        int t1Start = Environment.TickCount;
        for (int i = 0; i < total; i++)
            a1[i].Rating = 3.5;
        int t1 = Environment.TickCount - t1Start;

        int t2Start = Environment.TickCount;
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++)
                a2[i, j].Rating = 3.5;
        int t2 = Environment.TickCount - t2Start;

        Console.WriteLine($"\nn = {n}, m = {m}");
        Console.WriteLine($"Одномерный массив: {t1} ms");
        Console.WriteLine($"Двумерный прямоугольный массив: {t2} ms");
    }
}