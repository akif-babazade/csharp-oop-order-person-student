namespace OopTask.Task2;

public class Student : Person
{
    private int _point;

    public int Point
    {
        get => _point;
        set
        {
            if (value < 0 || value > 100)
                throw new ArgumentException("Point 0 ilə 100 arasında olmalıdır.");
            _point = value;
        }
    }

    // Point verilmədən Student yaratmaq olmaz
    public Student(string name, string surname, int age, int point) : base(name, surname, age)
    {
        Point = point;
    }

    public override string ToString()
    {
        return $"{base.ToString()}, Bal: {Point}";
    }
}
