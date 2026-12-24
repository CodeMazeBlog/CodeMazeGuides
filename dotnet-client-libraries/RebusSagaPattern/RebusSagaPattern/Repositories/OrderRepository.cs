using System.Collections.Concurrent;
using RebusSagaPattern.Models;

namespace RebusSagaPattern.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly ConcurrentDictionary<Guid, Order> _orders = new();

    public void AddOrder(Order order) => _orders.TryAdd(order.OrderId, order);

    public Order? GetOrderById(Guid orderId) => _orders.GetValueOrDefault(orderId);
}
