namespace FileScopedTypesInCSharp;

public partial class OrderService
{
    public string PlaceOrder(int orderId) => Log($"Order {orderId} placed");
}
