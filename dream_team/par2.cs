public enum Frequency
{
    Weekly,
    Monthly,
    Yearly
}

public class Person
{
    private string _firstName = string.Empty;
    private string _lastName = string.Empty;
    private DateTime _birthDate;

    public Person(string firstName, string lastName, DateTime birthDate)
    {
        FirstName = firstName;
        LastName = lastName;
        BirthDate = birthDate;
    }

    public Person() : this("Иван", "Иванов", new DateTime(1990, 1, 1)) { }

    public string FirstName
    {
        get => _firstName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Имя не может быть пустым.", nameof(FirstName));
            _firstName = value.Trim();
        }
    }

    public string LastName
    {
        get => _lastName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Фамилия не может быть пустой.", nameof(LastName));
            _lastName = value.Trim();
        }
    }

    public DateTime BirthDate
    {
        get => _birthDate;
        set
        {
            if (value > DateTime.Now)
                throw new ArgumentOutOfRangeException(nameof(BirthDate), "Дата рождения не может быть в будущем.");
            _birthDate = value;
        }
    }

    public int BirthYear
    {
        get => _birthDate.Year;
        set
        {
            if (value < 1900 || value > DateTime.Now.Year)
                throw new ArgumentOutOfRangeException(nameof(BirthYear), $"Год рождения должен быть от 1900 до {DateTime.Now.Year}.");
            int day = Math.Min(_birthDate.Day, DateTime.DaysInMonth(value, _birthDate.Month));
            _birthDate = new DateTime(value, _birthDate.Month, day);
        }
    }

    public override string ToString() => $"{_lastName} {_firstName}, дата рождения: {_birthDate:dd.MM.yyyy}";

    public virtual string ToShortString() => $"{_lastName} {_firstName}";
}