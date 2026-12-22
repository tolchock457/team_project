class Person
{
    private string name;
    private string surname;
    private DateTime birth;

    public Person(string name, string surname, DateTime birth)
    {
        this.name = name;
        this.surname = surname;
        this.birth = birth;
    }

    public Person()
    {
        name = "Ivan";
        surname = "Ivanov";
        birth = new DateTime(2000, 1, 1);
    }

    public string Name
    {
        get => name;
        set => name = value;
    }

    public string Surname
    {
        get => surname;
        set => surname = value;
    }

    public DateTime Birth
    {
        get => birth;
        set => birth = value;
    }

    public int BirthYear
    {
        get => birth.Year;
        set => birth = new DateTime(value, birth.Month, birth.Day);
    }

    public override string ToString()
    {
        return $"{name} {surname}, {birth.ToShortDateString()}";
    }

    public virtual string ToShortString()
    {
        return $"{name} {surname}";
    }
}