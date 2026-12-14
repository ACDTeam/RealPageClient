# RealPageClient

[![NuGet](https://img.shields.io/nuget/v/Shane32.RealPageClient.svg)](https://www.nuget.org/packages/Shane32.RealPageClient)

A .NET client for the RealPage Pricing and Availability API. The package exposes
library-owned models and asynchronous methods with cancellation support while
keeping the generated SOAP proxy internal.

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
        // Fetch all units for the site
        var units = await realPageClient.GetUnitListAsync(
            cancellationToken: cancellationToken);

        // Filter to available units matching criteria
        var availableUnits = units
            .Where(u => u.UnitAvailableDate <= DateTime.Today)
            .Where(u => !minBedrooms.HasValue || u.UnitBedrooms >= minBedrooms)
            .Where(u => !maxRent.HasValue || u.UnitRent <= maxRent)
            .OrderBy(u => u.UnitRent)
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

## Availability REST API

The ASP.NET Core project at `src/RealPageClient.Api` serves `GET /api/properties/{propertyId}/units`.
It returns a JSON array of units RealPage marks available.

```json
[{ "unitNumber": "215", "floorPlanCode": "SM", "buildingNumber": "434" }]
```

`buildingNumber` is `null` when RealPage omits it. A property with no available units returns `[]`.
An unlisted property returns `404`, a request with an unlisted `Origin` returns `403`,
and an upstream availability failure returns `502`. The API accepts requests without
an `Origin` header, including same-origin browser requests and direct HTTP clients.
CORS restricts browser origins. Direct HTTP clients can send their own `Origin` header.

Configure exact browser origins and the RealPage site and property management company
(PMC) IDs in the API's ASP.NET configuration. `PropertyId` is the RealPage Pricing
and Availability **site ID** passed to `GetUnitListAsync`. Use the IDs provided for
that API when wiring up a property.

```json
{
  "AvailabilityApi": {
    "AllowedOrigins": ["https://leasing.example.com", "http://localhost:5173"],
    "AllowedProperties": [{ "PropertyId": 123, "PmcId": 456 }]
  }
}
```

For deployment, set `RealPage__ApiKey` through the host's secret configuration.
For local development, set the API key in .NET user secrets before running the server.

```shell
dotnet user-secrets --project src/RealPageClient.Api set "RealPage:ApiKey" "your-api-key"
dotnet run --project src/RealPageClient.Api -e ASPNETCORE_ENVIRONMENT=Development
```

The server applies EF Core migrations and synchronizes the configured allowlists
into SQLite at startup. Update the configuration and restart to add or revoke
access. Removing a property or changing its PMC ID removes its cached data.
The response cache persists across restarts and expires four hours after a
successful fetch. An expired entry requires a successful refresh before the API
can serve data. Set `ConnectionStrings__AvailabilityCache` to use a persistent
SQLite file on the server, for example `Data Source=/data/availability.db`. The
default SQLite file is `availability.db` in the API's content root.

## 📄 License

RealPageClient is licensed under the [MIT License](LICENSE).

## 🙏 Credits

Glory to Jehovah, Lord of Lords and King of Kings, creator of Heaven and Earth,
who through his Son Jesus Christ, has redeemed me to become a child of God.
-[Shane32](https://github.com/Shane32)
