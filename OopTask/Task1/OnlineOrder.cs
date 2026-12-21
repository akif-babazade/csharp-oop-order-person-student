using System.Text;

namespace OopTask.Task1;

public class OnlineOrder : Order
{
    private const int DeliveryStepKm = 5;      // hər 5 km
    private const int DeliveryStepPrice = 2;   // üçün 2 AZN

    public int Distance { get; }

    public OnlineOrder(int id, string productName, int count, int price, int distance)
        : base(id, productName, count, price)
    {
        Distance = distance;
    }

    // Çatdırılma ödənişi (tam 5 km-lik hissələr üzrə)
    public int GetDeliveryPrice()
    {
        return Distance / DeliveryStepKm * DeliveryStepPrice;
    }

    // Çatdırılma ilə birlikdə ümumi məbləğ
    public int GetTotalWithDelivery()
    {
        return GetTotalPrice() + GetDeliveryPrice();
    }

    // Bütün məlumatları StringBuilder ilə yığır
    public string GetFullInfo()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine(ToString());
        sb.AppendLine($"Məsafə: {Distance} Km");
        sb.AppendLine($"Çatdırılma: {GetDeliveryPrice()} AZN");
        sb.Append($"Ümumi Məbləğ Çatdırılma ilə: {GetTotalWithDelivery()} AZN");
        return sb.ToString();
    }
}
