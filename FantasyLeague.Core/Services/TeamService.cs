using FantasyLeague.Core.Contracts;
using FantasyLeague.Infrastructure.Data.Common;
using FantasyLeague.Infrastructure.Data.Models;

namespace FantasyLeague.Core.Services
{
    public class TeamService : ITeamServicecs
    {
        private readonly IRepository repository;

        public TeamService(IRepository _repository)
        {
            repository = _repository;
        }

        public async Task<double> CalculateTeamAverageRating(Team team)
        {
            await Task.Delay(100);

            if (repository.IsTeamExisting(team))
            {
                var teamDetails = repository.GetTeamByNameAsync(team.Name).Result;
                double averageRating = teamDetails.Wins / (teamDetails.Wins + teamDetails.Draws + teamDetails.Losses);

                return averageRating;
            }

            throw new Exception($"No such team {team.Name} found");
        }

        public async Task<List<Player>> GetTop3PlayersByGoals()
        {
            await Task.Delay(100);

            var players = repository.GetAllPlayersAsync().Result
                .OrderByDescending(s => s.GoalsScored)
                .Take(3)
                .ToList();

            return players;
        }

        public async Task TransferPlayerToAnotherTeam(Player player, string teamName)
        {
            await Task.Delay(100);

            if (repository.IsPlayerExisting(player))
            {
                var team = repository.GetTeamByNameAsync(teamName).Result;

                await repository.AddPlayerToTeam(player, team);
            }

            throw new Exception("No such player found!");
        }

        public async Task UpdatePlayerStats(Player player)
        {
            await Task.Delay(100);

            if (repository.IsPlayerExisting(player))
            {
               await repository.UpdatePlayerAsync(player);
            }

            throw new Exception("No such player found!");
        }
    }
}
