using Common;
using MassTransit;

namespace OrchestratorAPI
{
    public class ProductCreatedEventHandler : IConsumer<ProductCreatedEvent>
    {
        private readonly ProductManagementOrchestrator orchestrator;

        public ProductCreatedEventHandler(ProductManagementOrchestrator orchestrator)
        {
            this.orchestrator = orchestrator;
        }

        public async Task Consume(ConsumeContext<ProductCreatedEvent> context)
        {
            await orchestrator.ProductCreatedEventHandler(context.Message);
        }
    }

    public class ProductManagementOrchestrator
    {
        private readonly IServiceBus _serviceBus;

        public ProductManagementOrchestrator(IServiceBus serviceBus)
        {
            _serviceBus = serviceBus;
        }

        public async Task ProductCreatedEventHandler(ProductCreatedEvent e)
        {
            await _serviceBus.Publish(
                new CreateProductCommand(e.ProductId), CancellationToken.None
            );
        }
    }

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
}
