using Moq;
using SnookerTournamentAPI.Models;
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

        [Fact]
        public async Task GetAllAsync_MockTwoPlayers_ReturnsList()
        {
            //Arrange
            //1. Variabler för att ställa in Mocken
            var playerOne = new Player { FirstName = "Janne", LastName = "Json", Email = "janne@example.com" };
            var playerTwo = new Player { FirstName = "Hasse", LastName = "Hson", Email = "hasse@example.com" };

            //Listan är mockens svar och mitt facit.
            var playerList = new List<Player> { playerOne, playerTwo };

            //2. Mock av repositoryt skapas
            var playerRepositoryMock = new Mock<IPlayerRepository>();

            //Mocken ställs in med variabler (Är en fake-IPlayerRepository).
            //När någon anropar GetAllAsync() på repositoryt svarar den servicen med listan.
            playerRepositoryMock
                .Setup(p => p.GetAllAsync())
                .ReturnsAsync(playerList);

            //3. Servicen (den riktiga) får mocken via playerRepositoryMock.Object
            //Servicen anropas och frågar mocken.
            var service = new PlayerService(playerRepositoryMock.Object);

            //Act
            var result = await service.GetAllAsync();

            //Assert
            Assert.Equal(playerList, result);
        }

        [Fact]
        public async Task GetByIdAsync_MockPlayerId_ReturnsPlayer()
        {
            //Arrange
            var player = new Player { Id = 1, FirstName = "Frasse", LastName = "Fson", Email = "frasse@example.com" };

            var playerRepositoryMock = new Mock<IPlayerRepository>();

            playerRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(player);

            var service = new PlayerService(playerRepositoryMock.Object);

            //Act
            var result = await service.GetByIdAsync(1);

            //Assert
            Assert.Equal(player, result);
        }

        [Fact]
        public async Task GetByIdAsync_MockWithoutExistingId_ReturnsNull()
        {
            //Arrange
            Player? nonExistingPlayer = null;

            var playerRepositoryMock = new Mock<IPlayerRepository>();

            playerRepositoryMock
            .Setup(p => p.GetByIdAsync(2))
            .ReturnsAsync(nonExistingPlayer);

            var service = new PlayerService(playerRepositoryMock.Object);

            //Act
            var result = await service.GetByIdAsync(2);

            //Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task CreateAsync_EmailAlreadyExists_ReturnsNull()
        {
            //Arrange
            var existingPlayer = new Player { FirstName = "Snurre", LastName = "Sprätt", Email = "snurre@example.com" };

            var playerRepositoryMock = new Mock<IPlayerRepository>();

            playerRepositoryMock
            .Setup(p => p.EmailExistsAsync("snurre@example.com"))
            .ReturnsAsync(true);

            var service = new PlayerService(playerRepositoryMock.Object);

            //Act
            var result = await service.CreateAsync(existingPlayer);

            //Assert
            Assert.Null(result);

            //Verify
            playerRepositoryMock.Verify(r => r.AddAsync(
            It.IsAny<Player>()),
            Times.Never);
        }

        [Fact]
        public async Task CreateAsync_SaveNewEmail_ReturnsPlayer()
        {
            //Arrange
            var player = new Player { FirstName = "Humlan", LastName = "Humbug", Email = "humbug@example.com" };

            var playerRepositoryMock = new Mock<IPlayerRepository>();

            playerRepositoryMock
            .Setup(p => p.EmailExistsAsync("humbug@example.com"))
            .ReturnsAsync(false);

            var service = new PlayerService(playerRepositoryMock.Object);

            //Act
            var result = await service.CreateAsync(player);

            //Assert
            Assert.Equal(player, result);

            playerRepositoryMock.Verify(n => n.AddAsync(player),
               Times.Once);
        }

        //Epost med mellanslag
        [Fact]
        public async Task CreateAsync_EmailWithSpace_ReturnsNull()
        {
            //Arrange
            var existingPlayer = new Player { FirstName = "Timmy", LastName = "Thåström", Email = " trim@example.com " };

            var playerRepositoryMock = new Mock<IPlayerRepository>();

            playerRepositoryMock
            .Setup(p => p.EmailExistsAsync("trim@example.com"))
            .ReturnsAsync(true);

            var service = new PlayerService(playerRepositoryMock.Object);

            //Act
            var result = await service.CreateAsync(existingPlayer);

            //Assert
            Assert.Null(result);
        }

        //Skapa Email med mellanslag - städa - spara utan mellanslag
        [Fact]
        public async Task CreateAsync_TrimEmailWithSpace_ReturnsTrimmedEmail()
        {
            //Arrange
            var existingPlayer = new Player { FirstName = "Trimmy", LastName = "Trimson", Email = " trimming@example.com " };

            var playerRepositoryMock = new Mock<IPlayerRepository>();

            playerRepositoryMock
            .Setup(p => p.EmailExistsAsync("trimming@example.com"))
            .ReturnsAsync(false);

            var service = new PlayerService(playerRepositoryMock.Object);

            //Act
            var result = await service.CreateAsync(existingPlayer);

            //Assert
            Assert.NotNull(result);
            Assert.Equal("trimming@example.com", result.Email);
        }

        //Skapa Email med Stor bokstav - trimma - spara med liten bokstav
        [Fact]
        public async Task CreateAsync_ConvertEmailToLower_ReturnsEmailToLower()
        {
            //Arrange
            var existingPlayer = new Player { FirstName = "Penny", LastName = "Penna", Email = "Penna@Example.com" };

            var playerRepositoryMock = new Mock<IPlayerRepository>();

            playerRepositoryMock
            .Setup(p => p.EmailExistsAsync("penna@example.com"))
            .ReturnsAsync(false);

            var service = new PlayerService(playerRepositoryMock.Object);

            //Act
            var result = await service.CreateAsync(existingPlayer);

            //Assert
            Assert.NotNull(result);
            Assert.Equal("penna@example.com", result.Email);
        }
    }
}
