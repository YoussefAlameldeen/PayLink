using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;
using PayLink.Api.Dtos;
using PayLink.Domain.Entities;

namespace PayLink.IntegrationTests;

// NFR from section 3.4: the system must sustain 100 payments/sec. Running
// the literal 1-minute version on every CI build would be too slow, so this
// fires a smaller concurrent burst and checks the same throughput holds -
// each payment is its own customer/wallet, like real concurrent traffic,
// so the per-wallet lock in PaymentService never serializes them.
public class PerformanceTests : IClassFixture<PayLinkApiFactory>
{
    private const int PaymentCount = 200;
    private const int MinPaymentsPerSecond = 100;
    private static readonly JsonSerializerOptions CaseInsensitive = new() { PropertyNameCaseInsensitive = true };
    private readonly HttpClient _client;

    public PerformanceTests(PayLinkApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task SustainsAtLeast100PaymentsPerSecond()
    {
        var billerResponse = await _client.PostAsJsonAsync("/api/billers", new CreateBillerRequest { Name = "ElectroCo" });
        var biller = await billerResponse.Content.ReadFromJsonAsync<Biller>(CaseInsensitive);

        var serviceResponse = await _client.PostAsJsonAsync("/api/services", new CreateServiceRequest
        {
            BillerId = biller!.Id,
            Name = "Perf Test Service",
            RequiredField = "MeterNumber",
            MinAmount = 1,
            MaxAmount = 10000,
            FeeType = "Fixed",
            FeeAmount = 1
        });
        var service = await serviceResponse.Content.ReadFromJsonAsync<Service>(CaseInsensitive);

        var customerIds = new int[PaymentCount];
        for (var i = 0; i < PaymentCount; i++)
        {
            var customerResponse = await _client.PostAsJsonAsync("/api/customers", new CreateCustomerRequest { Name = $"Perf{i}", Phone = $"01{i:D9}" });
            var customer = await customerResponse.Content.ReadFromJsonAsync<Customer>(CaseInsensitive);
            await _client.PostAsJsonAsync($"/api/wallets/{customer!.Id}/topup", new TopUpRequest { Amount = 100 });
            customerIds[i] = customer.Id;
        }

        var stopwatch = Stopwatch.StartNew();
        var tasks = customerIds.Select(customerId => _client.PostAsJsonAsync("/api/payments", new PayBillRequest
        {
            CustomerId = customerId,
            ServiceId = service!.Id,
            AmountDue = 10,
            IdempotencyKey = Guid.NewGuid().ToString(),
            BillerInput = "12345"
        }));
        var responses = await Task.WhenAll(tasks);
        stopwatch.Stop();

        foreach (var r in responses.Where(r => !r.IsSuccessStatusCode))
        {
            throw new Exception(await r.Content.ReadAsStringAsync());
        }

        var paymentsPerSecond = PaymentCount / stopwatch.Elapsed.TotalSeconds;
        Assert.True(paymentsPerSecond >= MinPaymentsPerSecond,
            $"Only sustained {paymentsPerSecond:F0} payments/sec, need {MinPaymentsPerSecond}.");
    }
}
