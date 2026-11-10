using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Messaging
{
    public class Sender(IServiceProvider serviceProvider) : ISender
    {
        public Task<TResult> Send<TResult>(ICommand<TResult> command, CancellationToken ct = default)
        {
            var commandType = command.GetType();
            var handlerType = typeof(ICommandHandler<,>).MakeGenericType(commandType, typeof(TResult));
            var handler = serviceProvider.GetRequiredService(handlerType);

            var handle = handlerType.GetMethod(nameof(ICommandHandler<ICommand<TResult>, TResult>.HandleAsync))
                ?? throw new InvalidOperationException($"HandleAsyn not found for {commandType.Name}");

            return (Task<TResult>)handle.Invoke(handler, new object[] { command, ct })!;
        }

        public Task<TResult> Send<TResult>(IQuery<TResult> query, CancellationToken ct = default)
        {
            var queryType = query.GetType();
            var handlerType = typeof(IQueryHandler<,>).MakeGenericType(queryType, typeof(TResult));
            var handler = serviceProvider.GetRequiredService(handlerType);

            var handle = handlerType.GetMethod(nameof(IQueryHandler<IQuery<TResult>, TResult>.Handle))
                ?? throw new InvalidOperationException($"Handle not found for {queryType.Name}");

            return (Task<TResult>)handle.Invoke(handler, new object[] { query, ct })!;
        }
    }
}
