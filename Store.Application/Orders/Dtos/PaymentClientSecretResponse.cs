using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Orders.Dtos;

public sealed record PaymentClientSecretResponse(
Guid OrderId,
string PaymentIntentId,
string ClientSecret,
string Status,
string PublishableKey);
