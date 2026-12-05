using Store.Application.DeliveryMethods.Dtos;
using Store.Application.DeliveryMethods.Specifications;
using Store.Application.Messaging;
using Store.Domain.Common;
using Store.Domain.Common.Errors;
using Store.Domain.Entities;
using Store.Domain.Reposirories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.DeliveryMethods.Commands.Handlers;

public class UpdateDeliveryMethodCommandHandler(IRepository<DeliveryMethod> repository, IUnitOfWork unitOfWork) : ICommandHandler<UpdateDeliveryMethodCommand, Result<DeliveryMethodResponse>>
{
    public async Task<Result<DeliveryMethodResponse>> HandleAsync(UpdateDeliveryMethodCommand command, CancellationToken ct = default)
    {
        var entity = await repository.GetByIdAsync(command.Id, ct);
        if (entity is null)
            return Result<DeliveryMethodResponse>.Failure(DeliveryMethodErrors.NotFound);

        if (await repository.AnyAsync(new DeliveryMethodByNameSpecification(command.Name, command.Id),ct))
            return Result<DeliveryMethodResponse>.Failure(DeliveryMethodErrors.NameAlreadyExists);

        var updateResult = entity.Update(
            command.Name,
            command.Price,
            command.EstimatedDeliveryTime,
            command.DisplayOrder,
            command.Description,
            command.IsAvailable);

        if (updateResult.IsFailure)
            return Result<DeliveryMethodResponse>.Failure(updateResult.Error);

        repository.Update(entity);
        await unitOfWork.SaveChangesAsync(ct);

        return Result<DeliveryMethodResponse>.Success(new DeliveryMethodResponse(
            entity.Id,
            entity.Name,
            entity.Description,
            entity.Price,
            entity.EstimatedDeliveryTime,
            entity.IsAvailable,
            entity.DisplayOrder));
            




    }
}
