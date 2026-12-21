namespace OopTask.Task1;

public class Order
{
    public int Id { get; }
    public string ProductName { get; }
    public int Count { get; protected set; }
    public int Price { get; protected set; }

    // Say verilmir -> 1 olur
    public Order(int id, string productName, int price) : this(id, productName, 1, price)
    {
    }

    // Say verilir
    public Order(int id, string productName, int count, int price)
    {
        Id = id;
        ProductName = productName;
        Count = count;
        Price = price;
    }

    // Sifarişin ümumi məbləği
    public int GetTotalPrice()
    {
        return Count * Price;
    }

    // Məhsulun sayını n qədər artırır (n verilməsə 1)
    public void IncreaseCount(int n = 1)
    {
        if (n <= 0)
        {
            Console.WriteLine("Artırılacaq say 0-dan böyük olmalıdır.");
            return;
        }

        Count += n;
    }

    // Qiyməti dəyişir, köhnə və yeni qiymət arasındakı fərqi diff ilə qaytarır
    public void ChangePrice(int newPrice, out int diff)
    {
        diff = newPrice - Price;
        Price = newPrice;
    }

    public override string ToString()
    {
        return $"Sifariş ID: {Id}\n" +
               $"Məhsul: {ProductName}\n" +
               $"Sayı: {Count}\n" +
               $"Qiymət: {Price} AZN\n" +
               $"Ümumi Məbləğ: {GetTotalPrice()} AZN";
    }
}
