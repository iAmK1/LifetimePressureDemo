namespace LifetimePressureDemo.Models;

public sealed class Order
{
    public int Id { get; set; }
    public Customer Customer { get; set; } = default!;
    public List<OrderLine> OrderLines { get; set; } = new();
    public Payment Payment { get; set; } = default!;
}

public sealed class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public Address Address { get; set; } = default!;
    public List<int> PreviousOrderIds { get; set; } = new();
}

public sealed class Address
{
    public string Street { get; set; } = "";
    public string City { get; set; } = "";
    public string Country { get; set; } = "";
    public string PostalCode { get; set; } = "";
}

public sealed class OrderLine
{
    public string ProductName { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}

public sealed class Payment
{
    public string Method { get; set; } = "";
    public string Last4 { get; set; } = "";
    public string Provider { get; set; } = "";
}

public sealed record FraudResponse(int Score);
public sealed record FraudResultDto(int OrderId, int RiskScore, decimal Total);