using System;
using System.Text;
//класс артикл
public class Article
{
    private Person _author = new Person();
    private string _title = "Без названия";
    private double _rating;

    public Person Author
    {
        get => _author;
        set => _author = value ?? throw new ArgumentNullException(nameof(Author), "Автор статьи не может быть null.");
    }

    public string Title
    {
        get => _title;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Название статьи не может быть пустым.", nameof(Title));
            _title = value.Trim();
        }
    }

    public double Rating
    {
        get => _rating;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(Rating), "Рейтинг статьи не может быть отрицательным.");
            _rating = value;
        }
    }

    public Article(Person author, string title, double rating)
    {
        Author = author;
        Title = title;
        Rating = rating;
    }

    public Article() : this(new Person(), "Введение в C#", 8.5) { }

    public override string ToString() => $"Статья: «{Title}», Автор: {Author.ToShortString()}, Рейтинг: {Rating:F2}";
}


//мейн 
internal class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var magazine = new Magazine();
        Console.WriteLine("=== ToShortString() по умолчанию ===");
        Console.WriteLine(magazine.ToShortString());

        Console.WriteLine("\n=== Значения индексатора ===");
        Console.WriteLine($"Weekly: {magazine[Frequency.Weekly]}");
        Console.WriteLine($"Monthly: {magazine[Frequency.Monthly]}");
        Console.WriteLine($"Yearly: {magazine[Frequency.Yearly]}");

        magazine.Title = "Мир программирования";
        magazine.Frequency = Frequency.Weekly;
        magazine.ReleaseDate = new DateTime(2026, 5, 10);
        magazine.Circulation = 12000;
        magazine.Articles = new[]
        {
                new Article(new Person("Анна", "Петрова", new DateTime(1995, 4, 10)), "Архитектура .NET 8", 9.4),
                new Article(new Person("Дмитрий", "Соколов", new DateTime(1988, 11, 22)), "Оптимизация памяти", 8.8)
            };
        Console.WriteLine("\n=== ToString() после заполнения свойств ===");
        Console.WriteLine(magazine.ToString());

        magazine.AddArticles(
            new Article(new Person("Елена", "Морозова", new DateTime(1998, 2, 18)), "Асинхронность в C#", 9.7),
            new Article(new Person("Олег", "Волков", new DateTime(1992, 9, 5)), "Паттерны проектирования", 9.1)
        );
        Console.WriteLine("=== ToString() после AddArticles() ===");
        Console.WriteLine(magazine.ToString());

        Console.WriteLine("=== Проверка валидации ===");
        try
        {
            magazine.Circulation = -100;
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Ошибка перехвачена: {ex.Message}");
        }

        int nrow, ncolumn;
        while (true)
        {
            Console.WriteLine("\nВведите число строк (nrow) и столбцов (ncolumn), используя разделители (пробел, запятая, точка с запятой, двоеточие):");
            string input = Console.ReadLine() ?? string.Empty;
            string[] parts = input.Split(new[] { ' ', ',', ';', ':' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length >= 2 &&
                int.TryParse(parts[0], out nrow) && nrow > 0 &&
                int.TryParse(parts[1], out ncolumn) && ncolumn > 0)
            {
                break;
            }
            Console.WriteLine("Некорректный ввод! Укажите два положительных целых числа через разделитель (например: 1000, 1000).");
        }

        int totalElements = nrow * ncolumn;

        Article[] oneDim = new Article[totalElements];
        for (int i = 0; i < totalElements; i++)
            oneDim[i] = new Article();

        Article[,] twoDimRect = new Article[nrow, ncolumn];
        for (int i = 0; i < nrow; i++)
            for (int j = 0; j < ncolumn; j++)
                twoDimRect[i, j] = new Article();

        Article[][] twoDimJagged = new Article[nrow][];
        for (int i = 0; i < nrow; i++)
        {
            twoDimJagged[i] = new Article[ncolumn];
            for (int j = 0; j < ncolumn; j++)
                twoDimJagged[i][j] = new Article();
        }

        int t1Start = Environment.TickCount;
        for (int i = 0; i < totalElements; i++)
            oneDim[i].Rating = 9.9;
        int t1End = Environment.TickCount;

        int t2Start = Environment.TickCount;
        for (int i = 0; i < nrow; i++)
            for (int j = 0; j < ncolumn; j++)
                twoDimRect[i, j].Rating = 9.9;
        int t2End = Environment.TickCount;

        int t3Start = Environment.TickCount;
        for (int i = 0; i < nrow; i++)
            for (int j = 0; j < ncolumn; j++)
                twoDimJagged[i][j].Rating = 9.9;
        int t3End = Environment.TickCount;

        Console.WriteLine($"\nРезультаты замера (строк: {nrow}, столбцов: {ncolumn}, всего элементов: {totalElements}):");
        Console.WriteLine($"Одномерный массив: {t1End - t1Start} мс");
        Console.WriteLine($"Двумерный прямоугольный массив: {t2End - t2Start} мс");
        Console.WriteLine($"Двумерный ступенчатый массив: {t3End - t3Start} мс");
    }
}
}
