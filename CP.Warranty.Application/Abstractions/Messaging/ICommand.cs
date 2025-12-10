using CP.Warranty.Domain.Shared;
using MediatR;

namespace CP.Warranty.Application.Abstractions.Messaging;

public interface ICommand : IRequest
{
}

public interface ICommand<TResponse> : IRequest<TResponse>
{
}
