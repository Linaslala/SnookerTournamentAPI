using Moq;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;
using System.Numerics;

namespace SnookerTournamentAPI.Tests.Unit
{
    public class TournamentServiceTests
    {
        [Fact]
        public async Task RegisterPlayerAsync_MockNewPlayer_ReturnsSuccess()
        {
            //Arrange
            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            var playerRepositoryMock = new Mock<IPlayerRepository>();

            var service = new TournamentService(tournamentRepositoryMock.Object, playerRepositoryMock.Object);

            var tournament = new Tournament { Id = 1, Name = "World Cup" };
            var player = new Player { Id = 1, FirstName = "Janne", LastName = "Json", Email = "janne@example.com" };

            tournamentRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(tournament);

            playerRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(player);

            //Act
            var result = await service.RegisterPlayerAsync(1, 1);

            //Assert
            Assert.Equal(RegistrationResult.Success, result);
        }

        [Fact]
        public async Task RegisterPlayerAsync_NonExistingPlayer_ReturnsPlayerNotFound()
        {
            //Arrange
            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            var playerRepositoryMock = new Mock<IPlayerRepository>();

            var service = new TournamentService(tournamentRepositoryMock.Object, playerRepositoryMock.Object);

            var tournament = new Tournament { Id = 1, Name = "World Cup" };
            Player? nonExistingPlayer = null;

            tournamentRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(tournament);

            playerRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(nonExistingPlayer);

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
            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            var playerRepositoryMock = new Mock<IPlayerRepository>();

            var service = new TournamentService(tournamentRepositoryMock.Object, playerRepositoryMock.Object);

            Tournament? nonExistingTournament = null;

            tournamentRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(nonExistingTournament);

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
            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            var playerRepositoryMock = new Mock<IPlayerRepository>();

            var service = new TournamentService(tournamentRepositoryMock.Object, playerRepositoryMock.Object);

            // Variabler för att ställa in Mocken
            var playerOne = new Player { FirstName = "Janne", LastName = "Json", Email = "janne@example.com" };
            var playerTwo = new Player { FirstName = "Hasse", LastName = "Hson", Email = "hasse@example.com" };

            //Listan är mockens svar och mitt facit.
            var playerList = new List<Player> { playerOne, playerTwo };

            //När någon anropar GetPlayersAsync() på repositoryt svarar den servicen med listan.
            tournamentRepositoryMock
                .Setup(t => t.GetPlayersAsync(1))
                .ReturnsAsync(playerList);

            //Act
            var result = await service.GetPlayersAsync(1);

            //Assert
            Assert.Equal(playerList, result);
        }

        [Fact]
        public async Task RegisterPlayerAsync_AlreadyRegisteredPlayer_ReturnsAlreadyRegistered()
        {
            //Arrange
            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            var playerRepositoryMock = new Mock<IPlayerRepository>();

            var service = new TournamentService(tournamentRepositoryMock.Object, playerRepositoryMock.Object);

            var tournament = new Tournament { Id = 1, Name = "Veinge Cup" };
            var player = new Player { Id = 1, FirstName = "Pippi", LastName = "Långstrump", Email = "pippi@example.com" };

            tournamentRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(tournament);

            playerRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(player);

            tournamentRepositoryMock
            .Setup(p => p.IsPlayerRegisteredAsync(1, 1))
            .ReturnsAsync(true);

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
            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            var playerRepositoryMock = new Mock<IPlayerRepository>();

            var service = new TournamentService(tournamentRepositoryMock.Object, playerRepositoryMock.Object);

            var tournament = new Tournament { Id = 1, Name = "Hallandsmästerskapen" };
            var player = new Player { Id = 1, FirstName = "Trallalero", LastName = "Trallala", Email = "lalala@example.com" };
            var registrationCount = 16;

            tournamentRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(tournament);

            playerRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(player);

            tournamentRepositoryMock
            .Setup(p => p.GetRegistrationCountAsync(1))
            .ReturnsAsync(registrationCount);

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
            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            var playerRepositoryMock = new Mock<IPlayerRepository>();

            var service = new TournamentService(tournamentRepositoryMock.Object, playerRepositoryMock.Object);

            var tournament = new Tournament { Id = 1, Name = "Koppen" };
            var player = new Player { Id = 1, FirstName = "Humle", LastName = "Dumle", Email = "humle@example.com" };

            tournamentRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(tournament);

            playerRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(player);

            tournamentRepositoryMock
            .Setup(p => p.GetRegistrationCountAsync(1))
            .ReturnsAsync(numberOfPlayers);

            //Act
            var result = await service.RegisterPlayerAsync(1, 1);

            //Assert
            Assert.Equal(RegistrationResult.Success, result);

            //Verify
            tournamentRepositoryMock.Verify(r => r.AddRegistrationAsync(
                It.IsAny<TournamentRegistration>()),
                Times.Once);
        }

        [Fact]
        public async Task DrawMatchesAsync_SevenRegisteredPlayers_ReturnsNotEnoughPlayersForDraw()
        {
            //Arrange
            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            var playerRepositoryMock = new Mock<IPlayerRepository>();

            var service = new TournamentService(tournamentRepositoryMock.Object, playerRepositoryMock.Object);

            var tournament = new Tournament { Id = 1 };

            var players = new List<Player>();
            for (int p = 0; p < 7; p++)
            {
                players.Add(new Player());
            }

            tournamentRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(tournament);

            tournamentRepositoryMock
            .Setup(p => p.GetPlayersAsync(1))
            .ReturnsAsync(players);

            //Act
            var result = await service.DrawMatchesAsync(1);

            //Assert
            Assert.Equal(DrawResult.NotEnoughPlayersForDraw, result.Status);

            //Verify
            tournamentRepositoryMock.Verify(r => r.AddMatchesAsync(
            It.IsAny<List<Models.Match>>()),
            Times.Never);
        }

        [Theory]
        [InlineData(9)]
        [InlineData(11)]
        [InlineData(13)]
        [InlineData(15)]
        public async Task DrawMatchesAsync_UnevenNumberOfPlayers_ReturnsNotAnEvenNumberOfPlayers(int unevenNumbers)
        {
            //Arrange
            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            var playerRepositoryMock = new Mock<IPlayerRepository>();

            var service = new TournamentService(tournamentRepositoryMock.Object, playerRepositoryMock.Object);

            var tournament = new Tournament { Id = 1 };

            var players = new List<Player>();
            for (int p = 0; p < unevenNumbers; p++)
            {
                players.Add(new Player());
            }

            tournamentRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(tournament);

            tournamentRepositoryMock
            .Setup(p => p.GetPlayersAsync(1))
            .ReturnsAsync(players);

            //Act
            var result = await service.DrawMatchesAsync(1);

            //Assert
            Assert.Equal(DrawResult.NotAnEvenNumberOfPlayers, result.Status);

            //Verify
            tournamentRepositoryMock.Verify(r => r.AddMatchesAsync(
            It.IsAny<List<Models.Match>>()),
            Times.Never);
        }

        [Fact]
        public async Task DrawMatchesAsync_NonExistingTournament_ReturnsTournamentNotFound()
        {
            //Arrange
            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            var playerRepositoryMock = new Mock<IPlayerRepository>();

            var service = new TournamentService(tournamentRepositoryMock.Object, playerRepositoryMock.Object);

            Tournament? nonExistingTournament = null;

            tournamentRepositoryMock
            .Setup(p => p.GetByIdAsync(999))
            .ReturnsAsync(nonExistingTournament);

            //Act
            var result = await service.DrawMatchesAsync(999);

            //Assert
            Assert.Equal(DrawResult.TournamentNotFound, result.Status);

            //Verify
            tournamentRepositoryMock.Verify(r => r.AddMatchesAsync(
            It.IsAny<List<Models.Match>>()),
            Times.Never);
        }

        [Theory]
        [InlineData(8)]
        [InlineData(10)]
        [InlineData(12)]
        [InlineData(14)]
        [InlineData(16)]
        public async Task DrawMatchesAsync_DrawPairs_ReturnsSuccess(int evenNumbers)
        {
            //Arrange
            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            var playerRepositoryMock = new Mock<IPlayerRepository>();

            var service = new TournamentService(tournamentRepositoryMock.Object, playerRepositoryMock.Object);

            var tournament = new Tournament { Id = 1 };

            var players = new List<Player>();
            for (int p = 0; p < evenNumbers; p++)
            {
                players.Add(new Player());
            }

            tournamentRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(tournament);

            tournamentRepositoryMock
            .Setup(p => p.GetPlayersAsync(1))
            .ReturnsAsync(players);

            //Act
            var result = await service.DrawMatchesAsync(1);

            //Assert
            Assert.Equal(DrawResult.Success, result.Status);

            //Verify
            tournamentRepositoryMock.Verify(r => r.AddMatchesAsync(
            It.IsAny<List<Models.Match>>()),
            Times.Once);
        }

        [Theory]
        [InlineData(8)]
        [InlineData(16)]
        public async Task DrawMatchesAsync_PairsAreDrawn_ReturnsSuccess(int numberOfPlayers)
        {
            //Arrange
            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            var playerRepositoryMock = new Mock<IPlayerRepository>();

            var service = new TournamentService(tournamentRepositoryMock.Object, playerRepositoryMock.Object);

            var tournament = new Tournament { Id = 1 };

            var players = new List<Player>();
            for (int p = 0; p < numberOfPlayers; p++)
            {
                players.Add(new Player());
            }

            tournamentRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(tournament);

            tournamentRepositoryMock
            .Setup(p => p.GetPlayersAsync(1))
            .ReturnsAsync(players);

            //Act
            var result = await service.DrawMatchesAsync(1);

            //Assert
            Assert.Equal(numberOfPlayers / 2, result.Matches.Count);

            //Verify
            tournamentRepositoryMock.Verify(r => r.AddMatchesAsync(
            It.IsAny<List<Models.Match>>()),
            Times.Once);
        }

        [Theory]
        [InlineData(8)]
        [InlineData(16)]
        public async Task DrawMatchesAsync_AssignPlayersToMatch_ReturnsSuccess(int numberOfPlayers)
        {
            //Arrange
            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            var playerRepositoryMock = new Mock<IPlayerRepository>();

            var service = new TournamentService(tournamentRepositoryMock.Object, playerRepositoryMock.Object);

            var tournament = new Tournament { Id = 1 };

            var players = new List<Player>();
            for (int p = 1; p <= numberOfPlayers; p++)
            {
                players.Add(new Player { Id = p });
            }

            tournamentRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(tournament);

            tournamentRepositoryMock
            .Setup(p => p.GetPlayersAsync(1))
            .ReturnsAsync(players);

            //Act
            var result = await service.DrawMatchesAsync(1);

            //Assert
            foreach (Player player in players)
            {
                Assert.Single(result.Matches, m =>
                m.Player1Id == player.Id || m.Player2Id == player.Id);
            }

            //Verify
            tournamentRepositoryMock.Verify(r => r.AddMatchesAsync(
            It.IsAny<List<Models.Match>>()),
            Times.Once);
        }

        [Theory]
        [InlineData(8)]
        [InlineData(16)]
        public async Task DrawMatchesAsync_AssignMatchesToTournament_ReturnsSuccess(int numberOfPlayers)
        {
            //Arrange
            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            var playerRepositoryMock = new Mock<IPlayerRepository>();

            var service = new TournamentService(tournamentRepositoryMock.Object, playerRepositoryMock.Object);

            var tournament = new Tournament { Id = 1 };

            var players = new List<Player>();
            for (int p = 1; p <= numberOfPlayers; p++)
            {
                players.Add(new Player { Id = p });
            }

            tournamentRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(tournament);

            tournamentRepositoryMock
            .Setup(p => p.GetPlayersAsync(1))
            .ReturnsAsync(players);

            //Act
            var result = await service.DrawMatchesAsync(1);

            //Assert
            foreach (var match in result.Matches)
            {
                Assert.Equal(tournament.Id, match.TournamentId);
            }

            //Verify
            tournamentRepositoryMock.Verify(r => r.AddMatchesAsync(
            It.IsAny<List<Models.Match>>()),
            Times.Once);
        }

        [Theory]
        [InlineData(16)]
        public async Task DrawMatchesAsync_DrawTwice_ReturnsDifferentPairs(int numberOfPlayers)
        {
            //Arrange
            var tournamentRepositoryMock = new Mock<ITournamentRepository>();
            var playerRepositoryMock = new Mock<IPlayerRepository>();

            var service = new TournamentService(tournamentRepositoryMock.Object, playerRepositoryMock.Object);

            var tournament = new Tournament { Id = 1 };

            var players = new List<Player>();
            for (int p = 1; p <= numberOfPlayers; p++)
            {
                players.Add(new Player { Id = p });
            }

            tournamentRepositoryMock
            .Setup(p => p.GetByIdAsync(1))
            .ReturnsAsync(tournament);

            tournamentRepositoryMock
            .Setup(p => p.GetPlayersAsync(1))
            .ReturnsAsync(players);

            //Act
            var firstDraw = await service.DrawMatchesAsync(1);
            var secondDraw = await service.DrawMatchesAsync(1);

            //Assert
            var firstPlayersId = firstDraw.Matches.Select(m => m.Player1Id);
            var secondPlayersId = secondDraw.Matches.Select(m => m.Player1Id);

            Assert.NotEqual(firstPlayersId, secondPlayersId);

            //Verify
            tournamentRepositoryMock.Verify(r => r.AddMatchesAsync(
            It.IsAny<List<Models.Match>>()),
            Times.Exactly(2));
        }
    }
}
