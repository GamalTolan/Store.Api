using Store.Domain.Common;

namespace Store.Application.Messaging;

public interface ICommandHandler<TCommand,TResult> where TCommand : ICommand<TResult>
{
    Task<TResult> HandleAsync(TCommand command, CancellationToken ct = default);
}
