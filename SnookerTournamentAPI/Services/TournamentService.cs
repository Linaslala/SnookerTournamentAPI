using Microsoft.EntityFrameworkCore;
using SnookerTournamentAPI.Data;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;

namespace SnookerTournamentAPI.Services
{
    public class TournamentService : ITournamentService
    {
        private readonly ITournamentRepository _tournamentRepository;
        private readonly IPlayerRepository _playerRepository;
        const int MaxTournamentPlayers = 16;
        const int MinimumPlayersForDraw = 8;

        public TournamentService(ITournamentRepository tournamentRepository,
        IPlayerRepository playerRepository)
        {
            _tournamentRepository = tournamentRepository;
            _playerRepository = playerRepository;
        }

        public async Task<List<Tournament>> GetAllAsync()
        {
            return await _tournamentRepository.GetAllAsync();
        }

        public async Task<Tournament?> GetByIdAsync(int id)
        {
            return await _tournamentRepository.GetByIdAsync(id);
        }

        public async Task<RegistrationResult> RegisterPlayerAsync(
            int tournamentId, int playerId)
        {
            var tournament =
                await _tournamentRepository.GetByIdAsync(tournamentId);

            if (tournament is null)
                return RegistrationResult.TournamentNotFound;

            var player =
                await _playerRepository.GetByIdAsync(playerId);

            if (player is null)
                return RegistrationResult.PlayerNotFound;

            var playerIsRegistered =
                await _tournamentRepository.IsPlayerRegisteredAsync(tournamentId, playerId);

            if (playerIsRegistered)
                return RegistrationResult.AlreadyRegistered;

            var numberOfPlayers =
                await _tournamentRepository.GetRegistrationCountAsync(tournamentId);

            if (numberOfPlayers >= MaxTournamentPlayers)
                return RegistrationResult.TournamentFull;

            var registration = new TournamentRegistration
            {
                TournamentId = tournamentId,
                PlayerId = playerId
            };

            await _tournamentRepository.AddRegistrationAsync(registration);

            return RegistrationResult.Success;
        }

        public async Task<List<Player>> GetPlayersAsync(int tournamentId)
        {
            return await _tournamentRepository.GetPlayersAsync(tournamentId);
        }

        public async Task<DrawnMatches> DrawMatchesAsync(int tournamentId)
        {
            var tournament = await _tournamentRepository
            .GetByIdAsync(tournamentId);

            if (tournament == null)
                return new DrawnMatches { Status = DrawResult.TournamentNotFound };

            var players = await _tournamentRepository
                .GetPlayersAsync(tournamentId);

            if (players.Count < MinimumPlayersForDraw)
                return new DrawnMatches { Status = DrawResult.NotEnoughPlayersForDraw };

            if (players.Count % 2 == 1)
                return new DrawnMatches { Status = DrawResult.NotAnEvenNumberOfPlayers };

            var matches = CreateDraw(tournamentId, players);

            await _tournamentRepository.AddMatchesAsync(matches);

            var drawnMatches = new DrawnMatches
            {
                Status = DrawResult.Success,
                Matches = matches
            };

            return drawnMatches;
        }

        private List<Match> CreateDraw(int tournamentId, List<Player> players)
        {
            // TODO KRAV-07:
            // Kontrollera minst 8 deltagare och jämnt antal.
            // Slumpa och para ihop spelarna.
            // Varje spelare får förekomma en gång.
            // Hantera även försök till otillåten lottning.
            var matches = new List<Match>();

            var mixedPlayers = players.OrderBy(d => Random.Shared.Next()).ToList();

            for (int m = 0; m < mixedPlayers.Count; m += 2)
            {
                matches.Add(new Match
                {
                    Player1Id = mixedPlayers[m].Id,
                    Player2Id = mixedPlayers[m + 1].Id,
                    TournamentId = tournamentId
                });
            }

            return matches;
        }
    }
}
