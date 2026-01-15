using Common;
using MassTransit;

namespace OrderAPI;

public class ProductCreatedCommandHandler : IConsumer<CreateProductCommand>
{
    public async Task Consume(ConsumeContext<CreateProductCommand> context)
    {
        Console.WriteLine(context.Message);
        await Task.CompletedTask;
    }
}