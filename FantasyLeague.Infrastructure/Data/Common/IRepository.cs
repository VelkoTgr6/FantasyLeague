using FantasyLeague.Infrastructure.Data.Models;

namespace FantasyLeague.Infrastructure.Data.Common
{
    public interface IRepository
    {
        Task CreatePlayerAsync(string name,string position,int? goalsScored,int? rating);
        Task AddPlayerAsync(Player player);
        Task UpdatePlayerAsync(Player player);
        Task DeletePlayerAsync(Player player);
        Task<Team> GetTeamByNameAsync(string teamName);
        Task AddPlayerToTeam(Player player, Team team);
        Task UpdateTeamScorings(Team team);
        Task<List<Team>> GetAllTeamsAsync();
        Task<List<Player>> GetAllPlayersAsync();
        bool IsPlayerExisting(Player player);
        bool IsTeamExisting(Team team);
    }
}
