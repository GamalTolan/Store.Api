using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Options;
using Store.Application.Commons.Options;

namespace Store.Infrastructure.Caching
{
    public class CachedAggregateStore<T>
        (HybridCache cache , IOptionsMonitor<CacheEntryPolicy> options) 
        : ICachedAggregateStore<T> where T : class
    {
        private readonly CacheEntryPolicy _options = options.Get(typeof(T).Name);
        public async Task<T?> GetAsync(string key, CancellationToken ct = default)
        {
            var envelop = await cache.TryGetAsync<CacheEnvelop<T>>(key, ct);
            return envelop?.PayLoad;
        }

        public async Task<T> GetOrCreateAsync(string key, Func<CancellationToken, Task<T>> factory, CancellationToken ct = default)
        {
            var envelop = await cache.GetOrCreateAsync<CacheEnvelop<T>>(
                key,
                async cancle =>
                {
                    var value = await factory(cancle);
                    return new CacheEnvelop<T> { PayLoad = value, CreatedAtUtc = DateTimeOffset.Now, LastAccessedUtc = DateTimeOffset.Now };
                },
                CreateEntryOptionsForNewEnvelop(),
                cancellationToken: ct
            );
            await RefreshExpirationIfNeeded(key,envelop,ct);
            return envelop.PayLoad;
        }

       

        public async Task RemoveAsync(string key, CancellationToken ct = default)
        {
            await cache.RemoveAsync(key,ct);
        }

        public async Task SetAsync(string key, T value, CancellationToken ct = default)
        {
            var existing = await cache.TryGetAsync<CacheEnvelop<T>>(key, ct);
            if (existing is null)
                return;
            var envelop = new CacheEnvelop<T>
            {
                PayLoad = value,
                CreatedAtUtc = existing?.LastAccessedUtc ?? DateTimeOffset.Now,
                LastAccessedUtc = DateTimeOffset.Now
            };
            await SetOrRemoveIfExpiredAsync(key, envelop, ct);
        }

        #region HelperMethods

        private HybridCacheEntryOptions CreateEntryOptionsForNewEnvelop()
        {
            var utcNow = DateTimeOffset.Now;
            var expiration =  CalculatExpiration(utcNow, utcNow, utcNow)?? throw new Exception() ;
            return CreateEntryOptions(expiration);
        }

        private HybridCacheEntryOptions CreateEntryOptions(TimeSpan expiration)
        {
            var localExpiration = TimeSpan.FromMinutes(_options.LocalCacheExpirationMinutes);

            if (localExpiration > expiration)
                localExpiration = expiration;

            return new HybridCacheEntryOptions
            {
                Expiration = expiration,
                LocalCacheExpiration = localExpiration,
            };
        }

        private TimeSpan? CalculatExpiration(DateTimeOffset createdAtUtc ,DateTimeOffset lastAccessUtc, DateTimeOffset utcNow)
        {
            var absoluteRemaining = createdAtUtc.AddDays(_options.AbsoluteExpirationDays).Subtract(utcNow);
            var slidingRemaining = lastAccessUtc.AddDays(_options.SlidingExpirationDays).Subtract(utcNow);

            if (absoluteRemaining <= TimeSpan.Zero || slidingRemaining <= TimeSpan.Zero)
                return null;

            return absoluteRemaining >= slidingRemaining ? absoluteRemaining : slidingRemaining;
        }
        private async Task RefreshExpirationIfNeeded(string key, CacheEnvelop<T> envelop, CancellationToken ct)
        {
            var utcNow = DateTimeOffset.Now;
            var age = utcNow - envelop.LastAccessedUtc;
            if (age < TimeSpan.FromMinutes(_options.SlidingRefreshThresholdMinutes))
                return;
            var refreshed = new CacheEnvelop<T>
            {
                PayLoad = envelop.PayLoad,
                CreatedAtUtc = envelop.CreatedAtUtc,
                LastAccessedUtc = utcNow
            };
            await SetOrRemoveIfExpiredAsync(key, refreshed, ct);
        }

        private async Task SetOrRemoveIfExpiredAsync(string key, CacheEnvelop<T> refreshed, CancellationToken ct)
        {
            var expiration = CalculatExpiration(refreshed.CreatedAtUtc, refreshed.LastAccessedUtc, DateTimeOffset.Now);
            if(expiration is null )
            {
               await cache.RemoveAsync(key, ct);
                return;
            }
           await cache.SetAsync(key, refreshed,CreateEntryOptions(expiration.Value),cancellationToken: ct);
        }
        #endregion
    }
}
