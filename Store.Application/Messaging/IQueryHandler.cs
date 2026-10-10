using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Messaging;

public interface IQueryHandler<TQuery, TResult> where TQuery : IQuery<TResult>
{
    Task<TResult> Handle(TQuery query, CancellationToken ct = default);
}
