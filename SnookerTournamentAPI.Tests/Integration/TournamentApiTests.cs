using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SnookerTournamentAPI.Data;
using SnookerTournamentAPI.Models;
using System.Net;
using System.Net.Http.Json;
using System.Numerics;

namespace SnookerTournamentAPI.Tests.Integration
{
    [Collection("Integration")]
    public class TournamentApiTests
    {
        private readonly HttpClient _client;
        private readonly TestWebApplicationFactory _testWebApplicationFactory;

        public TournamentApiTests(TestWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
            _testWebApplicationFactory = factory;
        }

        [Fact]
        public async Task RegisterPlayer_NewPlayer_ReturnsOk()
        {
            //Arrange
            using var scope = _testWebApplicationFactory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var tournament = new Tournament
            {
                Name = "Turnerings-EM"
            };

            context.Tournaments.Add(tournament);
            await context.SaveChangesAsync();

            var player = new Player
            {
                FirstName = "Grodan",
                LastName = "Boll",
                Email = "grodan@example.com"
            };
            var createResponse = await _client.PostAsJsonAsync("/api/players", player);
            var createdPlayer = await createResponse.Content.ReadFromJsonAsync<Player?>();
            Assert.NotNull(createdPlayer);

            //Act
            var response = await _client.PostAsJsonAsync($"api/tournaments/{tournament.Id}/registrations", createdPlayer.Id);

            //Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task RegisterPlayer_NonExistingPlayer_ReturnsNotFound()
        {
            //Arrange
            using var scope = _testWebApplicationFactory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var tournament = new Tournament
            {
                Name = "Världens sämsta"
            };

            context.Tournaments.Add(tournament);
            await context.SaveChangesAsync();

            //Act
            var response = await _client.PostAsJsonAsync($"api/tournaments/{tournament.Id}/registrations", 999);

            //Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task GetPlayers_RegisteredPlayer_ReturnsListWithPlayer()
        {
            //Arrange
            using var scope = _testWebApplicationFactory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var tournament = new Tournament
            {
                Name = "Nu-kör-vi-Snooker"
            };

            context.Tournaments.Add(tournament);
            await context.SaveChangesAsync();

            var player = new Player
            {
                FirstName = "Kalle",
                LastName = "Anka",
                Email = "kalle@example.com"
            };
            var createResponse = await _client.PostAsJsonAsync("/api/players", player);
            var createdPlayer = await createResponse.Content.ReadFromJsonAsync<Player?>();
            Assert.NotNull(createdPlayer);
            var registerResponse = await _client.PostAsJsonAsync($"api/tournaments/{tournament.Id}/registrations", createdPlayer.Id);

            //Act
            var participants = await _client.GetFromJsonAsync<List<Player>>($"/api/tournaments/{tournament.Id}/players");

            //Assert
            Assert.NotNull(participants);
            Assert.Contains(participants, p => p.Email == player.Email);
        }

        [Fact]
        public async Task RegisterPlayer_DoubleRegistration_ReturnsConflict()
        {
            //Arrange
            using var scope = _testWebApplicationFactory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var tournament = new Tournament
            {
                Name = "Nationaldagscupen"
            };

            context.Tournaments.Add(tournament);
            await context.SaveChangesAsync();

            var player = new Player
            {
                FirstName = "Banan",
                LastName = "Arne",
                Email = "BanArne@example.com"
            };
            var createPlayer = await _client.PostAsJsonAsync("/api/players/", player);
            var registeredPlayer = await createPlayer.Content.ReadFromJsonAsync<Player?>();
            Assert.NotNull(registeredPlayer);

            var responseOne = await _client.PostAsJsonAsync($"api/tournaments/{tournament.Id}/registrations", registeredPlayer.Id);

            //Act
            var responseTwo = await _client.PostAsJsonAsync($"api/tournaments/{tournament.Id}/registrations", registeredPlayer.Id);

            //Assert
            Assert.Equal(HttpStatusCode.Conflict, responseTwo.StatusCode);
        }

        [Fact]
        public async Task RegisterPlayer_TournamentFull_ReturnsConflict()
        {
            //Arrange
            using var scope = _testWebApplicationFactory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var tournament = new Tournament
            {
                Name = "Turneringen"
            };

            context.Tournaments.Add(tournament);
            await context.SaveChangesAsync();

            for (int p = 1; p <= 16; p++)
            {
                var player = new Player { FirstName = "Hoppsan", LastName = "Sa", Email = $"hoppsa{p}@example.com" };

                var createPlayer = await _client.PostAsJsonAsync("/api/players/", player);
                var registeredPlayer = await createPlayer.Content.ReadFromJsonAsync<Player?>();
                Assert.NotNull(registeredPlayer);

                var response = await _client.PostAsJsonAsync($"api/tournaments/{tournament.Id}/registrations", registeredPlayer.Id);
            }

            var anotherPlayer = new Player { FirstName = "Hoppsan", LastName = "Sa", Email = $"hoppsa@example.com" };
            var createAnotherPlayer = await _client.PostAsJsonAsync("/api/players/", anotherPlayer);
            var anotherPlayerRegistered = await createAnotherPlayer.Content.ReadFromJsonAsync<Player?>();
            Assert.NotNull(anotherPlayerRegistered);

            //Act
            var result = await _client.PostAsJsonAsync($"api/tournaments/{tournament.Id}/registrations", anotherPlayerRegistered.Id);

            //Assert
            Assert.Equal(HttpStatusCode.Conflict, result.StatusCode);
        }

        [Fact]
        public async Task DrawMatches_ToFewPlayers_ReturnConflict()
        {
            //Arrange
            using var scope = _testWebApplicationFactory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var tournament = new Tournament
            {
                Name = "Inte så populär turnering turnering"
            };

            context.Tournaments.Add(tournament);
            await context.SaveChangesAsync();

            //Act
            var result = await _client.PostAsync($"api/tournaments/{tournament.Id}/draw", null);

            //Assert
            Assert.Equal(HttpStatusCode.Conflict, result.StatusCode);
        }


        [Fact]
        public async Task DrawMatches_EightPlayers_ReturnsOk()
        {
            //Arrange
            using var scope = _testWebApplicationFactory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var tournament = new Tournament
            {
                Name = "Världens bästa"
            };

            context.Tournaments.Add(tournament);
            await context.SaveChangesAsync();

            for (int p = 1; p <= 8; p++)
            {
                var player = new Player { FirstName = "Test", LastName = "Testsson", Email = $"Testsson{p}@example.com" };

                var createPlayer = await _client.PostAsJsonAsync("/api/players/", player);
                var registeredPlayer = await createPlayer.Content.ReadFromJsonAsync<Player?>();
                Assert.NotNull(registeredPlayer);

                var response = await _client.PostAsJsonAsync($"api/tournaments/{tournament.Id}/registrations", registeredPlayer.Id);
            }

            //Act
            var result = await _client.PostAsync($"api/tournaments/{tournament.Id}/draw", null);

            //Assert
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        }

        [Fact]
        public async Task RegisterPlayer_TournamentNotExists_ReturnsNotFound()
        {
            //Arrange
            var player = new Player
            {
                FirstName = "Bengan",
                LastName = "Bengtsson",
                Email = "bengane@example.com"
            };
            var createPlayer = await _client.PostAsJsonAsync("/api/players/", player);
            var registeredPlayer = await createPlayer.Content.ReadFromJsonAsync<Player?>();
            Assert.NotNull(registeredPlayer);

            //Act
            var response = await _client.PostAsJsonAsync("api/tournaments/999/registrations", registeredPlayer.Id);

            //Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}