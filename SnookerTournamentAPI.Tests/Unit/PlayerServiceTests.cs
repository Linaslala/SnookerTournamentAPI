using Moq;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;

namespace SnookerTournamentAPI.Tests.Unit
{
    public class PlayerServiceTests
    {
        [Fact]
        public async Task GetAllAsync_MockWithoutSetup_ReturnsNull()
        {
            //Arrange
            var playerRepositoryMock = new Mock<IPlayerRepository>();

            var service = new PlayerService(playerRepositoryMock.Object);

            //Act
            var result = await service.GetAllAsync();

            //Assert
            Assert.Null(result);
        }
    }
}
