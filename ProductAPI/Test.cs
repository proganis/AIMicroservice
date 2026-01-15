
using Common;

namespace ProductAPI
{
    public class Test(IServiceBus bus)
    {
        public async Task SendTestCommand()
        {
            await bus.Publish(new ProductCreatedEvent(Guid.NewGuid()), CancellationToken.None);
        }
    }
}
