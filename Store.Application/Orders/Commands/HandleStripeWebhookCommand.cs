using Store.Application.Messaging;
using Store.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Orders.Commands;

    public sealed record HandleStripeWebhookCommand(
     string Payload,
     string Signature) : ICommand<Result>;
