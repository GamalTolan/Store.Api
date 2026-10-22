using Microsoft.Extensions.Options;

namespace Store.Application.Commons.Options;

public class CacheEntryPolicyValidator : IValidateOptions<CacheEntryPolicy>
{
    public ValidateOptionsResult Validate(string? name, CacheEntryPolicy options)
    {
        if (options.AbsoluteExpirationDays <= 0)
        {
            return ValidateOptionsResult.Fail(
                "AbsoluteExpirationDays must be greater than 0.");
        }

        if (options.SlidingExpirationDays <= 0)
        {
            return ValidateOptionsResult.Fail(
                "SlidingExpirationDays must be greater than 0.");
        }

        if (options.LocalCacheExpirationMinutes <= 0)
        {
            return ValidateOptionsResult.Fail(
                "LocalCacheExpirationMinutes must be greater than 0.");
        }

        if (options.SlidingRefreshThresholdMinutes <= 0)
        {
            return ValidateOptionsResult.Fail(
                "SlidingRefreshThresholdMinutes must be greater than 0.");
        }

        return ValidateOptionsResult.Success;
    }
}

