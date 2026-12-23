using System.ServiceModel;
using System.ServiceModel.Channels;
using global::Shane32.RealPageClient.Internal.PricingAndAvailability;
using global::Shane32.RealPageClient.Models;
using Microsoft.Extensions.Options;

namespace Shane32.RealPageClient;

/// <summary>
/// Provides access to RealPage pricing, availability, and vacancy data.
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
        var client = _clientFactory.CreateClient();
        var response = await ExecuteAsync(
            client,
            () => client.GetFloorPlanListAsync(
                ServiceSoapClientFactory.CreateUserAuthInfo(identifiers.SiteId, identifiers.PmcId),
                ServiceSoapClientFactory.CreateCallBackAuthInfo(identifiers.SiteId, identifiers.PmcId),
                ServiceSoapClientFactory.CreateListCriteria(null, identifiers.SiteId, identifiers.PmcId)),
            cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        return PricingAndAvailabilityModelMapper.Map(response.GetFloorPlanListResult);
    }

    /// <summary>
    /// Retrieves units listed by the Pricing and Availability API and matching the supplied criteria.
    /// </summary>
    /// <remarks>The client sends <c>LimitResults=False</c> when the criteria omit that setting.</remarks>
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
        var client = _clientFactory.CreateClient();
        var response = await ExecuteAsync(
            client,
            () => client.GetUnitListAsync(
                ServiceSoapClientFactory.CreateUserAuthInfo(identifiers.SiteId, identifiers.PmcId),
                ServiceSoapClientFactory.CreateCallBackAuthInfo(identifiers.SiteId, identifiers.PmcId),
                ServiceSoapClientFactory.CreateUnitListCriteria(criteria, identifiers.SiteId, identifiers.PmcId)),
            cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        return PricingAndAvailabilityModelMapper.Map(response.GetUnitListResult);
    }

    /// <summary>Retrieves physical vacancy across the unit inventory reported for the specified property.</summary>
    /// <remarks>Requires access to the RealPage Prospect Management API for the site.</remarks>
    /// <param name="siteId">The site identifier, or <see langword="null"/> to use the configured default.</param>
    /// <param name="pmcId">The PMC identifier, or <see langword="null"/> to use the configured default.</param>
    /// <param name="cancellationToken">A token used to cancel the SOAP operation.</param>
    /// <returns>The returned inventory counts and physical vacancy percentage.</returns>
    public async Task<PropertyVacancy> GetPropertyVacancyAsync(
        int? siteId = null,
        int? pmcId = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var identifiers = _clientFactory.ResolveIdentifiers(siteId, pmcId);
        var client = _clientFactory.CreateProspectManagementClient();
        var response = await ExecuteAsync(
            client,
            () => client.GetUnitsByPropertyAsync(identifiers.SiteId, identifiers.PmcId),
            cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();

        var summary = new PropertyVacancy();
        if (response.Units != null) {
            foreach (var unit in response.Units) {
                ++summary.TotalUnitCount;
                switch (unit?.IsVacant) {
                    case true:
                        ++summary.VacantUnitCount;
                        break;
                    case null:
                        ++summary.UnknownVacancyUnitCount;
                        break;
                }
            }
        }

        return summary;
    }

    private async Task<T> ExecuteAsync<TChannel, T>(
        ClientBase<TChannel> client,
        Func<Task<T>> operation,
        CancellationToken cancellationToken)
        where TChannel : class
    {
        var communicationObject = (ICommunicationObject)client;
        var cancellationRegistration = cancellationToken.Register(communicationObject.Abort);

        try {
            cancellationToken.ThrowIfCancellationRequested();
            Task<T> operationTask;
            using (new OperationContextScope(client.InnerChannel)) {
                var request = new HttpRequestMessageProperty();
                request.Headers["apikey"] = _clientFactory.ApiKey;
                OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name] = request;
                operationTask = operation();
            }

            return await operationTask.ConfigureAwait(false);
        } catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) {
            throw;
        } catch (Exception exception) when (cancellationToken.IsCancellationRequested) {
            throw new OperationCanceledException("The RealPage request was canceled.", exception, cancellationToken);
        } finally {
            cancellationRegistration.Dispose();
            await CloseAsync(communicationObject).ConfigureAwait(false);
        }
    }

    private static async Task CloseAsync(ICommunicationObject communicationObject)
    {
        if (communicationObject.State == CommunicationState.Faulted) {
            communicationObject.Abort();
            return;
        }

        try {
            await Task.Factory.FromAsync(communicationObject.BeginClose, communicationObject.EndClose, null).ConfigureAwait(false);
        } catch {
            communicationObject.Abort();
        }
    }
}
