using Store.Application.Messaging;
using Store.Application.Orders.Dtos;
using Store.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Orders.Commands;

public sealed record CreateOrderPaymentCommand(Guid OrderId)
    : ICommand<Result<PaymentClientSecretResponse>>;
