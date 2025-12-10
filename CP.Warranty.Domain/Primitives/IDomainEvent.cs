using MediatR;

namespace CP.Warranty.Domain.Primitives;

public interface IDomainEvent : INotification
{
    public Guid Id { get; init; }
}
