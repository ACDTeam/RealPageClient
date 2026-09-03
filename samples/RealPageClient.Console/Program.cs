using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shane32.RealPageClient;

namespace Shane32.RealPageClient.ConsoleApp;

internal static class Program
{
    private static readonly IDictionary<string, string> _switchMappings =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) {
            ["--endpoint"] = "RealPage:Endpoint",
            ["--api-key"] = "RealPage:ApiKey",
            ["--site-id"] = "RealPage:SiteId",
            ["--pmc-id"] = "RealPage:PmcId",
            ["--timeout"] = "RealPage:Timeout",
        };

    private static readonly JsonSerializerOptions _jsonOptions = new() {
        WriteIndented = true,
    };

    private static async Task<int> Main(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddUserSecrets(typeof(Program).Assembly, optional: true)
            .AddCommandLine(args, _switchMappings)
            .Build();

        var services = new ServiceCollection();
        services.AddRealPageClient(configuration.GetSection(RealPageClientOptions.ConfigurationSectionName));

        using var serviceProvider = services.BuildServiceProvider();
        using var cancellationTokenSource = new CancellationTokenSource();

        Console.CancelKeyPress += Cancel;

        try {
            var client = serviceProvider.GetRequiredService<RealPageClient>();
            var floorPlans = await client.GetFloorPlanListAsync(
                cancellationToken: cancellationTokenSource.Token);
            var units = await client.GetUnitListAsync(
                cancellationToken: cancellationTokenSource.Token);

            Console.WriteLine(JsonSerializer.Serialize(new {
                FloorPlans = floorPlans,
                Units = units,
            }, _jsonOptions));
            return 0;
        } catch (OperationCanceledException) when (cancellationTokenSource.IsCancellationRequested) {
            Console.Error.WriteLine("The RealPage request was canceled.");
            return 2;
        } catch (Exception exception) {
            Console.Error.WriteLine(exception);
            return 1;
        } finally {
            Console.CancelKeyPress -= Cancel;
        }

        void Cancel(object? sender, ConsoleCancelEventArgs eventArgs)
        {
            eventArgs.Cancel = true;
            cancellationTokenSource.Cancel();
        }
    }
}
