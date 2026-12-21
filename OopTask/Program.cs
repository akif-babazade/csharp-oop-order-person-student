using OopTask.Task1;

Console.OutputEncoding = System.Text.Encoding.UTF8;

RunTask1();
RunTask2();
RunTask3();

static void RunTask1()
{
    Console.WriteLine("===== TASK 1: Order =====");

    Order order1 = new Order(1, "Kitab", 2, 15);
    Console.WriteLine(order1);

    order1.IncreaseCount();      // 1 artır
    order1.IncreaseCount(3);     // 3 artır
    Console.WriteLine($"\nSay artırıldıqdan sonra: {order1.Count}, məbləğ: {order1.GetTotalPrice()} AZN");

    int diff;
    order1.ChangePrice(20, out diff);
    Console.WriteLine(diff);          // Yeni və köhnə qiymət arasındakı fərq
    Console.WriteLine(order1.Price);  // Yeni qiymət

    Console.WriteLine("\n--- OnlineOrder ---");
    OnlineOrder online = new OnlineOrder(1, "Kitab", 2, 15, 12);
    Console.WriteLine(online.GetFullInfo());
    Console.WriteLine();
}

static void RunTask2()
{
    Console.WriteLine("===== TASK 2: Person / Student =====");

    TryCreate(() => new OopTask.Task2.Person("Elvin", "Memmedov", 25));
    TryCreate(() => new OopTask.Task2.Person("elvin", "Memmedov", 25));   // kiçik hərf
    TryCreate(() => new OopTask.Task2.Person("Al", "Memmedov", 25));      // çox qısa
    TryCreate(() => new OopTask.Task2.Student("Leyla", "Aliyeva", 19, 87));
    TryCreate(() => new OopTask.Task2.Student("Leyla", "Aliyeva", 19, 150)); // Point səhv
    Console.WriteLine();
}

static void RunTask3()
{
    Console.WriteLine("===== TASK 3: Student =====");

    TryCreate(() => new OopTask.Task3.Student("Abbas Quliyev", "P216", 20));
    TryCreate(() => new OopTask.Task3.Student("Abbas", "P216", 20));          // soyad yoxdur
    TryCreate(() => new OopTask.Task3.Student("Abbas Quliyev", "p21", 20));   // GroupNo səhv
}

// Obyekti yaradır, uğurlu olsa çap edir, səhv olsa mesajı göstərir
static void TryCreate(Func<object> create)
{
    try
    {
        Console.WriteLine("OK:   " + create());
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine("XƏTA: " + ex.Message);
    }
}
