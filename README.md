# Store.Api

An e-commerce REST API built with **ASP.NET Core (.NET 10)**, organised in four layers. It covers a product catalogue, a Redis-backed shopping basket for guests and signed-in users, orders, Stripe payments, and JWT authentication with email verification and refresh-token rotation.

> **Project status:** in development. See [Known Issues](#known-issues) for behaviour that does not yet work as intended.

## Table of Contents

- [Key Features](#key-features)
- [Technologies & Tools](#technologies--tools)
- [Architecture Overview](#architecture-overview)
- [Project Structure](#project-structure)
- [Database Design](#database-design)
- [Authentication & Authorization](#authentication--authorization)
- [API Documentation](#api-documentation)
- [Installation & Setup](#installation--setup)
- [Configuration](#configuration)
- [Running the Project](#running-the-project)
- [Known Issues](#known-issues)
- [Future Improvements](#future-improvements)

## Key Features

- **Product catalogue:** paginated listing with search (name and description), brand and type filters, and sorting by name, price, brand or type.
- **Shopping basket:** guest baskets (`X-Buyer-Id` header), user baskets, and guest-to-user merge. Quantities are limited to 1–100 per item.
- **Orders:** created from the basket, with snapshots of product, shipping address and delivery method data. Users can list, view and cancel their own orders.
- **Payments:** Stripe PaymentIntents (card) and a signature-verified webhook.
- **Accounts:** registration with an emailed one-time code, login, refresh-token rotation with reuse detection, logout, profile and shipping addresses.
- **Delivery methods:** create, read, update and delete.
- **Cross-cutting:** a consistent response envelope, Result-based error handling, a global exception handler, soft delete and data seeding.

## Technologies & Tools

| Area | Technology |
|---|---|
| Runtime / framework | .NET 10, ASP.NET Core Web API |
| Data access | Entity Framework Core 10, SQL Server |
| Identity and security | ASP.NET Core Identity, JWT Bearer |
| Caching | `HybridCache`, Redis (`StackExchange.Redis`) |
| Payments | Stripe.net |
| Email | MailKit (SMTP with STARTTLS) |
| Validation | FluentValidation (validators are defined, [not yet executed](#known-issues)) |
| Mapping | Mapster (configured; current queries use explicit projections) |
| API documentation | Swagger (Swashbuckle) |

### Design Patterns

- **Layered / Clean Architecture** with dependencies pointing towards the domain.
- **CQRS-style commands and queries**, dispatched by a custom `ISender` (no MediatR).
- **Repository** and **Unit of Work**.
- **Specification** pattern for filtering, includes, ordering, paging and projection.
- **Result** pattern with typed errors instead of exceptions for most business failures.
- **Factory methods** on domain entities.
- **Options** pattern for configuration.
- **EF Core interceptor** for soft delete.

## Architecture Overview

```mermaid
flowchart TD
    Client([Client]) --> API["Store.Api<br/>Controllers, middleware"]
    API --> APP["Store.Application<br/>Commands, queries, specifications"]
    API --> INF["Store.Infrastructure<br/>EF Core, Identity, caching, payments, email"]
    INF --> APP
    APP --> DOM["Store.Domain<br/>Entities, errors, repository contracts"]
    INF --> SQL[(SQL Server)]
    INF --> REDIS[(Redis)]
    INF --> STRIPE[Stripe]
    INF --> SMTP[SMTP server]
```

The Application layer defines interfaces such as `IPaymentService`, `IEmailSender` and `ITokenGenerator`. Infrastructure implements them, and `Program.cs` wires the layers together:

```csharp
builder.Services.AddPresentation(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();
```

A typical request:

```mermaid
sequenceDiagram
    participant C as Controller
    participant S as ISender
    participant H as Handler
    participant R as Repository
    participant DB as SQL Server
    C->>S: Send(command or query)
    S->>H: Resolve handler from DI
    H->>R: Specification
    R->>DB: EF Core query
    DB-->>H: Data
    H-->>C: Result / Result of T
    C-->>C: Map to ApiResponse or error
```

Some basket reads call `IBasketStore` directly from the controller.

## Project Structure

```text
Store.Api.sln
├── Store.Api/                 # Presentation
│   ├── Controllers/
│   ├── Middlewares/           # GlobalExceptionMiddleware
│   ├── Models/                # Request models, ApiResponse
│   └── Program.cs
├── Store.Application/         # Use cases
│   ├── Basket/ Brands/ Types/ Products/
│   ├── DeliveryMethods/ Identity/ Orders/
│   ├── Commons/               # Interfaces, settings, templates
│   ├── Messaging/             # ICommand, IQuery, Sender
│   └── Specifications/
├── Store.Domain/              # Entities, Result, errors, contracts
└── Stoe.Infrastructure/       # Store.Infrastructure project
    ├── Caching/  Configurations/  DbContexts/
    ├── Identity/              # Identity context, JWT, OTP, email
    ├── Interceptors/  Payments/  Repositories/
    ├── Migrations/            # Store context migrations
    └── Seeding/
```

> The Infrastructure folder is named `Stoe.Infrastructure`; the project file inside it is `Store.Infrastructure.csproj`.

## Database Design

There are two `DbContext` classes using the same `DefaultConnection` string:

| Context | Contents | Migrations history table |
|---|---|---|
| `StoreDbContext` | Catalogue, delivery methods, addresses, orders | default |
| `StoreIdentityDbContext` | ASP.NET Identity tables and `RefreshTokens` | `__IdentityMigrationHistory` |

### Store Entities

```mermaid
erDiagram
    Brands ||--o{ Products : has
    Types ||--o{ Products : categorises
    DeliveryMethods ||--o{ orders : "used by"
    orders ||--|{ OrderItems : contains

    Brands {
        guid Id PK
        string Name
    }
    Types {
        guid Id PK
        string Name
    }
    Products {
        guid Id PK
        string Name
        string Description
        string PictureUrl
        decimal Price
        guid BrandId FK
        guid ProductTypeId FK
    }
    DeliveryMethods {
        guid Id PK
        string Name
        decimal Price
        string EstimatedDeliveryTime
        bool IsAvailable
        int DisplayOrder
    }
    orders {
        guid Id PK
        guid UserId
        int Status
        guid DeliveryMethodId FK
        decimal SubTotal
        decimal ShippingCost
        decimal Total
        string PaymentIntentId
        datetime PaidAt
    }
    OrderItems {
        guid Id PK
        guid OrderId FK
        guid ItemOrdered_ProductId
        string ItemOrdered_ProductName
        decimal ItemOrdered_UnitPrice
        int Quantity
    }
    UserAddresses {
        guid Id PK
        guid UserId
        string City
        string Street
        bool IsDefaultShipping
    }
```

The diagram shows selected columns.

- `UserId` on `orders`, `UserAddresses` and `RefreshTokens` is a logical reference to `AspNetUsers`. No database foreign key is defined.
- `OrderItems` stores an owned `ProductItemOrdered` snapshot, so later product changes do not alter past orders.
- Baskets are **not** in SQL Server. They are cached under `basket:{buyerId}`.
- Entities deriving from `BaseEntity` are soft-deleted (`IsDeleted`), and most have a global query filter.

### Order Status

```mermaid
stateDiagram-v2
    [*] --> Pending
    Pending --> Processing : payment_intent.succeeded
    Pending --> Cancelled : user cancels
```

`Shipped` and `Delivered` exist in the enum, but no code sets them yet.

## Authentication & Authorization

### Flow

```mermaid
sequenceDiagram
    actor U as User
    participant API
    participant Redis
    participant Mail as SMTP
    U->>API: POST /api/Auth/register
    API->>Redis: Store OTP with expiry
    API->>Mail: Send code
    U->>API: POST /api/Auth/confirm-email
    API->>Redis: Validate and consume OTP
    U->>API: POST /api/Auth/login
    API-->>U: Access token and refresh token
    U->>API: POST /api/Auth/refresh-token
    API-->>U: New token pair (old one revoked)
```

### Details

| Item | Implementation |
|---|---|
| Access token | JWT, HMAC-SHA256, 15 minutes by default, zero clock skew |
| Claims | user id, email, display name, roles |
| Refresh token | 64 random bytes, stored only as a SHA-256 hash, 7 days by default |
| Rotation | Each refresh revokes the old token. Reusing a revoked token revokes all active tokens for that user |
| OTP | Cryptographically random, 6 digits, 15 minutes, 5 failed attempts, single use, protected by a Redis lock |
| Passwords | Minimum 8 characters plus ASP.NET Identity's default complexity rules |
| Email | Unique, and confirmation is required to log in |

### Roles

`SuperAdmin`, `Admin` and `User` are seeded. New registrations receive `User`. **No endpoint currently restricts access by role.** `[Authorize]` is applied only to `UserController` and `OrderController`.

## API Documentation

Swagger UI is available at `/swagger` in the Development environment.

Send protected requests with `Authorization: Bearer <access-token>`.

### Endpoints

**Authentication** (public)

| Method | Route | Purpose |
|---|---|---|
| POST | `/api/Auth/register` | Register and send a verification code |
| POST | `/api/Auth/confirm-email` | Confirm email with the code |
| POST | `/api/Auth/login` | Get access and refresh tokens |
| POST | `/api/Auth/refresh-token` | Rotate tokens |
| POST | `/api/Auth/logout` | Revoke a refresh token |

**Catalogue** (public)

| Method | Route | Purpose |
|---|---|---|
| GET | `/api/Products` | Paged, filtered and sorted products |
| GET | `/api/Products/{id}` | Product details |
| GET | `/api/Brands` | All brands |
| GET | `/api/Types` | All product types |

`GET /api/Products` query parameters:

| Parameter | Default | Notes |
|---|---|---|
| `PageNumber` | 1 | |
| `PageSize` | 5 | |
| `Search` | — | Matches name or description |
| `BrandId`, `TypeId` | — | GUIDs |
| `ProductStoreField` | `Name` | `Name`, `Price`, `Brand`, `Type` |
| `IsDescending` | `false` | |

**Basket** (token, or `X-Buyer-Id: <guid>` for guests)

| Method | Route | Purpose |
|---|---|---|
| GET | `/api/Basket` | Get or create the basket |
| POST | `/api/Basket/items` | Add an item |
| PUT | `/api/Basket/items/{productId}` | Change quantity |
| DELETE | `/api/Basket/items/{productId}` | Remove an item |
| DELETE | `/api/Basket` | Clear the basket |
| POST | `/api/Basket/merge` | Merge a guest basket (needs token **and** header) |

**Delivery methods** (currently public, including writes)

| Method | Route | Purpose |
|---|---|---|
| GET | `/api/DeliveryMethod` | Available methods, in display order |
| GET | `/api/DeliveryMethod/{id}` | One method |
| POST | `/api/DeliveryMethod/create` | Create |
| PUT | `/api/DeliveryMethod/update/{id}` | Update |
| DELETE | `/api/DeliveryMethod/delete/{id}` | Soft delete |

**User** (token required)

| Method | Route | Purpose |
|---|---|---|
| GET | `/api/User/me` | Current profile ([currently fails](#known-issues)) |
| PUT | `/api/User/me` | Update display name |
| GET | `/api/User/me/addresses` | List addresses ([currently fails](#known-issues)) |
| POST | `/api/User/me/addresses` | Add an address |

**Orders and payments**

| Method | Route | Auth | Purpose |
|---|---|---|---|
| GET | `/api/Order?PageNumber=1&PageSize=10` | Token | My orders |
| GET | `/api/Order/getById/{id}` | Token | Order details |
| POST | `/api/Order/create` | Token | Create from basket ([currently fails](#known-issues)) |
| POST | `/api/Order/{id}/cancel` | Token | Cancel a pending order |
| POST | `/api/Order/{id}/payment` | Token | Create or update a PaymentIntent |
| POST | `/api/Payment/webhook` | Stripe signature | Payment events |

### Examples

Register:

```http
POST /api/Auth/register
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "Str0ng!Pass",
  "displayName": "Sample User"
}
```

Add to a guest basket:

```http
POST /api/Basket/items
X-Buyer-Id: 3fa85f64-5717-4562-b3fc-2c963f66afa6
Content-Type: application/json

{
  "productId": "<product-guid>",
  "quantity": 2
}
```

Successful paged response:

```json
{
  "data": [],
  "success": true,
  "message": "Products retrieved successfully.",
  "meta": {
    "traceId": "<trace-id>",
    "paginationMeta": {
      "page": 1,
      "pageSize": 5,
      "totalCount": 0,
      "totalPages": 0,
      "hasPrevious": false,
      "hasNext": false
    }
  }
}
```

Business error (the `titel` key is spelled this way in the current code):

```json
{
  "type": "",
  "titel": "Not Found",
  "statusCode": 404,
  "details": "Product is not found",
  "traceId": "<trace-id>"
}
```

## Installation & Setup

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server
- Redis (**required**: the application does not start without a connection string)
- SMTP account, for registration
- Stripe account and [Stripe CLI](https://stripe.com/docs/stripe-cli), for payments
- Internet access on first run (products are seeded from a hosted JSON file)

### Steps

```bash
git clone https://github.com/GamalTolan/Store.Api.git
cd Store.Api
dotnet restore
```

Start Redis, for example with Docker:

```bash
docker run -d --name store-redis -p 6379:6379 redis
```

Set your [configuration](#configuration), then apply **both** sets of migrations. Automatic migration is disabled in `Program.cs`.

```bash
dotnet tool install --global dotnet-ef

dotnet ef database update --context StoreDbContext \
  --project Stoe.Infrastructure --startup-project Store.Api

dotnet ef database update --context StoreIdentityDbContext \
  --project Stoe.Infrastructure --startup-project Store.Api
```

## Configuration

Keep secrets out of source control. Use [user secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) or environment variables (for example `Jwt__Secret`).

```bash
dotnet user-secrets init --project Store.Api
dotnet user-secrets set "Jwt:Secret" "<long-random-secret>" --project Store.Api
```

User secrets override `appsettings.Development.json` when running in Development.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=StoreDb;Trusted_Connection=True;TrustServerCertificate=True",
    "Redis": "localhost:6379"
  },
  "Jwt": {
    "Secret": "<at-least-32-characters>",
    "Issuer": "https://localhost:7037",
    "Audience": "https://localhost:7037",
    "AccesTokenExpirationMinutes": 15,
    "RefreshTokenExpirationDayes": 7
  },
  "Email": {
    "FromEmail": "<sender@example.com>",
    "FromName": "Store",
    "Host": "smtp.gmail.com",
    "Port": 587,
    "Username": "<smtp-username>",
    "Password": "<smtp-password>"
  },
  "EmailVerification": {
    "CodeLength": 6,
    "ExpirationMinutes": 15,
    "MaxFailedAttempts": 5
  },
  "Stripe": {
    "SecretKey": "<sk_test_...>",
    "PublishableKey": "<pk_test_...>",
    "WebhookSecret": "<whsec_...>",
    "Currency": "usd"
  },
  "CachedAggregate": {
    "Basket": {
      "AbsoluteExpirationDays": 30,
      "SlidingExpirationDays": 7,
      "LocalCacheExpirationMinutes": 5,
      "SlidingRefreshThresholdMinutes": 30
    }
  },
  "Seed": {
    "SuperAdmin": {
      "Email": "<admin@example.com>",
      "Password": "<strong-password>",
      "DisplayName": "Super Admin"
    }
  }
}
```

> `AccesTokenExpirationMinutes` and `RefreshTokenExpirationDayes` must be spelled exactly as shown, because the code binds to these names.

## Running the Project

```bash
dotnet run --project Store.Api --launch-profile https
```

| URL | Description |
|---|---|
| `https://localhost:7037/swagger` | Swagger UI |
| `http://localhost:5256` | HTTP endpoint |

In Development, startup seeds roles, the optional SuperAdmin, brands, types, products and delivery methods. Apply the migrations first.

To receive Stripe webhooks locally:

```bash
stripe listen --forward-to https://localhost:7037/api/Payment/webhook
```

Copy the printed signing secret into `Stripe:WebhookSecret`.

## Known Issues

Found by reading the source code. These have not been confirmed by running the application, and there is no automated test project.

| Issue | Effect |
|---|---|
| `OrderController.Create` passes `DeliveryMethodId` and `ShippingAddressId` to `CreateOrderCommand` in reverse order | Order creation fails for valid requests |
| `GetCurrentUserQueryHandler` and `GetUserAddressesQueryHandler` are not registered in DI | `GET /api/User/me` and `GET /api/User/me/addresses` return 500 |
| Delivery method write endpoints have no authorization | Anyone can create, change or delete them |
| FluentValidation validators are registered but never invoked | Their rules are not enforced; for example `PageNumber=0` is not rejected cleanly |
| `Basket.AddItem` continues after increasing an existing item's quantity | The same product can appear as duplicate lines |
| Some basket quantity results are ignored | An invalid quantity can return success without changing anything |
| `ShippingCost` is never assigned | Order totals exclude the delivery price |
| `CreatedAt` is never assigned | Ordering order history by date is not meaningful |
| `RefreshTokenConfiguration` is not applied to the Identity context | No unique index or length limit on the token hash |
| Cache expiry takes the longer of the absolute and sliding periods, and saving resets the creation time | Basket lifetime does not follow the configured policy |
| A missing product is returned as a successful result | `GET /api/Products/{id}` returns 200 with null data instead of 404 |

## Future Improvements

Suggestions, none of which are implemented yet:

- Fix the known issues above.
- Run validators automatically in the command/query pipeline.
- Add role-based authorization and administration endpoints for the catalogue and order status.
- Add unit and integration tests, and CI.
- Add rate limiting and account lockout for authentication endpoints.
- Use the existing HTML email template; registration currently sends a plain message body.
- Enable EF sensitive data logging only in Development (it is always on).
- Return standard `ProblemDetails` for business errors.
- Add Docker support.
- Remove template leftovers (`WeatherForecast.cs`, the sample request in `Store.Api.http`).

---

No license file is currently included in the repository.
