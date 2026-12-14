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

## Publishing

To opt a packable project into the NuGet release workflow, add
`<PublishToNuGet>true</PublishToNuGet>` to its project file.

Set the GitHub Actions variable `NUGET_USER` to the NuGet.org account username.
For [NuGet trusted publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing),
register a policy for owner `ACDTeam`, repository `RealPageClient`, workflow
`publish.yml`, and environment `Production`. The policy must allow publishing
a new package for the first release of `Shane32.RealPageClient`.

Publish a GitHub release with a tag that matches the NuGet version, such as
`1.0.0`. The workflow builds the solution, packs opted-in projects, and publishes
the packages to NuGet.org and the GitHub release.

## 📄 License

RealPageClient is licensed under the [MIT License](LICENSE).

## 🙏 Credits

Glory to Jehovah, Lord of Lords and King of Kings, creator of Heaven and Earth,
who through his Son Jesus Christ, has redeemed me to become a child of God.
-[Shane32](https://github.com/Shane32)
