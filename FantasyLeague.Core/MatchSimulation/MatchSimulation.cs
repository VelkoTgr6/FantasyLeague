using FantasyLeague.Infrastructure.Data.Common;
using FantasyLeague.Infrastructure.Data.Models;
using System.Runtime.InteropServices;

namespace FantasyLeague.Core.MatchSimulation
{
    public class MatchSimulation
    {
        private readonly IRepository repository;
        public Team teamA;
        public Team teamB;
        public int scoreA { get; set; }
        public int scoreB { get; set; }

        public MatchSimulation(Team _teamA,Team _teamB)
        {
            teamA = _teamA;
            teamB = _teamB;
        }

        public void DetermineScores()
        {
            scoreA = new Random().Next(10);
            scoreB = new Random().Next(10);
            //dictinary for returning team-score or list with scoresA,B
        }

        public async Task UpdateRandomScoringDetailsForTeams()
        {
            await Task.Delay(50);

            var firstTeam = repository.GetTeamByNameAsync(teamA.Name).Result;
            var secondTeam = repository.GetTeamByNameAsync(teamB.Name).Result;

            if (scoreA > scoreB)
            {
                firstTeam.Wins++;
                secondTeam.Losses++;
            }
            else if(scoreB < scoreA) 
            {
                secondTeam.Wins++;
                firstTeam.Losses++;
            }
            else
            {
                firstTeam.Draws++;
                secondTeam.Draws++;
            }

            await repository.UpdateTeamScorings(firstTeam);
            await repository.UpdateTeamScorings(secondTeam);
        }

        public async Task UpdateRandomPlayerGoals()
        {
            await Task.Delay(50);

            var firstTeam = repository.GetTeamByNameAsync(teamA.Name).Result;
            var secondTeam = repository.GetTeamByNameAsync(teamB.Name).Result;

            if (scoreA > scoreB)
            {
                var teamScore = scoreA;

                for (int i = 0; i < teamScore; i++)
                {
                    var rndPlayer = new Random().Next(firstTeam.Players.Count());
                    var rndGoals = new Random().Next(teamScore);
                    var player = firstTeam.Players[rndPlayer];

                    teamScore -= rndGoals;
                    player.GoalsScored += rndGoals;
                }
            }
            else if (scoreB > scoreA)
            {
                var teamScore = scoreB;

                for (int i = 0; i < teamScore; i++)
                {
                    var rndPlayer = new Random().Next(secondTeam.Players.Count());
                    var rndGoals = new Random().Next(teamScore);
                    var player = firstTeam.Players[rndPlayer];

                    teamScore -= rndGoals;
                    player.GoalsScored += rndGoals;
                }
            }
            else
            {
                var teamScore = scoreB;

                for (int i = 0; i < teamScore; i++)
                {
                    var rndPlayer = new Random().Next(firstTeam.Players.Count());
                    var rndGoals = new Random().Next(teamScore);
                    var rndPlayer2 = new Random().Next(secondTeam.Players.Count());
                    var rndGoals2 = new Random().Next(teamScore);

                    var player = firstTeam.Players[rndPlayer];
                    var player2 = secondTeam.Players[rndPlayer];

                    teamScore -= rndGoals;
                    player.GoalsScored += rndGoals;
                    player2.GoalsScored += rndGoals2;
                }
            }
        }
        
    }
}
