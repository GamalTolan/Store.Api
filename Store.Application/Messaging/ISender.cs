using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Store.Application.Messaging;

public interface ISender
{
    Task<TResult> Send<TResult>(ICommand<TResult> command, CancellationToken ct = default);

    Task<TResult> Send<TResult>(IQuery<TResult> query, CancellationToken ct = default);
}
