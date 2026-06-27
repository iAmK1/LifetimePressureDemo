
using LifetimePressureDemo.Models;

namespace LifetimePressureDemo.Repositories;
public sealed class OrderRepository
{
    public Order LoadOrderGraph(int id)
    {
        var customer = new Customer
        {
            Id = id,
            Name = $"Customer {id}",
            Email = $"customer{id}@demo.com",
            Address = new Address
            {
                Street = "123 Runtime Street",
                City = "Heap City",
                Country = "ManagedLand",
                PostalCode = "10001"
            }
        };

        var order = new Order
        {
            Id = id,
            Customer = customer,
            Payment = new Payment
            {
                Method = "Card",
                Last4 = "4242",
                Provider = "DemoPay"
            }
        };

        // Large enough graph to make retention visible under concurrency  
        for (int i = 0; i < 200; i++)
        {
            order.OrderLines.Add(new OrderLine
            {
                ProductName = "Product-" + i,
                Description = new string('X', 2000),
                Price = 10 + i,
                Quantity = 1 + (i % 3)
            });
        }

        for (int i = 0; i < 20; i++)
        {
            customer.PreviousOrderIds.Add(id * 1000 + i);
        }

        return order;
    }
}
