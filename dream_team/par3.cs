 public class Magazine
 {
     private string _title = string.Empty;
     private Frequency _frequency;
     private DateTime _releaseDate;
     private int _circulation;
     private Article[] _articles = Array.Empty<Article>();

     public Magazine(string title, Frequency frequency, DateTime releaseDate, int circulation)
     {
         Title = title;
         Frequency = frequency;
         ReleaseDate = releaseDate;
         Circulation = circulation;
         _articles = Array.Empty<Article>();
     }

     public Magazine() : this("Наука и технологии", Frequency.Monthly, new DateTime(2026, 1, 15), 5000) { }

     public string Title
     {
         get => _title;
         set
         {
             if (string.IsNullOrWhiteSpace(value))
                 throw new ArgumentException("Название журнала не может быть пустым.", nameof(Title));
             _title = value.Trim();
         }
     }

     public Frequency Frequency
     {
         get => _frequency;
         set
         {
             if (!Enum.IsDefined(typeof(Frequency), value))
                 throw new ArgumentOutOfRangeException(nameof(Frequency), "Некорректная периодичность выхода журнала.");
             _frequency = value;
         }
     }

     public DateTime ReleaseDate
     {
         get => _releaseDate;
         set => _releaseDate = value;
     }

     public int Circulation
     {
         get => _circulation;
         set
         {
             if (value < 0)
                 throw new ArgumentOutOfRangeException(nameof(Circulation), "Тираж журнала не может быть отрицательным.");
             _circulation = value;
         }
     }

     public Article[] Articles
     {
         get => _articles;
         set => _articles = value ?? throw new ArgumentNullException(nameof(Articles), "Массив статей не может быть null.");
     }

     public double AverageRating
     {
         get
         {
             if (_articles == null || _articles.Length == 0)
                 return 0.0;

             double sum = 0;
             foreach (var article in _articles)
             {
                 if (article != null)
                     sum += article.Rating;
             }
             return sum / _articles.Length;
         }
     }

     public bool this[Frequency index] => _frequency == index;

     public void AddArticles(params Article[] newArticles)
     {
         if (newArticles == null)
             throw new ArgumentNullException(nameof(newArticles), "Список статей не может быть null.");
         if (newArticles.Length == 0) return;

         foreach (var art in newArticles)
         {
             if (art == null)
                 throw new ArgumentException("Элемент списка статей не может быть null.", nameof(newArticles));
         }

         int oldLength = _articles.Length;
         Array.Resize(ref _articles, oldLength + newArticles.Length);
         Array.Copy(newArticles, 0, _articles, oldLength, newArticles.Length);
     }

     public override string ToString()
     {
         var sb = new StringBuilder();
         sb.AppendLine($"Журнал: «{_title}» | Периодичность: {_frequency} | Дата выхода: {_releaseDate:dd.MM.yyyy} | Тираж: {_circulation}");
         sb.AppendLine("Статьи в журнале:");
         if (_articles.Length == 0)
         {
             sb.AppendLine("  (статей нет)");
         }
         else
         {
             foreach (var article in _articles)
                 sb.AppendLine($"  - {article}");
         }
         return sb.ToString();
     }

     public virtual string ToShortString()
     {
         return $"Журнал: «{_title}», Периодичность: {_frequency}, Дата: {_releaseDate:dd.MM.yyyy}, Тираж: {_circulation}, Средний рейтинг: {AverageRating:F2}";
     }
 }
