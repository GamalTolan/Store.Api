using Store.Application.DeliveryMethods.Dtos;
using Store.Application.DeliveryMethods.Specifications;
using Store.Application.Messaging;
using Store.Domain.Common;
using Store.Domain.Common.Errors;
using Store.Domain.Entities;
using Store.Domain.Reposirories;

namespace Store.Application.DeliveryMethods.Commands.Handlers;

public class CreateDeliveryMethodCommandHandler(IRepository<DeliveryMethod> repository, IUnitOfWork unitOfWork) : ICommandHandler<CreateDeliveryMethodCommand, Result<DeliveryMethodResponse>>
{
    public async Task<Result<DeliveryMethodResponse>> HandleAsync(CreateDeliveryMethodCommand command, CancellationToken ct = default)
    {
        if (await repository.AnyAsync(new DeliveryMethodByNameSpecification(command.Name), ct))
            return Result<DeliveryMethodResponse>.Failure(DeliveryMethodErrors.NameAlreadyExists);

        var result = DeliveryMethod.Create(
            Guid.NewGuid(),
            command.Name,
            command.Price,
            command.EstimatedDeliveryTime,
            command.DisplayOrder,
            command.Description,
            command.IsAvailable
            );
        if (result.IsFailure)
            return Result<DeliveryMethodResponse>.Failure(result.Error);
        var entity = result.Value;
        repository.Add(entity);

        await unitOfWork.SaveChangesAsync(ct);

        return Result<DeliveryMethodResponse>.Success(ToResponse(entity));
    }
    private static DeliveryMethodResponse ToResponse(DeliveryMethod x) =>
      new(x.Id, x.Name, x.Description, x.Price, x.EstimatedDeliveryTime, x.IsAvailable, x.DisplayOrder);
}
