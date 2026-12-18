using System.Net.Http.Json;
using System.Text.Json;
using PayLink.Api.Dtos;
using PayLink.Domain.Entities;

namespace PayLink.IntegrationTests;

// Real HTTP requests through the real Api pipeline (routing, model binding,
// controllers, DI, EF Core) - not calling the services directly like the
// unit tests do. Only the database provider is swapped for InMemory.
public class PayABillFlowTests : IClassFixture<PayLinkApiFactory>
{
    private static readonly JsonSerializerOptions CaseInsensitive = new() { PropertyNameCaseInsensitive = true };
    private readonly HttpClient _client;

    public PayABillFlowTests(PayLinkApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<int> SeedServiceAgainstElectroCoAsync()
    {
        var billerResponse = await _client.PostAsJsonAsync("/api/billers", new CreateBillerRequest { Name = "ElectroCo" });
        var biller = await billerResponse.Content.ReadFromJsonAsync<Biller>(CaseInsensitive);

        var serviceResponse = await _client.PostAsJsonAsync("/api/services", new CreateServiceRequest
        {
            BillerId = biller!.Id,
            Name = "Electricity Bill",
            RequiredField = "MeterNumber",
            MinAmount = 1,
            MaxAmount = 10000,
            FeeType = "Fixed",
            FeeAmount = 5
        });
        var service = await serviceResponse.Content.ReadFromJsonAsync<Service>(CaseInsensitive);
        return service!.Id;
    }

    [Fact]
    public async Task CustomerCanTopUpAndPayABillOverHttp()
    {
        var serviceId = await SeedServiceAgainstElectroCoAsync();

        var customerResponse = await _client.PostAsJsonAsync("/api/customers", new CreateCustomerRequest { Name = "Sara", Phone = "0100000000" });
        customerResponse.EnsureSuccessStatusCode();
        var customer = await customerResponse.Content.ReadFromJsonAsync<Customer>(CaseInsensitive);

        var topUpResponse = await _client.PostAsJsonAsync($"/api/wallets/{customer!.Id}/topup", new TopUpRequest { Amount = 500 });
        topUpResponse.EnsureSuccessStatusCode();

        var payResponse = await _client.PostAsJsonAsync("/api/payments", new PayBillRequest
        {
            CustomerId = customer.Id,
            ServiceId = serviceId,
            AmountDue = 100,
            IdempotencyKey = Guid.NewGuid().ToString(),
            BillerInput = "12345"
        });
        payResponse.EnsureSuccessStatusCode();
        var payment = await payResponse.Content.ReadFromJsonAsync<PaymentResponse>(CaseInsensitive);

        Assert.Equal("Completed", payment!.Status);
        Assert.Equal(105, payment.Total); // 100 + 5 fixed fee

        var balanceResponse = await _client.GetAsync($"/api/wallets/{customer.Id}/balance");
        balanceResponse.EnsureSuccessStatusCode();
        var balance = await balanceResponse.Content.ReadFromJsonAsync<WalletBalanceResponse>(CaseInsensitive);
        Assert.Equal(395, balance!.Available); // 500 - 105
    }

    [Fact]
    public async Task PayingTwiceWithSameIdempotencyKeyReturnsTheSamePayment()
    {
        var serviceId = await SeedServiceAgainstElectroCoAsync();

        var customerResponse = await _client.PostAsJsonAsync("/api/customers", new CreateCustomerRequest { Name = "Omar", Phone = "0111111111" });
        var customer = await customerResponse.Content.ReadFromJsonAsync<Customer>(CaseInsensitive);
        await _client.PostAsJsonAsync($"/api/wallets/{customer!.Id}/topup", new TopUpRequest { Amount = 500 });

        var key = Guid.NewGuid().ToString();
        var request = new PayBillRequest { CustomerId = customer.Id, ServiceId = serviceId, AmountDue = 50, IdempotencyKey = key, BillerInput = "12345" };

        var first = await _client.PostAsJsonAsync("/api/payments", request);
        var second = await _client.PostAsJsonAsync("/api/payments", request);

        var firstPayment = await first.Content.ReadFromJsonAsync<PaymentResponse>(CaseInsensitive);
        var secondPayment = await second.Content.ReadFromJsonAsync<PaymentResponse>(CaseInsensitive);

        Assert.Equal(firstPayment!.Id, secondPayment!.Id);
    }
}
