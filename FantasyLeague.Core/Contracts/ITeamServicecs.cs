using FantasyLeague.Infrastructure.Data.Models;

namespace FantasyLeague.Core.Contracts
{
    public interface ITeamServicecs
    {
        Task TransferPlayerToAnotherTeam(Player player,string teamName);
        Task UpdatePlayerStats(Player player);
        Task<double> CalculateTeamAverageRating(Team team);
        Task<List<Player>> GetTop3PlayersByGoals();
    }
}
