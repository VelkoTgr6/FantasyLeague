using FantasyLeague.Infrastructure.Data.Common;
using System.Runtime.InteropServices;

namespace FantasyLeague.Core.MatchSimulation
{
    public class MatchSimulation
    {
        private readonly IRepository repository;
        public string teamA;
        public string teamB;
        public int scoreA { get; set; }
        public int scoreB { get; set; }

        public MatchSimulation(string _teamA,string _teamB)
        {
            teamA = _teamA;
            teamB = _teamB;
        }

        private void DetermineScores()
        {
            scoreA = new Random().Next(10);
            scoreB = new Random().Next(10);
            //dictinary for returning team-score or list with scoresA,B
        }
        
    }
}
