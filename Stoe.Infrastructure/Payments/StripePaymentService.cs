using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Store.Application.Commons.Interfaces;
using Store.Application.Commons.Models;
using Store.Application.Commons.Settings;
using Store.Application.Orders.Specifications;
using Store.Domain.Common;
using Store.Domain.Common.Errors;
using Store.Domain.Entities;
using Store.Domain.Reposirories;
using Stripe;

namespace Store.Infrastructure.Payments;

public class StripePaymentService(
    IOptions<StripeSettings> stripeOptions,
    IRepository<Order> orderRepository,
    IUnitOfWork unitOfWork,
    ILogger<StripePaymentService> logger
    ) : IPaymentService
{
    private readonly StripeSettings _stripeSettings = stripeOptions.Value;
    public async Task<Result<PaymentIntentResult>> CreatePaymentIntentAsync(long amountInSmallestUnit, string currency, Guid orderId, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(_stripeSettings.SecretKey))
            return Result<PaymentIntentResult>.Failure(OrderErrors.PaymentFailed);
        if(amountInSmallestUnit<1)
             return Result<PaymentIntentResult>.Failure(OrderErrors.PaymentFailed);
        StripeConfiguration.ApiKey = _stripeSettings.SecretKey;
        var service = new PaymentIntentService();
        var requestOptions = new RequestOptions
        {
            IdempotencyKey = $"payment_intent_order_{orderId}"
        };

        try
        {
            var paymentIntent = await service.CreateAsync(
                new PaymentIntentCreateOptions
                {
                    Amount = amountInSmallestUnit,
                    Currency = currency.ToLower(),
                    AllowedPaymentMethodTypes = ["card"],
                    Metadata = new Dictionary<string, string>
                    {
                        ["OrderId"] = orderId.ToString()
                    }
                },
                requestOptions,
                ct
                );

            logger.LogInformation(
                "Created PaymentIntent {Id} for Order {OrderId}",
                paymentIntent.Id, orderId);

            return ToResult(paymentIntent);
        }
        catch (StripeException ex) 
        {
            logger.LogError(ex, "Stripe create failed for Order {OrderId}", orderId);
            return Result<PaymentIntentResult>.Failure(OrderErrors.PaymentFailed);
        }


    }


    public async Task<Result<PaymentIntentResult>> UpdatePaymentIntentAsync(string paymentIntentId, long amountInSmallestUnit, Guid orderId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_stripeSettings.SecretKey))
            return Result<PaymentIntentResult>.Failure(OrderErrors.PaymentFailed);

        if (string.IsNullOrWhiteSpace(paymentIntentId))
            return Result<PaymentIntentResult>.Failure(OrderErrors.InvalidPaymentIntent);

        if (amountInSmallestUnit < 1)
            return Result<PaymentIntentResult>.Failure(OrderErrors.PaymentFailed);

        StripeConfiguration.ApiKey = _stripeSettings.SecretKey;

        var service = new PaymentIntentService();
        var requestOptions = new RequestOptions
        {
            IdempotencyKey = $"payment_intent_order_{orderId}_update"
        };

        try
        {
            var paymentIntent = await service.UpdateAsync(
                paymentIntentId,
                new PaymentIntentUpdateOptions { Amount = amountInSmallestUnit },
                requestOptions,
                ct);

            logger.LogInformation(
                "Updated PaymentIntent {Id} for Order {OrderId}",
                paymentIntent.Id, orderId);

            return ToResult(paymentIntent);
        }
        catch (StripeException ex)
        {
            logger.LogError(ex, "Stripe update failed for Order {OrderId}", orderId);
            return Result<PaymentIntentResult>.Failure(OrderErrors.PaymentFailed);
        }
    }

    public async Task PaymentSucceeded(string paymentIntentId, CancellationToken ct = default)
    {
        var order = await orderRepository.FirstOrDefaultAsync(
             new OrderByPaymentIntentSpecification(paymentIntentId),
             ct);

        if (order is null)
        {
            logger.LogWarning(
                "PaymentSucceeded: no order for PaymentIntent {Id}", paymentIntentId);
            return;
        }

        var paid = order.MarkAsPaid(paymentIntentId);
        if (paid.IsFailure)
        {
            logger.LogWarning(
                "PaymentSucceeded MarkAsPaid failed for {OrderId}: {Error}",
                order.Id, paid.Error.Code);
            return;
        }
        orderRepository.Update(order);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "Payment succeeded for Order {OrderId}, Intent {IntentId}",
            order.Id, paymentIntentId);
    }

    public Task PaymentFailed(string paymentIntentId, CancellationToken ct = default)
    {
        logger.LogWarning("Payment failed for PaymentIntent {PaymentIntentId}", paymentIntentId);
        return Task.CompletedTask;
    }

    public Result<StripeWebhookEvent> ParseWebhook(string jsonPayload, string stripeSignature)
    {
        if (string.IsNullOrWhiteSpace(_stripeSettings.WebhookSecret)
            || string.IsNullOrWhiteSpace(jsonPayload)
            || string.IsNullOrWhiteSpace(stripeSignature))
            return Result<StripeWebhookEvent>.Failure(OrderErrors.InvalidWebhook);

        try
        {
            var stripeEvent = EventUtility.ConstructEvent(
                jsonPayload,
                stripeSignature,
                _stripeSettings.WebhookSecret);

            logger.LogInformation(
                "Webhook received: {Type} | EventId: {Id}",
                stripeEvent.Type, stripeEvent.Id);

            var paymentIntentId = stripeEvent.Data.Object is PaymentIntent intent
                ? intent.Id
                : string.Empty;

            return Result<StripeWebhookEvent>.Success(new StripeWebhookEvent(
                stripeEvent.Type,
                paymentIntentId));
        }
        catch (StripeException ex)
        {
            logger.LogError(ex, "Webhook signature verification failed.");
            return Result<StripeWebhookEvent>.Failure(OrderErrors.InvalidWebhook);
        }
    }

    private Result<PaymentIntentResult> ToResult(PaymentIntent paymentIntent)
    {
        if (string.IsNullOrWhiteSpace(paymentIntent.ClientSecret))
            return Result<PaymentIntentResult>.Failure(OrderErrors.PaymentFailed);

        return Result<PaymentIntentResult>.Success(new PaymentIntentResult(
            paymentIntent.Id,
            paymentIntent.ClientSecret,
            paymentIntent.Status,
            _stripeSettings.PublishableKey));
    }
}
