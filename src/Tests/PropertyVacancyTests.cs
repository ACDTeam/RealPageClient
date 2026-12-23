using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Xml.Linq;
using Microsoft.Extensions.Options;
using PublicRealPageClient = global::Shane32.RealPageClient.RealPageClient;

namespace Shane32.RealPageClient.Tests;

public class PropertyVacancyTests
{
    [Theory]
    [InlineData("""
        <UnitObject><UnitID>1</UnitID><AvailableBit>false</AvailableBit><VacantBit>true</VacantBit></UnitObject>
        <UnitObject><UnitID>2</UnitID><AvailableBit>true</AvailableBit><VacantBit>false</VacantBit></UnitObject>
        <UnitObject><UnitID>3</UnitID><AvailableBit>false</AvailableBit><VacantBit>false</VacantBit></UnitObject>
        <UnitObject><UnitID>4</UnitID><NonRevenueFlag>1</NonRevenueFlag><AvailableBit>false</AvailableBit><VacantBit>false</VacantBit></UnitObject>
        """, 4, 1, 0, 25)]
    [InlineData("<UnitObject><UnitID>1</UnitID><VacantBit>false</VacantBit></UnitObject>", 1, 0, 0, 0)]
    [InlineData("""
        <UnitObject><UnitID>1</UnitID><VacantBit>true</VacantBit></UnitObject>
        <UnitObject><UnitID>2</UnitID><AvailableBit>true</AvailableBit></UnitObject>
        """, 2, 1, 1, null)]
    [InlineData("", 0, 0, 0, null)]
    public async Task Property_vacancy_uses_the_inventory_operation_and_physical_status(
        string units,
        int expectedTotal,
        int expectedVacant,
        int expectedUnknown,
        int? expectedPercentage)
    {
        using var cancellation = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        var service = new PublicRealPageClient(Options.Create(new RealPageClientOptions {
            ApiKey = "test-api-key",
            SiteId = 123,
            PmcId = 456,
            ProspectManagementEndpoint = new Uri($"http://127.0.0.1:{port}/prospectmanagement/service.asmx"),
        }));
        XNamespace soap = "http://schemas.xmlsoap.org/soap/envelope/";
        XNamespace realPage = "http://realpage.com/webservices";
        var response = $"""
            <soap:Envelope xmlns:soap="{soap}">
              <soap:Body>
                <GetUnitsByPropertyResponse xmlns="{realPage}">
                  <GetUnitsByPropertyResult>{units}</GetUnitsByPropertyResult>
                </GetUnitsByPropertyResponse>
              </soap:Body>
            </soap:Envelope>
            """;

        var requestTask = ExchangeSoapAsync(listener, response, cancellation.Token);
        var resultTask = service.GetPropertyVacancyAsync(siteId: 789, cancellationToken: cancellation.Token);
        await Task.WhenAll(requestTask, resultTask);

        var request = await requestTask;
        Assert.Equal("POST /prospectmanagement/service.asmx HTTP/1.1", request.RequestLine);
        Assert.Equal("test-api-key", request.Headers["apikey"]);
        Assert.Equal($"\"{realPage}/GetUnitsByProperty\"", request.Headers["SOAPAction"]);
        var userAuth = request.Body.Root!.Element(soap + "Header")!.Element(realPage + "UserAuthInfo")!;
        Assert.Equal("789", userAuth.Element(realPage + "SiteID")?.Value);
        Assert.Equal("456", userAuth.Element(realPage + "PmcID")?.Value);
        var operation = request.Body.Root!.Element(soap + "Body")!.Element(realPage + "GetUnitsByProperty");
        var criteria = operation?.Element(realPage + "listCriteria");
        Assert.NotNull(criteria);
        Assert.Empty(criteria!.Elements());

        var result = await resultTask;
        Assert.Equal(expectedTotal, result.TotalUnitCount);
        Assert.Equal(expectedVacant, result.VacantUnitCount);
        Assert.Equal(expectedUnknown, result.UnknownVacancyUnitCount);
        Assert.Equal((decimal?)expectedPercentage, result.VacancyPercentage);
    }

    [Fact]
    public async Task Property_vacancy_honors_an_already_canceled_token()
    {
        var service = new PublicRealPageClient(Options.Create(new RealPageClientOptions()));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => service.GetPropertyVacancyAsync(cancellationToken: new CancellationToken(canceled: true)));
    }

    private static async Task<(string RequestLine, Dictionary<string, string> Headers, XDocument Body)> ExchangeSoapAsync(
        TcpListener listener,
        string response,
        CancellationToken cancellationToken)
    {
        using var connection = await listener.AcceptTcpClientAsync(cancellationToken);
        await using var stream = connection.GetStream();
        using var reader = new StreamReader(stream, Encoding.UTF8, leaveOpen: true);
        var requestLine = await reader.ReadLineAsync(cancellationToken);
        Assert.NotNull(requestLine);
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        while (await reader.ReadLineAsync(cancellationToken) is { Length: > 0 } line) {
            var parts = line.Split(':', 2);
            headers.Add(parts[0], parts[1].Trim());
        }

        var requestBody = new char[int.Parse(headers["Content-Length"], System.Globalization.CultureInfo.InvariantCulture)];
        Assert.Equal(requestBody.Length, await reader.ReadBlockAsync(requestBody, cancellationToken));
        var body = XDocument.Parse(new string(requestBody));
        var responseBody = Encoding.UTF8.GetBytes(response);
        var responseHeaders = Encoding.ASCII.GetBytes(
            $"HTTP/1.1 200 OK\r\nContent-Type: text/xml; charset=utf-8\r\nContent-Length: {responseBody.Length}\r\nConnection: close\r\n\r\n");
        await stream.WriteAsync(responseHeaders, cancellationToken);
        await stream.WriteAsync(responseBody, cancellationToken);
        return (requestLine!, headers, body);
    }
}
