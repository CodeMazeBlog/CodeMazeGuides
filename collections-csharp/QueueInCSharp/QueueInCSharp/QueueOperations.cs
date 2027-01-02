using QueueInCSharp.Models;

namespace QueueInCSharp;

public static class QueueOperations
{
    public static Queue<Order> CreateOrders()
    {
        var orders = new Queue<Order>();

        orders.Enqueue(new Order("Ana", ["Chocolate", "Coffee"], 20));
        orders.Enqueue(new Order("George", ["Juice", "Sandwich"], 15));
        orders.Enqueue(new Order("Bob", ["Ice cream"], 5));

        return orders;
    }

    public static int? GetOrderTotalPriceByClient(Queue<Order> orders, string clientName)
    {
        foreach (var order in orders)
        {
            if (order.ClientName == clientName)
                return order.TotalPrice;
        }

        return null;
    }
}
