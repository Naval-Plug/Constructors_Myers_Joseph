namespace Constructors_Myers_Joseph
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Game myGame = new Game("Stellar Blade", "Action Adventuer/Soulslike"); // Assigns title and genre for myGame

            Console.WriteLine($"One of my favorite games is {myGame.title}, it is rated {myGame.genre}, and it's PEAK!!!!"); // Uses given game name and genre

            Game myOtherGame = new Game(); // Calls new game and uses default value 

            Console.WriteLine($"One of my favorite games is {myOtherGame.title}, it is a {myOtherGame.genre}, and it's prolly PEAK!!!!"); // States unadjusted game and and genre
        }
    }
}
