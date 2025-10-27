using FantasyLeague.ConsoleMenu;

namespace DraftKingsPreparationDay4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var cm = new ConsoleMenu();
            cm.StartAction(cm.MenuSelection());
            
        }
    }
}
