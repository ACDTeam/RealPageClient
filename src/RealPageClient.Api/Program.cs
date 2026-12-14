using Shane32.RealPageClient.Api;

var app = await AvailabilityApplication.BuildAsync(WebApplication.CreateBuilder(args));
await app.RunAsync();
