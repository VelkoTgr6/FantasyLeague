namespace FantasyLeague.Infrastructure.Data.Models
{
    public class Team
    {
        public string Name { get; set; } = null!;
        public string Coach { get; set; } = null!;
        public List<Player> Players { get; set; }
        public int Wins {  get; set; }
        public int Losses { get; set; }
        public int Draws { get; set; }
    }
}
