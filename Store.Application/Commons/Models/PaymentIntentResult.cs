using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Commons.Models;

public sealed record PaymentIntentResult(
    string PaymentIntentId,
    string ClientSecret,
    string Status,
    string PublishableKey);
