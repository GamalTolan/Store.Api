using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Messaging;

public interface ISender
{
    Task Send<TCommand>( TCommand command, CancellationToken ct = default) where TCommand : ICommand;

    Task<TResult> Send<TResult>(IQuery<TResult> query, CancellationToken ct = default);
}
