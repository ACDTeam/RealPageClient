using System.Collections.ObjectModel;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Channels;
using global::Shane32.RealPageClient.Internal.PricingAndAvailability;

namespace Shane32.RealPageClient.Internal.ProspectManagement;

// https://api.realpage.com/os-lr/webservices/prospectmanagement/service.asmx?op=GetUnitsByProperty
[ServiceContract(Namespace = ProspectManagementSoapClient.ServiceNamespace)]
internal interface IProspectManagementSoap
{
    [OperationContract(Action = ProspectManagementSoapClient.ServiceNamespace + "/GetUnitsByProperty", ReplyAction = "*")]
    Task<GetUnitsByPropertyResponse> GetUnitsByPropertyAsync(GetUnitsByPropertyRequest request);
}

internal sealed class ProspectManagementSoapClient : ClientBase<IProspectManagementSoap>
{
    public const string ServiceNamespace = "http://realpage.com/webservices";

    public ProspectManagementSoapClient(Binding binding, EndpointAddress endpoint)
        : base(binding, endpoint)
    {
    }

    public Task<GetUnitsByPropertyResponse> GetUnitsByPropertyAsync(int siteId, int pmcId)
        => Channel.GetUnitsByPropertyAsync(new GetUnitsByPropertyRequest {
            UserAuthInfo = new SiteAuthInfo { SiteId = siteId, PmcId = pmcId },
        });
}

[MessageContract(WrapperName = "GetUnitsByProperty", WrapperNamespace = ProspectManagementSoapClient.ServiceNamespace)]
internal sealed class GetUnitsByPropertyRequest
{
    [MessageHeader(Namespace = ProspectManagementSoapClient.ServiceNamespace)]
    public SiteAuthInfo? UserAuthInfo { get; set; }

    [MessageBodyMember(Name = "listCriteria", Namespace = ProspectManagementSoapClient.ServiceNamespace)]
    public ListCriterion[] ListCriteria { get; set; } = Array.Empty<ListCriterion>();
}

[DataContract(Namespace = ProspectManagementSoapClient.ServiceNamespace)]
internal sealed class SiteAuthInfo
{
    [DataMember(Name = "SiteID", Order = 0)]
    public int SiteId { get; set; }

    [DataMember(Name = "PmcID", Order = 1)]
    public int PmcId { get; set; }
}

[MessageContract(WrapperName = "GetUnitsByPropertyResponse", WrapperNamespace = ProspectManagementSoapClient.ServiceNamespace)]
internal sealed class GetUnitsByPropertyResponse
{
    [MessageBodyMember(Name = "GetUnitsByPropertyResult", Namespace = ProspectManagementSoapClient.ServiceNamespace)]
    public PropertyUnitCollection? Units { get; set; }
}

[CollectionDataContract(ItemName = "UnitObject", Namespace = ProspectManagementSoapClient.ServiceNamespace)]
internal sealed class PropertyUnitCollection : Collection<PropertyUnit?>
{
}

[DataContract(Namespace = ProspectManagementSoapClient.ServiceNamespace)]
internal sealed class PropertyUnit
{
    [DataMember(Name = "VacantBit")]
    public bool? IsVacant { get; set; }
}
