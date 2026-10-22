using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Infrastructure.Caching;

public class CacheEnvelop<T>
{
    public required T PayLoad { get; init; }
    public DateTimeOffset CreatedAtUtc { get; init; }
    public DateTimeOffset LastAccessedUtc { get; init; }
     

}
