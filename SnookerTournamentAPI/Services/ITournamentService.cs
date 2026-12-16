using SnookerTournamentAPI.Models;

namespace SnookerTournamentAPI.Services
{
    public interface ITournamentService
    {
        Task<RegistrationResult> RegisterPlayerAsync(int tournamentId, int playerId);

        Task<List<Player>> GetPlayersAsync(int tournamentId);

        Task<DrawnMatches> DrawMatchesAsync(int tournamentId);
        Task<List<Tournament>> GetAllAsync();
        Task<Tournament?> GetByIdAsync(int id);
    }
}
