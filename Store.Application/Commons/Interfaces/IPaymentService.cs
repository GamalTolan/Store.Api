using Store.Application.Commons.Models;
using Store.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Commons.Interfaces;

public interface IPaymentService
{
Task<Result<PaymentIntentResult>> CreatePaymentIntentAsync(
        long amountInSmallestUnit,
        string currency,
        Guid orderId,
        CancellationToken ct = default);

Task<Result<PaymentIntentResult>> UpdatePaymentIntentAsync(
    string paymentIntentId,
    long amountInSmallestUnit,
    Guid orderId,
    CancellationToken ct = default);

/// <summary>Verify Stripe-Signature and map to a typed webhook event.</summary>
Result<StripeWebhookEvent> ParseWebhook(string jsonPayload, string stripeSignature);

/// <summary>Called when payment_intent.succeeded.</summary>
Task PaymentSucceeded(string paymentIntentId, CancellationToken ct = default);

/// <summary>Called when payment_intent.payment_failed.</summary>
Task PaymentFailed(string paymentIntentId, CancellationToken ct = default);
}
 

