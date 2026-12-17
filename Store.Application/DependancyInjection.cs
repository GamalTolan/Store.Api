using FluentValidation;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;
using Store.Application.Basket.Commands;
using Store.Application.Basket.Commands.Handlers;
using Store.Application.Basket.Dtos;
using Store.Application.Brands.Dtos;
using Store.Application.Brands.Queries;
using Store.Application.Brands.Queries.Handlers;
using Store.Application.Commons.Options;
using Store.Application.DeliveryMethods.Commands;
using Store.Application.DeliveryMethods.Commands.Handlers;
using Store.Application.DeliveryMethods.Dtos;
using Store.Application.DeliveryMethods.Queries;
using Store.Application.DeliveryMethods.Queries.Handlers;
using Store.Application.Identity.Commands;
using Store.Application.Identity.Commands.Handlers;
using Store.Application.Identity.Dtos;
using Store.Application.Messaging;
using Store.Application.Orders.Commands;
using Store.Application.Orders.Commands.Handlers;
using Store.Application.Orders.Dtos;
using Store.Application.Orders.Queries;
using Store.Application.Orders.Queries.Handlers;
using Store.Application.Products.Dtos;
using Store.Application.Products.Queries;
using Store.Application.Products.Queries.Handlers;
using Store.Application.Products.Qureies;
using Store.Application.Products.Validator;
using Store.Application.Types.Dtos;
using Store.Application.Types.Queries;
using Store.Application.Types.Queries.Handlers;
using Store.Domain.Common;
using Store.Domain.Reposirories;

namespace Store.Application;

public static class DependancyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection service)
    {
        var config = TypeAdapterConfig.GlobalSettings;
        config.Scan(typeof(MappingConfig).Assembly);
        service.AddSingleton(config);
        service.AddScoped<IMapper, ServiceMapper>();
        service.AddScoped<ISender, Sender>();
        service.AddScoped<IQueryHandler<GetByIdProductQuery, Result<GetByIdProductResponse>>, GetByIdProductQueryHandler>();
        service.AddScoped<IQueryHandler<GetAllProductsQuery, Result<IReadOnlyList<GetAllProductsResponse>>>, GetAllProductsQueryHandler>();
        service.AddScoped<IQueryHandler<GetAllTypesQuery, Result<IReadOnlyList<GetAllTypesResponse>>>, GetAllTypesQueryHandler>();
        service.AddScoped<IQueryHandler<GetAllBrandsQuery, Result<IReadOnlyList<GetAllBrandsResponse>>>, GetAllBrandsQueryHandler>();
        service.AddScoped<IQueryHandler<GetPagedProductsQuery, Result<PagedResult<GetAllProductsResponse>>>, GetPagedProductsQueryHandler>();
        service.AddScoped<ICommandHandler<AddBasketItemCommand, Result<GetBasketResponse>>, AddBasketItemCommandHandler>();
        service.AddScoped<ICommandHandler<ClearBasketCommand, Result<GetBasketResponse>>, ClearBasketCommandHandler>();
        service.AddScoped<ICommandHandler<MergeBasketCommand, Result<GetBasketResponse>>, MergeBasketCommandHandler>();
        service.AddScoped<ICommandHandler<RemoveBasketItemeCommand, Result<GetBasketResponse>>, RemoveBasketItemeCommandHandler>();
        service.AddScoped<ICommandHandler<UpdateBasketItemQuantityCommand, Result<GetBasketResponse>>, UpdateBasketItemQuantityCommandHandler>();
        service.AddScoped<ICommandHandler<LoginCommand, Result<AuthResponse>>, LoginCommandHandler>();
        service.AddScoped<ICommandHandler<RegisterCommand, Result<EmailSentResponse>>, RegisterCommandHandler>();
        service.AddScoped<ICommandHandler<RefreshTokenCommand, Result<AuthResponse>>, RefreshTokenCommandHandler>();
        service.AddScoped<ICommandHandler<LogoutCommand, Result>, LogoutCommandHandler>();
        service.AddScoped<ICommandHandler<ConfirmEmailCommand, Result>, ConfirmEmailCommandHandler>();
        service.AddScoped<ICommandHandler<AddUserAddressCommand, Result<UserAddressResponse>>, AddUserAddressCommandHandler>();
        service.AddScoped<ICommandHandler<UpdateProfileCommand,Result<UserProfileResponse>>,UpdateProfileCommandHandler>();
        service.AddScoped<IQueryHandler<GetDeliveryMethodByIdQuery, Result<DeliveryMethodResponse>>, GetDeliveryMethodByIdQueryHandler>();
        service.AddScoped<IQueryHandler<GetDeliveryMethodsQuery, Result<IReadOnlyList<DeliveryMethodResponse>>>, GetDeliveryMethodsQueryHandler>();
        service.AddScoped<ICommandHandler<CreateDeliveryMethodCommand, Result<DeliveryMethodResponse>>, CreateDeliveryMethodCommandHandler>();
        service.AddScoped<ICommandHandler<DeleteDeliveryMethodCommand, Result>, DeleteDeliveryMethodCommandHandler>();
        service.AddScoped<ICommandHandler<UpdateDeliveryMethodCommand, Result<DeliveryMethodResponse>>, UpdateDeliveryMethodCommandHandler>();
        service.AddScoped<ICommandHandler<CreateOrderCommand, Result<OrderResponse>>, CreateOrderCommandHandler>();
        service.AddScoped<ICommandHandler<CancelOrderCommand, Result<OrderResponse>>, CancelOrderCommandHandler>();
        service.AddScoped<ICommandHandler<CreateOrderPaymentCommand, Result<PaymentClientSecretResponse>>, CreateOrderPaymentCommandHandler>();
        service.AddScoped<ICommandHandler<HandleStripeWebhookCommand, Result>, HandleStripeWebhookCommandHandler>();
        // Queries
        service.AddScoped<IQueryHandler<GetOrderByIdQuery, Result<OrderResponse>>, GetOrderByIdQueryHandler>();
        service.AddScoped<IQueryHandler<GetMyOrdersPagedQuery, Result<PagedResult<OrderResponse>>>, GetMyOrdersPagedQueryHandler>();
        service.AddValidatorsFromAssembly(typeof(GetPagedProductsQueryValidator).Assembly);
        return service;
    }


}
