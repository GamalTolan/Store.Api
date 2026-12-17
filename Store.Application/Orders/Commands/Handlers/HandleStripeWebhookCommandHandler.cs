using Store.Application.Commons.Interfaces;
using Store.Application.Messaging;
using Store.Domain.Common;
using Store.Domain.Common.Errors;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Orders.Commands.Handlers
{
    public class HandleStripeWebhookCommandHandler(IPaymentService paymentService) : ICommandHandler<HandleStripeWebhookCommand, Result>
    {
        private const string PaymentIntentSucceeded = "payment_intent.succeeded";
        private const string PaymentIntentPaymentFailed = "payment_intent.payment_failed";

        
        public async Task<Result> HandleAsync(HandleStripeWebhookCommand command, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(command.Signature))
                return Result.Failure(OrderErrors.InvalidWebhook);

            var parsed = paymentService.ParseWebhook(command.Payload, command.Signature);
            if (parsed.IsFailure)
                return Result.Failure(parsed.Error);

            var stripeEvent = parsed.Value;

            switch (stripeEvent.EventType)
            {
                case PaymentIntentSucceeded:
                    if (!string.IsNullOrWhiteSpace(stripeEvent.PaymentIntentId))
                        await paymentService.PaymentSucceeded(stripeEvent.PaymentIntentId, ct);
                    break;

                case PaymentIntentPaymentFailed:
                    if (!string.IsNullOrWhiteSpace(stripeEvent.PaymentIntentId))
                        await paymentService.PaymentFailed(stripeEvent.PaymentIntentId, ct);
                    break;
            }

            return Result.Success();
        }
    }
}
