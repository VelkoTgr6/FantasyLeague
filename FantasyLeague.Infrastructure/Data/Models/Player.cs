namespace FantasyLeague.Infrastructure.Data.Models
{
    public class Player
    {
        public string Name {  get; set; }
        public string Position {  get; set; }
        public int Rating {  get; set; } = 0;
        public int GoalsScored {  get; set; } = 0;
    }
}
