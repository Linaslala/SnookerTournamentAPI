using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SnookerTournamentAPI;
using SnookerTournamentAPI.Data;

public class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    private const string ConnectionString = "Server=localhost;Database=SnookerMatchDb_Test;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True";

    private bool _databaseDeleted = false;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.Remove(
                services.Single(
                    d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>)));

            services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(ConnectionString));
        });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && !_databaseDeleted)
        {
            _databaseDeleted = true;

            using var scope = Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var databaseName = context.Database.GetDbConnection().Database;

            if (databaseName != "SnookerMatchDb_Test")
            {
                throw new InvalidOperationException($"Cannot delete database {databaseName}. Tests may only delete SnookerMatchDb_Test");
            }

            context.Database.EnsureDeleted();
        }
        
        base.Dispose(disposing);
    }
}


