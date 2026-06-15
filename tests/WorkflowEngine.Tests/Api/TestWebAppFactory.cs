using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WorkflowEngine.Infrastructure.Persistence;
using WorkflowEngine.Infrastructure.Seeding;

namespace WorkflowEngine.Tests.Api;

public class TestWebAppFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureServices(services =>
        {
            // Remove the SQL Server DbContext registration and replace with InMemory.
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<WorkflowDbContext>));
            if (descriptor is not null) services.Remove(descriptor);

            services.AddDbContext<WorkflowDbContext>(o => o.UseInMemoryDatabase("WorkflowTests"));

            // Build provider, ensure schema, and seed.
            var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<WorkflowDbContext>();
            db.Database.EnsureCreated();
            DatabaseSeeder.SeedAsync(db).GetAwaiter().GetResult();
        });
    }
}
