using System;
using System.Diagnostics;
using System.Threading.Tasks;

public class CreateProductCommandHandler : IConsumer<CreateProductCommand>
{
    public async Task Consume(ConsumeContext<CreateProductCommand> context)
    {
        Debug.WriteLine("CreateProductCommandHandler invoked");
    }
}
