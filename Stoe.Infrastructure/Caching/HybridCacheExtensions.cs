using Microsoft.Extensions.Caching.Hybrid;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Infrastructure.Caching;

public static class HybridCacheExtensions
{
    private static readonly HybridCacheEntryOptions cacheEntryOptions  =new ()
    {
        Flags= HybridCacheEntryFlags.DisableLocalCacheWrite | HybridCacheEntryFlags.DisableDistributedCacheWrite

    };
    public static ValueTask<T?> TryGetAsync<T> 
        (this HybridCache cache ,string key ,CancellationToken ct = default) where T :class
    {
        bool flag = true;

      var value =  cache.GetOrCreateAsync
         (key,
         _ =>
         {
             flag = false;
             return ValueTask.FromResult<T?>(default);

         },
         
         cancellationToken: ct
        );
        return flag ? value : default;
    } 
}
