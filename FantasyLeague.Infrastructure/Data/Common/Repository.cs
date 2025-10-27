using FantasyLeague.Infrastructure.Data.Models;

namespace FantasyLeague.Infrastructure.Data.Common
{
    public class Repository : IRepository
    {
        private List<Team> Teams  = new List<Team>();
        private List<Player> Players = new List<Player>();
        public async Task AddPlayerAsync(Player player)
        {
            await Task.Delay(500);

            if (IsPlayerExisting(player))
            {
                Players.Add(player);
                Console.WriteLine($"Added player {player.Name}");
            }
            throw new Exception("No such player found!");
        }
        public async Task CreatePlayerAsync(string name, string position, int? goalsScored, int? rating)
        {
            await Task.Delay(500);
            
            var player = new Player
            {
                Name = name,
                Position = position,
                GoalsScored = goalsScored ?? 0,
                Rating = rating ?? 0
            };

            Players.Add(player);
            Console.WriteLine($"Successfully created player {name}");
        }

        public async Task DeletePlayerAsync(Player player)
        {
            await Task.Delay(500);

            if (IsPlayerExisting(player))
            {
                Players.Remove(player);
                Console.WriteLine($"Deleted player {player.Name}");
            }
            throw new Exception("No such player found!");
        }

        public async Task<List<Player>> GetAllPlayersAsync()
        {
            await Task.Delay(500);
            return Players.ToList();
        }

        public async Task<List<Team>> GetAllTeamsAsync()
        {
            await Task.Delay(500);
            return Teams.ToList();
        }

        public async Task<Team> GetTeamByNameAsync(string teamName)
        {
            await Task.Delay(500);

            if (Teams.Any(t => t.Name == teamName))
            {
                return Teams.FirstOrDefault(t => t.Name == teamName)!;
            }

            throw new Exception("No such team found!");
        }

        public async Task UpdatePlayerAsync(Player player)
        {
            await Task.Delay(500);

            if (IsPlayerExisting(player))
            {
                var playerData = Players.FirstOrDefault(p => p.Name == player.Name);

                playerData.Name = player.Name;
                playerData.Position = player.Position;
                playerData.GoalsScored = player.GoalsScored;
                playerData.Rating = player.Rating;

                Console.WriteLine($"Updated player details for {player.Name}");
            }
        }
        
        public bool IsPlayerExisting(Player player)
        {
            return Players.Any(player => player.Name == player.Name);
        }

        public bool IsTeamExisting(Team team)
        {
            return Teams.Any(team => team.Name == team.Name);
        }

        public async Task AddPlayerToTeam(Player player, Team team)
        {
            await Task.Delay(500);

            if (IsPlayerExisting(player) && IsTeamExisting(team))
            {
                team.Players.Add(player);
            }

            throw new Exception("No team or player found!");
        }

        public async Task UpdateTeamScorings(Team team)
        {
            await Task.Delay(500);

            if (IsTeamExisting(team))
            {
                var teamDetails = GetTeamByNameAsync(team.Name).Result;

                teamDetails.Wins = team.Wins;
                teamDetails.Losses = team.Losses;
                teamDetails.Draws = team.Draws;

                Console.WriteLine($"Updated {teamDetails.Name}'s Scores");
            }

            throw new Exception("No team found!");
        }
    }
}
