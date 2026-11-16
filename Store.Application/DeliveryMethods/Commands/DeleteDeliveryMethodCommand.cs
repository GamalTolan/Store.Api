using Store.Application.Messaging;
using Store.Domain.Common;

namespace Store.Application.DeliveryMethods.Commands;

public sealed record DeleteDeliveryMethodCommand(Guid Id) : ICommand<Result>;