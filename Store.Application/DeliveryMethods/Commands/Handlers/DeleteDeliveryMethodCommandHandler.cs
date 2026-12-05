using Store.Application.Messaging;
using Store.Domain.Common;
using Store.Domain.Common.Errors;
using Store.Domain.Entities;
using Store.Domain.Reposirories;

namespace Store.Application.DeliveryMethods.Commands.Handlers;

public class DeleteDeliveryMethodCommandHandler(IRepository<DeliveryMethod> repository, IUnitOfWork unitOfWork) : ICommandHandler<DeleteDeliveryMethodCommand, Result>
{
    public async Task<Result> HandleAsync(DeleteDeliveryMethodCommand command, CancellationToken ct = default)
    {
        var entity = await repository.GetByIdAsync(command.Id);
        if (entity is null)
            return Result.Failure(DeliveryMethodErrors.NotFound);
  
        repository.Delete(entity);
        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}
