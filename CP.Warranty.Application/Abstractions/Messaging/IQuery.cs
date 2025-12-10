using CP.Warranty.Domain.Shared;
using MediatR;

namespace CP.Warranty.Application.Abstractions.Messaging;

public interface IQuery<TResponse> : IRequest<TResponse>
{
}