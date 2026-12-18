using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PayLink.Infrastructure.Data;

namespace PayLink.IntegrationTests;

// Hosts the real Api project (real Program.cs, real controllers, real
// middleware pipeline) but swaps SQL Server for a fresh InMemory database
// per test run, so these tests exercise actual HTTP requests end to end.
public class PayLinkApiFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = $"IntegrationTests-{Guid.NewGuid()}";

    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<PayLinkDbContext>>();
            services.AddDbContext<PayLinkDbContext>(options => options.UseInMemoryDatabase(_dbName));
        });
    }
}
