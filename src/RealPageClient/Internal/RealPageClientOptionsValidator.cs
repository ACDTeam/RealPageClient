using Microsoft.Extensions.Options;

namespace Shane32.RealPageClient.Internal;

internal sealed class RealPageClientOptionsValidator : IValidateOptions<RealPageClientOptions>
{
    public ValidateOptionsResult Validate(string? name, RealPageClientOptions options)
    {
        var failures = new List<string>();

        ValidateEndpoint(failures, options.Endpoint, nameof(RealPageClientOptions.Endpoint));
        ValidateEndpoint(failures, options.ProspectManagementEndpoint, nameof(RealPageClientOptions.ProspectManagementEndpoint));

        if (string.IsNullOrWhiteSpace(options.ApiKey))
            failures.Add($"{nameof(RealPageClientOptions.ApiKey)} is required.");
        if (options.Timeout <= TimeSpan.Zero)
            failures.Add($"{nameof(RealPageClientOptions.Timeout)} must be greater than zero.");

        return failures.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(failures);
    }

    private static void ValidateEndpoint(List<string> failures, Uri? endpoint, string name)
    {
        if (endpoint == null) {
            failures.Add($"{name} is required.");
        } else if (!endpoint.IsAbsoluteUri || (endpoint.Scheme != Uri.UriSchemeHttp && endpoint.Scheme != Uri.UriSchemeHttps)) {
            failures.Add($"{name} must be an absolute HTTP or HTTPS URI.");
        }
    }
}
