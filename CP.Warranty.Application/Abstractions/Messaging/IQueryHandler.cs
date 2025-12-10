using CP.Warranty.Domain.Shared;
using MediatR;

namespace CP.Warranty.Application.Abstractions.Messaging;

public interface IQueryHandler<TQuery, TResponse>
    : IRequestHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
}