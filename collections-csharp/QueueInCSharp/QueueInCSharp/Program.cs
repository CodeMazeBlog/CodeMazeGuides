using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Immutable;
using QueueInCSharp.Models;

// What is a queue
var bankQueue = new Queue<string>();

bankQueue.Enqueue("Ana");
bankQueue.Enqueue("George");
bankQueue.Enqueue("Bob");

Console.WriteLine($"Now serving: {bankQueue.Dequeue()}");
Console.WriteLine($"Next in line: {bankQueue.Peek()}");

// Non-generic and generic queues
Queue items = new Queue();
Queue<string> names = new Queue<string>();
Queue<int> orderNumbers = new Queue<int>();

// Constructors
List<int> numbers = [3, 2, 4];
Queue numbersNonGenericQueue = new Queue(numbers);
Queue<int> numbersGenericQueue = new Queue<int>(numbers);

Queue nonGenericQueue = new Queue(5);
Queue<int> genericQueue = new Queue<int>(5);

for (var i = 1; i <= 6; i++)
{
    genericQueue.Enqueue(i);
}

Console.WriteLine($"Capacity after six elements: {genericQueue.Capacity}");

nonGenericQueue.TrimToSize();

genericQueue.TrimExcess();
Console.WriteLine($"Capacity after TrimExcess: {genericQueue.Capacity}");

Queue growingQueue = new Queue(3, 10);

// Adding elements
items.Enqueue("Hello");
items.Enqueue(1);
items.Enqueue(new int[] { 2, 4, 6 });

Queue<Order> orders = new Queue<Order>();

var order1 = new Order("Ana", ["Chocolate", "Coffee"], 20);
var order2 = new Order("George", ["Juice", "Sandwich"], 15);
var order3 = new Order("Bob", ["Ice cream"], 5);

orders.Enqueue(order1);
orders.Enqueue(order2);
orders.Enqueue(order3);

// Getting and removing elements
Console.WriteLine($"Number of orders: {orders.Count}");

var firstRemovedOrder = orders.Dequeue();
Console.WriteLine($"Dequeue the first order. Client: {firstRemovedOrder.ClientName}. Remaining orders: {orders.Count}");

var firstOrder = orders.Peek();
Console.WriteLine($"Peek the first order. Client: {firstOrder.ClientName}. Remaining orders: {orders.Count}");

items.Clear();
Console.WriteLine($"Number of items: {items.Count}"); // Number of items: 0

int? GetOrderTotalPriceByClient(string clientName)
{
    foreach (var order in orders)
    {
        if (order.ClientName == clientName)
            return order.TotalPrice;
    }

    return null;
}

Console.WriteLine($"Order total price: {GetOrderTotalPriceByClient("Bob")}"); // Order total price: 5

// Empty queue
var kitchenQueue = new Queue<string>();

if (!kitchenQueue.TryDequeue(out var nextDish))
{
    Console.WriteLine("Nothing to prepare");
}

kitchenQueue.Enqueue("Ice cream");
kitchenQueue.Enqueue("Sandwich");

while (kitchenQueue.TryDequeue(out var dish))
{
    Console.WriteLine($"Preparing: {dish}");
}

Console.WriteLine($"Is the queue empty? {kitchenQueue.Count == 0}");

// Conversions
List<Order> ordersList = orders.ToList();
ImmutableList<Order> ordersImmutableList = orders.ToImmutableList();

Order[] copiedOrders = new Order[orders.Count];
orders.CopyTo(copiedOrders, 0);

Order[] ordersArray = orders.ToArray();
ImmutableArray<Order> ordersImmutableArray = orders.ToImmutableArray();

Dictionary<string, Order> ordersDictionary = orders.ToDictionary(x => x.ClientName, x => x);

// Thread safety
Queue synchronizedItems = Queue.Synchronized(items);
Console.WriteLine($"items is thread safe: {items.IsSynchronized}"); // items is thread safe: False
Console.WriteLine($"synchronizedItems is thread safe: {synchronizedItems.IsSynchronized}"); // synchronizedItems is thread safe: True

ConcurrentQueue<Order> concurrentOrders = new ConcurrentQueue<Order>();

// Priority queues
PriorityQueue<Order, int> priorityOrders = new PriorityQueue<Order, int>();

priorityOrders.Enqueue(order1, 2);
priorityOrders.Enqueue(order2, 1);
priorityOrders.Enqueue(order3, 3);

Console.WriteLine($"First client is {priorityOrders.Peek().ClientName}"); // First client is George

PriorityQueue<Order, string> ordersByCode = new PriorityQueue<Order, string>();

ordersByCode.Enqueue(order1, "C");
ordersByCode.Enqueue(order2, "AA");
ordersByCode.Enqueue(order3, "A");

Console.WriteLine($"First client is {ordersByCode.Peek().ClientName}"); // First client is Bob

// Queue or list
List<string> taskList = ["Wash", "Cut", "Cook"];
Queue<string> taskQueue = new Queue<string>(taskList);

var firstFromList = taskList[0];
taskList.RemoveAt(0);

var firstFromQueue = taskQueue.Dequeue();

Console.WriteLine($"List: {firstFromList}, then {taskList[0]}");
Console.WriteLine($"Queue: {firstFromQueue}, then {taskQueue.Peek()}");
