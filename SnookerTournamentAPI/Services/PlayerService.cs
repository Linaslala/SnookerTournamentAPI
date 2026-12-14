using Microsoft.EntityFrameworkCore;
using SnookerTournamentAPI.Data;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;

namespace SnookerTournamentAPI.Services
{
    public class PlayerService : IPlayerService
    {
        private readonly IPlayerRepository _repository;

        public PlayerService(IPlayerRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Player>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Player?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Player?> CreateAsync(Player player)
        {
            // TODO KRAV-01:
            // Förhindra registrering av samma e-postadress.
            // Hantera även misslyckad registrering på lämpligt sätt.
            player.Email = player.Email.Trim().ToLower();
        
            var emailExists = await _repository.EmailExistsAsync(player.Email);

            if (emailExists)
            {
                return null;
            }

            await _repository.AddAsync(player);

            return player;
        }
    }
}
