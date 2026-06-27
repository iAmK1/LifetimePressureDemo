
using LifetimePressureDemo.Models;

namespace LifetimePressureDemo.Services;

public sealed class FraudClient
{
    public async Task<FraudResponse> CheckAsync(int orderId, CancellationToken ct)
    {
        await Task.Delay(100, ct);

        var score = Random.Shared.Next(1, 100);
        return new FraudResponse(score);
    }
}
