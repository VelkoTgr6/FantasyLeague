using FantasyLeague.Core.MatchSimulation;
using FantasyLeague.Infrastructure.Data.Common;

namespace FantasyLeague.ConsoleMenu
{
    public class ConsoleMenu
    {
        private readonly IRepository repository;

        public int MenuSelection()
        {
            Console.WriteLine("Welcome");
            Console.WriteLine("  To");
            Console.WriteLine("! Fantasy League !");
            Console.WriteLine("[1] View all teams");
            Console.WriteLine("[2] View players by team");
            Console.WriteLine("[3] Simulate a match");
            Console.WriteLine("[4] Show Leaderboard");
            Console.WriteLine("[0] Exit");
            Console.Write("Please select action from the menu...");

            var selection = int.Parse(Console.ReadLine());

            return selection;
        }

        public void StartAction(int input)
        {
            switch (input)
            {
                case 1:
                    var teams = repository.GetAllTeamsAsync().Result;
                    foreach(var team in teams)
                    {
                        Console.WriteLine(team.Name);
                    }
                    break;
                case 2:
                    var teamName = Console.ReadLine()!;
                    var players = repository.GetTeamByNameAsync(teamName).Result.Players.ToList();
                    foreach(var player in players)
                    {
                        Console.WriteLine($"{player.Name} ({player.Position} Goals Scored: {player.GoalsScored} Rating: {player.Rating}*)");
                    }
                    break;
                case 3:
                    var teamA = repository.GetTeamByNameAsync(Console.ReadLine()!).Result;
                    var teamB = repository.GetTeamByNameAsync(Console.ReadLine()!).Result;
                    
                    var ms = new MatchSimulation(teamA, teamB);

                    ms.MatchDetails();

                    break;
                case 4:
                    teams = repository.GetAllTeamsAsync().Result.OrderByDescending(t => t.Wins).ToList();

                    foreach (var team in teams)
                    {
                        Console.WriteLine($"{team.Name} W/L/D {team.Wins}:{team.Losses}:{team.Draws}");
                    }
                    break;
                default:
                    Console.WriteLine("Exiting...");
                    break;
            }
        }
    }
}
