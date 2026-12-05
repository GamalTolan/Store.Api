using Microsoft.Extensions.Options;
using Store.Application.Commons.Interfaces;
using Store.Application.Commons.Models;
using Store.Application.Commons.Settings;
using Store.Application.Messaging;
using Store.Application.Orders.Dtos;
using Store.Application.Orders.Specifications;
using Store.Domain.Common;
using Store.Domain.Common.Errors;
using Store.Domain.Entities;
using Store.Domain.Reposirories;

namespace Store.Application.Orders.Commands.Handlers;

public sealed class CreateOrderPaymentCommandHandler(
ICurrentUserService currentUser,
IRepository<Order> orderRepository,
IUnitOfWork unitOfWork,
IPaymentService paymentService,
IOptions<StripeSettings> stripeOptions)
: ICommandHandler<CreateOrderPaymentCommand, Result<PaymentClientSecretResponse>>
{
    public async Task<Result<PaymentClientSecretResponse>> HandleAsync(CreateOrderPaymentCommand command, CancellationToken ct = default)
    {
        if (currentUser.Id is null)
            return Result<PaymentClientSecretResponse>.Failure(OrderErrors.Unauthorized);

        var order = await orderRepository.FirstOrDefaultAsync(
            new OrderByUserSpecification(currentUser.Id.Value, command.OrderId),
            ct);

        if (order is null)
            return Result<PaymentClientSecretResponse>.Failure(OrderErrors.NotFound);

        if (order.Status != OrderStatus.Pending)
            return Result<PaymentClientSecretResponse>.Failure(OrderErrors.InvalidPaymentState);

        var currency = stripeOptions.Value.Currency;
        var amountInSmallestUnit = (long)Math.Round(
            order.Total * 100m, MidpointRounding.AwayFromZero);

        Result<PaymentIntentResult> intentResult;

        if (string.IsNullOrWhiteSpace(order.PaymentIntentId))
        {
            intentResult = await paymentService.CreatePaymentIntentAsync(
                amountInSmallestUnit,
                currency,
                order.Id,
                ct);
        }
        else
        {
            intentResult = await paymentService.UpdatePaymentIntentAsync(
                order.PaymentIntentId,
                amountInSmallestUnit,
                order.Id,
                ct);
        }

        if (intentResult.IsFailure)
            return Result<PaymentClientSecretResponse>.Failure(intentResult.Error);

        var attach = order.AttachPaymentIntent(intentResult.Value.PaymentIntentId);
        if (attach.IsFailure)
            return Result<PaymentClientSecretResponse>.Failure(attach.Error);

        orderRepository.Update(order);
        await unitOfWork.SaveChangesAsync(ct);

        var value = intentResult.Value;
        return Result<PaymentClientSecretResponse>.Success(
            new PaymentClientSecretResponse(
                order.Id,
                value.PaymentIntentId,
                value.ClientSecret,
                value.Status,
                value.PublishableKey));
    }
}