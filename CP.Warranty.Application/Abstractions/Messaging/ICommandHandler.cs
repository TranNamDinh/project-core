using CP.Warranty.Domain.Shared;
using MediatR;

namespace CP.Warranty.Application.Abstractions.Messaging;

//public interface ICommandHandler<TCommand> : IRequestHandler<TCommand, Unit>
//    where TCommand : ICommand
//{
//}

public interface ICommandHandler<TCommand, TResponse>
    : IRequestHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
}
