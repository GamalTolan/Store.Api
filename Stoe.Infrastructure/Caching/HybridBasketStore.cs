using Store.Domain.Entities;
using Store.Domain.Repositories;

namespace Store.Infrastructure.Caching;

public class HybridBasketStore(ICachedAggregateStore<Basket> store) : IBasketStore
{

    public async Task<Basket> GetOrCreateAsync(Guid buyerId, CancellationToken ct = default)
    {
        return await store.GetOrCreateAsync(
              BuildCacheKey(buyerId),
              async cancle =>
              {
                  var createResult = Basket.CreateEmpity(buyerId);
                  if (createResult.IsFailure)
                      throw new Exception();

                  return createResult.Value;
              },
              ct
              );
    }
    public Task<Basket?> GetAsync(Guid buyerId, CancellationToken ct = default)
     => store.GetAsync(BuildCacheKey(buyerId), ct);
    public Task SaveAsync(Basket basket, CancellationToken ct = default)
     => store.SetAsync(BuildCacheKey(basket.BuyerId), basket, ct);
    public async Task DeleteAsync(Guid buyerId, CancellationToken ct = default)
       => await store.RemoveAsync(BuildCacheKey(buyerId), ct);


    private static string BuildCacheKey(Guid buyerId)
     => $"basket:{buyerId}";
}
