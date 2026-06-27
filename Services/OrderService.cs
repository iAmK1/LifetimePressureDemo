
using LifetimePressureDemo.Models;
using LifetimePressureDemo.Repositories;

namespace LifetimePressureDemo.Services;
public sealed class OrderService
{
    private readonly OrderRepository _repository;
    private readonly FraudClient _fraudClient;

    public OrderService(
        OrderRepository repository,
        FraudClient fraudClient)
    {
        _repository = repository;
        _fraudClient = fraudClient;
    }

    public async Task<FraudResultDto> CheckOrderBaselineAsync(int id, CancellationToken ct)
    {
        Order order = _repository.LoadOrderGraph(id);

        var orderId = order.Id;
        var orderTotal = order.OrderLines.Sum(x => x.Price * x.Quantity);

        var fraudResponse = await _fraudClient.CheckAsync(orderId, ct);
        
        return new FraudResultDto(orderId, fraudResponse.Score, orderTotal);
    }

    public async Task<FraudResultDto> CheckOrderRetainedAsync(int id, CancellationToken ct)
    {
        Order order = _repository.LoadOrderGraph(id);

        var orderId = order.Id;

        var fraudResponse = await _fraudClient.CheckAsync(orderId, ct);

        var orderTotal = order.OrderLines.Sum(x => x.Price * x.Quantity);

        return new FraudResultDto(order.Id, fraudResponse.Score, orderTotal);
    }
}