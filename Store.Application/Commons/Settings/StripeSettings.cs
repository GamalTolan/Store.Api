using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Commons.Settings;

public class StripeSettings
{
    public const string SectionName = "Stripe";

    public string SecretKey { get; set; } = null!;
    public string PublishableKey { get; set; } = null!;
    public string WebhookSecret { get; set; } = null!;
    public string Currency { get; set; } = "usd";
}
