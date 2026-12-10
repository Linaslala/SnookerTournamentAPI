using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SnookerTournamentAPI;
using SnookerTournamentAPI.Data;

public class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    private const string ConnectionString = "Server=localhost;Database=SnookerMatchDb_Test;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.Remove(
                services.Single(
                    d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>)));

            services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(ConnectionString));

            var serviceProvider = services.BuildServiceProvider();

            using var scope = serviceProvider.CreateScope();


            var context =
            scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

            context.Database.EnsureCreated();
        });
    }
}


