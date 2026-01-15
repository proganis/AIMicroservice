using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Common
{
    public interface IServiceBus
    {
        Task Publish(IEvent evt, CancellationToken ct);
        Task Publish(ICommand consumer, CancellationToken ct);
    }

    public interface ICommand
    {

    }
    public interface IEvent
    {
    }
    public record CreateProductCommand(Guid ProductId) : ICommand;

    public record ProductCreatedEvent(Guid ProductId) : IEvent;
}
