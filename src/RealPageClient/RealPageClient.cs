using System.ServiceModel;
using System.ServiceModel.Channels;
using global::Shane32.RealPageClient.Internal.PricingAndAvailability;
using global::Shane32.RealPageClient.Models;
using Microsoft.Extensions.Options;

namespace Shane32.RealPageClient;

/// <summary>
/// Provides access to RealPage pricing and availability operations.
/// </summary>
public sealed class RealPageClient
{
    private readonly ServiceSoapClientFactory _clientFactory;

    /// <summary>
    /// Initializes a new instance of the <see cref="RealPageClient"/> class.
    /// </summary>
    /// <param name="options">The RealPage client options.</param>
    public RealPageClient(IOptions<RealPageClientOptions> options)
    {
        if (options == null)
            throw new ArgumentNullException(nameof(options));

        _clientFactory = new ServiceSoapClientFactory(options);
    }

    /// <summary>
    /// Retrieves floor plans for the specified site.
    /// </summary>
    /// <param name="siteId">The site identifier, or <see langword="null"/> to use the configured default.</param>
    /// <param name="pmcId">The PMC identifier, or <see langword="null"/> to use the configured default.</param>
    /// <param name="cancellationToken">A token used to cancel the SOAP operation.</param>
    /// <returns>The floor plans.</returns>
    public async Task<IReadOnlyList<FloorPlan>> GetFloorPlanListAsync(
        int? siteId = null,
        int? pmcId = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var identifiers = _clientFactory.ResolveIdentifiers(siteId, pmcId);
        var response = await ExecuteAsync(
            client => client.GetFloorPlanListAsync(
                ServiceSoapClientFactory.CreateUserAuthInfo(identifiers.SiteId, identifiers.PmcId),
                ServiceSoapClientFactory.CreateCallBackAuthInfo(identifiers.SiteId, identifiers.PmcId),
                ServiceSoapClientFactory.CreateListCriteria(null, identifiers.SiteId, identifiers.PmcId)),
            cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        return PricingAndAvailabilityModelMapper.Map(response.GetFloorPlanListResult);
    }

    /// <summary>
    /// Retrieves units matching the supplied criteria.
    /// </summary>
    /// <param name="siteId">The site identifier, or <see langword="null"/> to use the configured default.</param>
    /// <param name="pmcId">The PMC identifier, or <see langword="null"/> to use the configured default.</param>
    /// <param name="criteria">Optional RealPage unit list criteria.</param>
    /// <param name="cancellationToken">A token used to cancel the SOAP operation.</param>
    /// <returns>The matching units.</returns>
    public async Task<IReadOnlyList<Unit>> GetUnitListAsync(
        int? siteId = null,
        int? pmcId = null,
        IEnumerable<UnitListCriteria>? criteria = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var identifiers = _clientFactory.ResolveIdentifiers(siteId, pmcId);
        var response = await ExecuteAsync(
            client => client.GetUnitListAsync(
                ServiceSoapClientFactory.CreateUserAuthInfo(identifiers.SiteId, identifiers.PmcId),
                ServiceSoapClientFactory.CreateCallBackAuthInfo(identifiers.SiteId, identifiers.PmcId),
                ServiceSoapClientFactory.CreateUnitListCriteria(criteria, identifiers.SiteId, identifiers.PmcId)),
            cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        return PricingAndAvailabilityModelMapper.Map(response.GetUnitListResult);
    }

    private async Task<T> ExecuteAsync<T>(
        Func<ServiceSoapClient, Task<T>> operation,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var client = _clientFactory.CreateClient();
        var communicationObject = (ICommunicationObject)client;
        var cancellationRegistration = cancellationToken.Register(communicationObject.Abort);

        try {
            Task<T> operationTask;
            using (new OperationContextScope(client.InnerChannel)) {
                var request = new HttpRequestMessageProperty();
                request.Headers["apikey"] = _clientFactory.ApiKey;
                OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name] = request;
                operationTask = operation(client);
            }

            return await operationTask.ConfigureAwait(false);
        } catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) {
            throw;
        } catch (Exception exception) when (cancellationToken.IsCancellationRequested) {
            throw new OperationCanceledException("The RealPage request was canceled.", exception, cancellationToken);
        } finally {
            cancellationRegistration.Dispose();
            await CloseAsync(client, communicationObject).ConfigureAwait(false);
        }
    }

    private static async Task CloseAsync(ServiceSoapClient client, ICommunicationObject communicationObject)
    {
        if (communicationObject.State == CommunicationState.Faulted) {
            communicationObject.Abort();
            return;
        }

        try {
            await client.CloseAsync().ConfigureAwait(false);
        } catch {
            communicationObject.Abort();
        }
    }
}
