using Store.Application.Identity.Dtos;
using Store.Application.Messaging;
using Store.Domain.Common;

namespace Store.Application.Identity.Commands;

public sealed record LoginCommand(string Email, string Password) : ICommand<Result<AuthResponse>>;



