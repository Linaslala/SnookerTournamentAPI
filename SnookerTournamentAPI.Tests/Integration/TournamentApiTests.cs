using SnookerTournamentAPI.Models;
using System.Net;
using System.Net.Http.Json;

namespace SnookerTournamentAPI.Tests.Integration
{
    [Collection("Integration")]
    public class TournamentApiTests 
    {
        private readonly HttpClient _client;

        public TournamentApiTests(TestWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task RegisterPlayer_NewPlayer_ReturnsOk()
        {
            //Arrange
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
            var response = await _client.PostAsJsonAsync("api/tournaments/1/registrations", createdPlayer.Id);

            //Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task RegisterPlayer_NonExistingPlayer_ReturnsNotFound()
        {
            //Arrange är konstruktorn

            //Act
            var response = await _client.PostAsJsonAsync("api/tournaments/1/registrations", 999);

            //Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task GetPlayers_RegisteredPlayer_ReturnsListWithPlayer()
        {
            //Arrange
            var player = new Player
            {
                FirstName = "Kalle",
                LastName = "Anka",
                Email = "kalle@example.com"
            };
            var createResponse = await _client.PostAsJsonAsync("/api/players", player);
            var createdPlayer = await createResponse.Content.ReadFromJsonAsync<Player?>();
            Assert.NotNull(createdPlayer);
            var registerResponse = await _client.PostAsJsonAsync("api/tournaments/1/registrations", createdPlayer.Id);

            //Act
            var participants = await _client.GetFromJsonAsync<List<Player>>("/api/tournaments/1/players");

            //Assert
            Assert.NotNull(participants);
            Assert.Contains(participants, p => p.Email == player.Email);
        }
    }
}
