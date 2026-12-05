using Store.Application.Commons.Interfaces;
using Store.Application.Messaging;
using Store.Application.Orders.Dtos;
using Store.Application.Orders.Specifications;
using Store.Domain.Common;
using Store.Domain.Common.Errors;
using Store.Domain.Entities;
using Store.Domain.Reposirories;
using Store.Domain.Repositories;

namespace Store.Application.Orders.Commands.Handlers
{
    public class CreateOrderCommandHandler(
        ICurrentUserService currentUser,
        IRepository<DeliveryMethod> deliveryMethodRepository,
        IRepository<Order> orderRepository,
        IReadRepository<UserAddress> userAddressRepository,
        IBasketStore basketStore,
        IUnitOfWork unitOfWork
        ) : ICommandHandler<CreateOrderCommand, Result<OrderResponse>>
    {
        public async Task<Result<OrderResponse>> HandleAsync(CreateOrderCommand command, CancellationToken ct = default)
        {
            if (currentUser.Id == Guid.Empty)
                return Result<OrderResponse>.Failure(OrderErrors.Unauthorized);

            var deliveryMethod = await deliveryMethodRepository.GetByIdAsync(command.DeliveryMethodId, ct);
            if (deliveryMethod is null)
                return Result<OrderResponse>.Failure(DeliveryMethodErrors.NotFound);
            var address = await userAddressRepository.FirstOrDefaultAsync(new AddressForUserOrderSpecification(currentUser.Id.Value, command.ShippingAddressId), ct);
            if (address is null)
                return Result<OrderResponse>.Failure(OrderErrors.ShippingAddressNotFound);


            var basket = await basketStore.GetAsync(currentUser.Id.Value, ct);
            if (basket is null || basket.Items.Count == 0)
                return Result<OrderResponse>.Failure(OrderErrors.EmptyBasket);

            var items = basket.Items
                .Select(i => (i.ProductId, i.ProductName, i.PictureUrl, i.UnitPrice, i.Quantity))
                .ToList();

            var result = Order.Create(
                Guid.NewGuid(),
                currentUser.Id.Value,
                deliveryMethod,
                address,
                items
                );

            if (result.IsFailure)
                return Result<OrderResponse>.Failure(result.Error);

            var order = result.Value;
            orderRepository.Add(order);
            await unitOfWork.SaveChangesAsync(ct);

            basket.Clear();
            await basketStore.SaveAsync(basket, ct);

            return Result<OrderResponse>.Success(OrderMapping.Response(order));

        }
    }
}
