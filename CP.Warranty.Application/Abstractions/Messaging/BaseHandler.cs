using CP.Warranty.Application.Abstractions.Databases;
using CP.Warranty.Persistence.Data;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Warranty.Application.Abstractions.Messaging;

public abstract class BaseHandler<TRequest, TResponse> : IRequestHandler<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    public BaseDbContext _contextRead { get; }
    public BaseDbContext _contextWrite { get; }

    protected BaseHandler(
        SysDbWriteContext contextWrite,
        SysDbReadContext contextRead
    )
    {
        _contextWrite = contextWrite;
        _contextRead = contextRead;
    }

    public abstract Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
}
