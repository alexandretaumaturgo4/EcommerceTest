using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace Ecommerce.Api.IntegrationTests;

public class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseFile = Path.Combine(
        Path.GetTempPath(), $"ecommerce-it-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
         
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = $"Data Source={_databaseFile}",
            });
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing && File.Exists(_databaseFile))
        {
            try { File.Delete(_databaseFile); }
            catch { /* arquivo temporário; ignora se estiver em uso */ }
        }
    }
}
