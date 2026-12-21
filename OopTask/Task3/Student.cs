using System.Text.RegularExpressions;

namespace OopTask.Task3;

public class Student
{
    private string _fullname = null!;
    private string _groupNo = null!;
    private int _age;

    // Format: "Ad Soyad" (iki söz, arada bir boşluq)
    public string Fullname
    {
        get => _fullname;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Fullname boş ola bilməz.");

            string[] parts = value.Split(' ');
            if (parts.Length != 2 || parts[0] == "" || parts[1] == "")
                throw new ArgumentException("Fullname 'Ad Soyad' formatında olmalıdır.");

            _fullname = value;
        }
    }

    // Format: 1 böyük hərf + 3 rəqəm (məsələn: P216)
    public string GroupNo
    {
        get => _groupNo;
        set
        {
            if (value == null || !Regex.IsMatch(value, @"^[A-Z]\d{3}$"))
                throw new ArgumentException("GroupNo bir böyük hərf və 3 rəqəmdən ibarət olmalıdır (məs: P216).");

            _groupNo = value;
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

    public Student(string fullname, string groupNo, int age)
    {
        Fullname = fullname;
        GroupNo = groupNo;
        Age = age;
    }

    public override string ToString()
    {
        return $"{Fullname} | Qrup: {GroupNo} | Yaş: {Age}";
    }
}
