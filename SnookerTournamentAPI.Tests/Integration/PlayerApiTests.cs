using SnookerTournamentAPI.Models;
using System.Net;
using System.Net.Http.Json;

namespace SnookerTournamentAPI.Tests.Integration
{
    [Collection("Integration")]
    public class PlayerApiTests
    {
        private readonly HttpClient _client;

        public PlayerApiTests(TestWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetPlayers_TestDatabase_ReturnsOk()
        {
            //Arrange
            //Konstruktorn är arrange

            //Act
            var response = await _client.GetAsync("api/players");

            //Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task CreatePlayer_NewPlayer_ReturnsCreatedAndSaved()
        {
            //Arrange
            var player = new Player
            {
                FirstName = "Greta",
                LastName = "Gris",
                Email = "gris@example.com"
            };

            //Act
            var response = await _client.PostAsJsonAsync("/api/players", player);
            var createdPlayer = await response.Content.ReadFromJsonAsync<Player?>();
            Assert.NotNull(createdPlayer); //Guard Assertion (kontrollerar att det finns något att fortsätta med)
            var savedPlayer = await _client.GetFromJsonAsync<Player?>($"/api/players/{createdPlayer.Id}");

            //Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            Assert.NotNull(savedPlayer);
            Assert.Equal(player.FirstName, savedPlayer.FirstName);
            Assert.Equal(player.Email, savedPlayer.Email);
        }

        [Fact]
        public async Task GetPlayer_NonExistingPlayerId_ReturnsNotFound()
        {
            //Arrange
            //Konstruktorn är arrange

            //Act
            var response = await _client.GetAsync("api/players/999");

            //Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task Create_ExistingPlayer_ReturnsConflict()
        {
            //Arrange
            var player = new Player
            {
                FirstName = "Loffe",
                LastName = "Larsson",
                Email = "loffe@example.com"
            };
            var response = await _client.PostAsJsonAsync("/api/players", player);
            var createdPlayer = await response.Content.ReadFromJsonAsync<Player?>();
            Assert.NotNull(createdPlayer); //Guard Assertion (kontrollerar att det finns något att fortsätta med)
            
            //Act
            var responseNewPlayer = await _client.PostAsJsonAsync("/api/players", player);
            
            //Assert
            Assert.Equal(HttpStatusCode.Conflict, responseNewPlayer.StatusCode);
        }

        [Fact]
        public async Task Create_EmailCharachterControl_ReturnsConflict()
        {
            //Arrange
            var playerOne = new Player
            {
                FirstName = "Lille",
                LastName = "Skutt",
                Email = "LillESkutT@example.com"
            };
            var responseOne = await _client.PostAsJsonAsync("/api/players", playerOne);

            var playerTwo = new Player
            {
                FirstName = "Lille",
                LastName = "Skutt",
                Email = "lilleskutt@example.com"
            };
            
            //Act
            var responseNewPlayer = await _client.PostAsJsonAsync("/api/players", playerTwo);

            //Assert
            Assert.Equal(HttpStatusCode.Conflict, responseNewPlayer.StatusCode);
        }
    }
}
