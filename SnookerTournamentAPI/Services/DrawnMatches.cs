using SnookerTournamentAPI.Models;

namespace SnookerTournamentAPI.Services
{
    public class DrawnMatches
    {
        public DrawResult Status { get; set; }

        public List<Match> Matches
        { get; set; } = new List<Match>();
    }
}
