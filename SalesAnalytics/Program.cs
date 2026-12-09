
using System;
using System.Collections.Generic;
using System.Linq;

namespace SalesAnalytics
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Order> orders = new List<Order>
            {
                new Order { OrderId = 101, CustomerName = "Anbu", Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true },
                new Order { OrderId = 102, CustomerName = "Babu", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },
                new Order { OrderId = 103, CustomerName = "Chitra", Category = "Clothing", TotalAmount = 150.00m, IsDelivered = false },
                new Order { OrderId = 104, CustomerName = "Riyaz", Category = "Electronics", TotalAmount = 350.00m, IsDelivered = true },
                new Order { OrderId = 105, CustomerName = "David", Category = "Electronics", TotalAmount = 800.00m, IsDelivered = false },
                new Order { OrderId = 106, CustomerName = "Bavani", Category = "Clothing", TotalAmount = 90.00m, IsDelivered = true }
            };

            var deliveredOrders = orders.Where(order => order.IsDelivered == true);

            Console.WriteLine("Delivered Orders:");

            foreach (var order in deliveredOrders)
            {
                Console.WriteLine($"Order ID: {order.OrderId}, Customer Name: {order.CustomerName}, Category: {order.Category}, Total Amount: {order.TotalAmount}");
            }
        }
    }
}
