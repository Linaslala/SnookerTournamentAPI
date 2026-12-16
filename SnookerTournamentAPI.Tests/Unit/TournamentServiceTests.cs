using Moq;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnookerTournamentAPI.Tests.Unit
{
    public class TournamentServiceTests
    {
        [Fact]
        public async Task RegisterPlayerAsync_MockNewPlayer_ReturnsSuccess()
        {
            //Arrange
            var tournament = new Tournament { Id = 1, Name = "World Cup" };
            var player = new Player { Id = 1, FirstName = "Janne", LastName = "Json", Email = "janne@example.com" };

            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            var playerRepositoryMock = new Mock<IPlayerRepository>();

            tournamentRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(tournament);

            playerRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(player);

            var service = new TournamentService(tournamentRepositoryMock.Object, playerRepositoryMock.Object);

            //Act
            var result = await service.RegisterPlayerAsync(1, 1);

            //Assert
            Assert.Equal(RegistrationResult.Success, result);
        }

        [Fact]
        public async Task RegisterPlayerAsync_NonExistingPlayer_ReturnsPlayerNotFound()
        {
            //Arrange
            var tournament = new Tournament { Id = 1, Name = "World Cup" };
            Player? nonExistingPlayer = null;

            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            var playerRepositoryMock = new Mock<IPlayerRepository>();

            tournamentRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(tournament);

            playerRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(nonExistingPlayer);

            var service = new TournamentService(tournamentRepositoryMock.Object, playerRepositoryMock.Object);

            //Act
            var result = await service.RegisterPlayerAsync(1, 1);

            //Assert
            Assert.Equal(RegistrationResult.PlayerNotFound, result);

            //Verify
            tournamentRepositoryMock.Verify(n => n.AddRegistrationAsync(It.IsAny<TournamentRegistration>()),
                Times.Never);
        }

        [Fact]
        public async Task RegisterPlayerAsync_NonExistingTournament_ReturnsTournamentNotFound()
        {
            //Arrange
            Tournament? nonExistingTournament = null;

            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            var playerRepositoryMock = new Mock<IPlayerRepository>();

            tournamentRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(nonExistingTournament);

            var service = new TournamentService(tournamentRepositoryMock.Object, playerRepositoryMock.Object);

            //Act
            var result = await service.RegisterPlayerAsync(1, 1);

            //Assert
            Assert.Equal(RegistrationResult.TournamentNotFound, result);

            //Verify
            tournamentRepositoryMock.Verify(t => t.AddRegistrationAsync(It.IsAny<TournamentRegistration>()),
                Times.Never);

            playerRepositoryMock.Verify(p => p.GetByIdAsync(It.IsAny<int>()),
                Times.Never);
        }


        [Fact]
        public async Task GetPlayersAsync_MockTwoPlayers_ReturnsList()
        {
            //Arrange
            //1. Variabler för att ställa in Mocken
            var playerOne = new Player { FirstName = "Janne", LastName = "Json", Email = "janne@example.com" };
            var playerTwo = new Player { FirstName = "Hasse", LastName = "Hson", Email = "hasse@example.com" };

            //Listan är mockens svar och mitt facit.
            var playerList = new List<Player> { playerOne, playerTwo };

            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            var playerRepositoryMock = new Mock<IPlayerRepository>();

            //När någon anropar GetPlayersAsync() på repositoryt svarar den servicen med listan.
            tournamentRepositoryMock
                .Setup(t => t.GetPlayersAsync(1))
                .ReturnsAsync(playerList);

            //3. Servicen (den riktiga) får mocken.
            //Servicen anropas och frågar mocken.
            var service = new TournamentService(tournamentRepositoryMock.Object, playerRepositoryMock.Object);

            //Act
            var result = await service.GetPlayersAsync(1);

            //Assert
            Assert.Equal(playerList, result);
        }

        [Fact]
        public async Task RegisterPlayerAsync_AlreadyRegisteredPlayer_ReturnsAlreadyRegistered()
        {
            //Arrange
            var tournament = new Tournament { Id = 1, Name = "Veinge Cup" };
            var player = new Player { Id = 1, FirstName = "Pippi", LastName = "Långstrump", Email = "pippi@example.com" };

            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            var playerRepositoryMock = new Mock<IPlayerRepository>();

            tournamentRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(tournament);

            playerRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(player);

            tournamentRepositoryMock
            .Setup(p => p.IsPlayerRegisteredAsync(1, 1))
            .ReturnsAsync(true);

            var service = new TournamentService(tournamentRepositoryMock.Object, playerRepositoryMock.Object);

            //Act
            var result = await service.RegisterPlayerAsync(1, 1);

            //Assert
            Assert.Equal(RegistrationResult.AlreadyRegistered, result);

            //Verify
            tournamentRepositoryMock.Verify(r => r.AddRegistrationAsync(
                It.IsAny<TournamentRegistration>()),
                Times.Never);
        }

        [Fact]
        public async Task RegisterPlayer_TournamentIsFull_ReturnsTournamentFull()
        {
            var tournament = new Tournament { Id = 1, Name = "Hallandsmästerskapen" };
            var player = new Player { Id = 1, FirstName = "Trallalero", LastName = "Trallala", Email = "lalala@example.com" };
            var registrationCount = 16;

            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            var playerRepositoryMock = new Mock<IPlayerRepository>();

            tournamentRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(tournament);

            playerRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(player);

            tournamentRepositoryMock
            .Setup(p => p.GetRegistrationCountAsync(1))
            .ReturnsAsync(registrationCount);

            var service = new TournamentService(tournamentRepositoryMock.Object, playerRepositoryMock.Object);

            //Act
            var result = await service.RegisterPlayerAsync(1, 1);

            //Assert
            Assert.Equal(RegistrationResult.TournamentFull, result);

            //Verify
            tournamentRepositoryMock.Verify(r => r.AddRegistrationAsync(
                It.IsAny<TournamentRegistration>()),
                Times.Never);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(15)]
        public async Task RegisterPlayer_TournamentNotFull_ReturnsSuccess(int numberOfPlayers)
        {
            //Arrange
            var tournament = new Tournament { Id = 1, Name = "Koppen" };
            var player = new Player { Id = 1, FirstName = "Humle", LastName = "Dumle", Email = "humle@example.com" };
            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            var playerRepositoryMock = new Mock<IPlayerRepository>();

            tournamentRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(tournament);

            playerRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(player);

            tournamentRepositoryMock
            .Setup(p => p.GetRegistrationCountAsync(1))
            .ReturnsAsync(numberOfPlayers);

            var service = new TournamentService(tournamentRepositoryMock.Object, playerRepositoryMock.Object);

            //Act
            var result = await service.RegisterPlayerAsync(1, 1);

            //Assert
            Assert.Equal(RegistrationResult.Success, result);

            //Verify
            tournamentRepositoryMock.Verify(r => r.AddRegistrationAsync(
                It.IsAny<TournamentRegistration>()),
                Times.Once);

        }
    }
}
