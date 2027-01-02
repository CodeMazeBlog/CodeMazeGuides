namespace QueueInCSharp.Models;

public class Order
{
    public string ClientName { get; set; }
    public string[] ProductNames { get; set; }
    public int TotalPrice { get; set; }

    public Order(string clientName, string[] productNames, int totalPrice) =>
        (ClientName, ProductNames, TotalPrice) = (clientName, productNames, totalPrice);
}
