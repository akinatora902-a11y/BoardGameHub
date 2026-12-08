using BoardGameHub.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.VisualStudio.TestPlatform.TestHost;

namespace BoardGameHub.IntegrationTests
{
    
    public class BoardGameHubWebApplicationFactory : WebApplicationFactory<Program>
    {
        private readonly string databaseName = "BoardGameHub_IntegrationTests_" + Guid.NewGuid();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");

            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<DbContextOptions<BoardGameHubDbContext>>();
                services.RemoveAll<DbContextOptions>();

                services.AddDbContext<BoardGameHubDbContext>(options => options
                    .UseInMemoryDatabase(databaseName)
                    .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning)));
            });
        }
    }
}