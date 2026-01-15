using Common;
using MassTransit;

namespace ProductAPI;

public class RabbitMQBus : IServiceBus
{
    private readonly IBus _bus;

    public RabbitMQBus(IBus bus)
    {
        _bus = bus;
    }

    public async Task Publish(IEvent evt, CancellationToken ct = default)
    {
        await _bus.Publish(evt, evt.GetType(), ct);
    }

    public async Task Publish(ICommand command, CancellationToken ct = default)
    {
        await _bus.Publish(command, command.GetType(), ct);
    }
}
