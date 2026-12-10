using System.Net;

namespace SnookerTournamentAPI.Tests.Integration
{
    public class PlayerApiTests : IClassFixture<TestWebApplicationFactory>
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
    }
}
