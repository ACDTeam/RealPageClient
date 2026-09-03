using Microsoft.Extensions.Options;

namespace Shane32.RealPageClient.Internal;

internal sealed class RealPageClientOptionsValidator : IValidateOptions<RealPageClientOptions>
{
    public ValidateOptionsResult Validate(string? name, RealPageClientOptions options)
    {
        var failures = new List<string>();

        if (options.Endpoint == null) {
            failures.Add($"{nameof(RealPageClientOptions.Endpoint)} is required.");
        } else if (!options.Endpoint.IsAbsoluteUri ||
              (options.Endpoint.Scheme != Uri.UriSchemeHttp && options.Endpoint.Scheme != Uri.UriSchemeHttps)) {
            failures.Add($"{nameof(RealPageClientOptions.Endpoint)} must be an absolute HTTP or HTTPS URI.");
        }

        if (string.IsNullOrWhiteSpace(options.ApiKey))
            failures.Add($"{nameof(RealPageClientOptions.ApiKey)} is required.");
        if (options.Timeout <= TimeSpan.Zero)
            failures.Add($"{nameof(RealPageClientOptions.Timeout)} must be greater than zero.");

        return failures.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(failures);
    }
}
