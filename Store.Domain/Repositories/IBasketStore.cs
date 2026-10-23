using Store.Domain.Entities;

namespace Store.Domain.Repositories;

public interface IBasketStore 
{
    Task<Basket> GetOrCreateAsync(Guid buyerId, CancellationToken ct = default);
    Task<Basket?> GetAsync(Guid buyerId, CancellationToken ct = default);
    Task SaveAsync(Basket basket , CancellationToken ct = default);
    Task DeleteAsync(Guid buyerId, CancellationToken ct = default);
}
