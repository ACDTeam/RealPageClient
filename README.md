# RealPageClient

[![NuGet](https://img.shields.io/nuget/v/Shane32.RealPageClient.svg)](https://www.nuget.org/packages/Shane32.RealPageClient)

A .NET client for RealPage pricing, availability, and property vacancy. The
package exposes library-owned models and asynchronous methods with cancellation
support.

## 📦 Installation

Install `Shane32.RealPageClient` from NuGet:

```shell
dotnet add package Shane32.RealPageClient
```

## ⚙️ Dependency injection setup

Add a `RealPage` section to `appsettings.json`:

```json
{
  "RealPage": {
    "ApiKey": "your-api-key",
    "PmcId": 123,
    "SiteId": 456,
    "Timeout": "00:01:40"
  }
}
```

Register the client in an ASP.NET Core application:

```csharp
using Shane32.RealPageClient;

builder.Services.AddRealPageClient(
    builder.Configuration.GetSection(RealPageClientOptions.ConfigurationSectionName));
```

`ApiKey` is required. `PmcId` and `SiteId` are optional defaults and may instead
be supplied to each operation. `Endpoint` defaults to the RealPage Pricing and
Availability endpoint, and `Timeout` defaults to 100 seconds.

## 🚀 Usage

Inject `RealPageClient` and call its methods:

```csharp
using Shane32.RealPageClient;
using Shane32.RealPageClient.Models;

public sealed class PropertyController(RealPageClient realPageClient) : ControllerBase
{
    [HttpGet("available-units")]
    public async Task<IActionResult> GetAvailableUnits(
        [FromQuery] int? minBedrooms,
        [FromQuery] decimal? maxRent,
        CancellationToken cancellationToken)
    {
        // Fetch the site's unit listings
        var units = await realPageClient.GetUnitListAsync(
            cancellationToken: cancellationToken);

        // Filter to available units matching criteria
        var availableUnits = units
            .Where(u => u.Availability?.IsAvailable == true)
            .Where(u => DateTime.TryParse(u.Availability?.AvailableDate, out var date) && date <= DateTime.Today)
            .Where(u => !minBedrooms.HasValue || (int.TryParse(u.Details?.Bedrooms, out var bedrooms) && bedrooms >= minBedrooms.Value))
            .Where(u => !maxRent.HasValue || u.BaseRentAmount <= maxRent.Value)
            .OrderBy(u => u.BaseRentAmount)
            .ToList();

        return Ok(availableUnits);
    }
}
```

`GetFloorPlanListAsync` and `GetUnitListAsync` accept optional per-call `siteId`
and `pmcId` values that override the configured defaults. `GetUnitListAsync` also
accepts an optional collection of `UnitListCriteria` filters.

### Using criteria filters

You can filter units using strongly-typed criteria:

```csharp
using Shane32.RealPageClient.Models;

var criteria = new List<UnitListCriteria>
{
    new UnitListCriteria
    {
        Name = UnitListCriteriaName.NumberBedrooms,
        SingleValue = "2"
    }
};

var units = await realPageClient.GetUnitListAsync(
    criteria: criteria,
    cancellationToken: cancellationToken);
```

Available criteria names include: `BuildingID`, `BuildingNumber`, `DateNeeded`,
`FloorLevel`, `FloorPlanGroupID`, `FloorPlanID`, `FloorPlanCode`, `LeaseTermID`,
`LeaseTerm`, `NumberBathrooms`, `NumberBedrooms`, `PriceRangeID`, `UnitID`,
`UnitNumber`, and `LimitResults`.

`GetUnitListAsync` sends `LimitResults=False` by default so RealPage returns all
available listings that match the criteria. Pass a `LimitResults` criterion with
`SingleValue = "True"` to enable RealPage's listing cap. [RealPage GetUnitList documentation](https://developer.realpage.com/explore/api?id=faf5e354-1f3b-4383-b5e9-08d62549d3fe&name=GetUnitList)

### Property vacancy

```csharp
var vacancy = await realPageClient.GetPropertyVacancyAsync(
    cancellationToken: cancellationToken);

var percent = vacancy.VacancyPercentage; // 12.5 means 12.5%.
```

This method uses the configured API key and site and PMC IDs, with optional
per-call ID overrides. It requires access to RealPage Prospect Management for
the site. `RealPage:ProspectManagementEndpoint` overrides the default service
URL. [RealPage API access and authentication](https://www.realpage.com/lp/online-data-exchange-migration/assets/Registered_Vendor_Technical_Specifications.pdf#page=2)

The percentage is the share of units in the returned property inventory that
RealPage marks as physically vacant. `TotalUnitCount` includes every returned
unit, including non-revenue units. `VacantUnitCount` counts units with `VacantBit`
set, regardless of leasing availability or reservation status. The percentage
is `null` when the inventory is empty or `UnknownVacancyUnitCount` is greater
than zero. Accurate property-wide reporting depends on the service returning the
complete inventory. [RealPage GetUnitsByProperty response](https://api.realpage.com/os-lr/webservices/prospectmanagement/service.asmx?op=GetUnitsByProperty)

### Applicant waitlists

OneSite offers applicant waitlist reports. A waitlist percentage needs a source
for active waitlisted applicants and a defined denominator, such as all active
applicants for the same property and program. The client's SOAP operations
provide unit and pricing data. [OneSite Affordable Waitlist](https://www.realpage.com/markets/affordable-housing/property-operations/) · [OneSite report catalog](https://propexo.com/connect/integrations/realpage/)

## 🧪 Console test application

The sample in `samples/RealPageClient.Console` calls both operations and prints
the floor plans and units as formatted JSON. It reads `appsettings.json`, .NET
user secrets, and command-line arguments in that order, so command-line values
take precedence.

```shell
dotnet user-secrets --project samples/RealPageClient.Console set "RealPage:ApiKey" "your-api-key"
dotnet user-secrets --project samples/RealPageClient.Console set "RealPage:PmcId" "123"

dotnet run --project samples/RealPageClient.Console -- --site-id 456
```

The available command-line overrides are `--api-key`, `--pmc-id`, `--site-id`,
`--endpoint`, and `--timeout`.

## 📄 License

RealPageClient is licensed under the [MIT License](LICENSE).

## 🙏 Credits

Glory to Jehovah, Lord of Lords and King of Kings, creator of Heaven and Earth,
who through his Son Jesus Christ, has redeemed me to become a child of God.
-[Shane32](https://github.com/Shane32)
