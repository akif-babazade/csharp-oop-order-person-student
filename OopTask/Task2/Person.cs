namespace OopTask.Task2;

public class Person
{
    private string _name = null!;
    private string _surname = null!;
    private int _age;

    public string Name
    {
        get => _name;
        set
        {
            CheckText(value, "Name", 3, 30);
            _name = value;
        }
    }

    public string Surname
    {
        get => _surname;
        set
        {
            CheckText(value, "Surname", 3, 35);
            _surname = value;
        }
    }

    public int Age
    {
        get => _age;
        set
        {
            if (value <= 0 || value > 120)
                throw new ArgumentException("Age 1 ilə 120 arasında olmalıdır.");
            _age = value;
        }
    }

    // Name, Surname və Age verilmədən obyekt yaratmaq olmaz
    public Person(string name, string surname, int age)
    {
        Name = name;
        Surname = surname;
        Age = age;
    }

    // Ortaq yoxlama: boş olmamalı, uzunluq həddi, böyük hərflə başlamalı
    private static void CheckText(string? value, string field, int min, int max)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{field} boş ola bilməz.");

        if (value.Length < min || value.Length > max)
            throw new ArgumentException($"{field} {min} ilə {max} hərf arasında olmalıdır.");

        if (!char.IsUpper(value[0]))
            throw new ArgumentException($"{field} böyük hərflə başlamalıdır.");
    }

    public override string ToString()
    {
        return $"{Name} {Surname}, {Age} yaş";
    }
}
