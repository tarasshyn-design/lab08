using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

List<Client> clients =
[
    new(101, "Коваленко"),
    new(102, "Мельник"),
    new(103, "Шевчук"),
    new(104, "Бондар"),
    new(105, "Ткачук"),
    new(106, "Гриценко")
];

List<Order> orders =
[
    new(1, 103, 450),
    new(2, 101, 120),
    new(3, 105, 980),
    new(4, 103, 300),
    new(5, 102, 75),
    new(6, 106, 1500),
    new(7, 101, 220),
    new(8, 103, 60)
];

List<int> blocked = [102, 104];

// Старий варіант:
// foreach (var order in orders)
// {
//     foreach (var client in clients)
//     {
//         if (client.Id == order.ClientId)
//             Console.WriteLine($"Замовлення {order.Number} - {client.Name}");
//     }
// }

Dictionary<int, Client> clientById = clients.ToDictionary(c => c.Id);

foreach (var order in orders)
{
    Console.WriteLine($"Замовлення {order.Number} - {clientById[order.ClientId].Name}");
}

// Старий варіант:
// int total = 0;
// foreach (var order in orders)
// {
//     if (!blocked.Contains(order.ClientId))
//         total += order.Sum;
// }
// Console.WriteLine($"Сума прийнятих замовлень: {total}");

HashSet<int> blockedIds = [.. blocked];
int total = 0;

foreach (var order in orders)
{
    if (!blockedIds.Contains(order.ClientId))
        total += order.Sum;
}

Console.WriteLine($"Сума прийнятих замовлень: {total}");

// Старий варіант:
// var counted = new List<int>();
// foreach (var order in orders)
// {
//     if (counted.Contains(order.ClientId))
//         continue;
//
//     int count = 0;
//     foreach (var other in orders)
//     {
//         if (other.ClientId == order.ClientId)
//             count++;
//     }
//
//     counted.Add(order.ClientId);
//     Console.WriteLine($"{order.ClientId}: {count}");
// }

Dictionary<int, int> orderCountsByClient = [];
foreach (var order in orders)
{
    orderCountsByClient[order.ClientId] = orderCountsByClient.GetValueOrDefault(order.ClientId) + 1;
}

HashSet<int> printedIds = [];
foreach (var order in orders)
{
    if (printedIds.Add(order.ClientId))
        Console.WriteLine($"{order.ClientId}: {orderCountsByClient[order.ClientId]}");
}

Order best = orders[0];
foreach (var order in orders)
{
    if (order.Sum > best.Sum)
        best = order;
}

Console.WriteLine($"Найбільше замовлення: {best.Sum}");

foreach (var order in orders)
{
    Dictionary<int, Client> byId = [];
    foreach (var client in clients)
    {
        byId[client.Id] = client;
    }

    Console.WriteLine($"Замовлення {order.Number} - {byId[order.ClientId].Name}");
}

record Client(int Id, string Name);
record Order(int Number, int ClientId, int Sum);
