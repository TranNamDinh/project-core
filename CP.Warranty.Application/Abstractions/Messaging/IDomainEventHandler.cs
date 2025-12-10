using CP.Warranty.Domain.Primitives;
using MediatR;

namespace CP.Warranty.Application.Abstractions.Messaging;

public interface IDomainEventHandler<TEvent> : INotificationHandler<TEvent>
    where TEvent : IDomainEvent
{
}
