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
            var player = new Player {Id = 1, FirstName = "Janne", LastName = "Json", Email = "janne@example.com" };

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


    }
}
