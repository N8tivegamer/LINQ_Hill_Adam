using System.ComponentModel.Design;
using System.Linq;

namespace LINQ_Hill_Adam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Game[] games = new Game[]
            {

                // --- List of Games ---
                  // Initializing a collection of Game objects with Title, ESRB rating, and Genre.
                    // Note: "Action" is spelled as "Acton" in the data below.
                new Game("Minecraft", 'E',"Action-adventure"),
                new Game("CS:GO", 'M',"FPS"),
                new Game("Elden Ring", 'M',"Action-adventure"),
                new Game("Valorant", 'T',"FPS"),
                new Game("Halo 3", 'M',"Acton FPS"),
                new Game("ZombCube", 'E',"FPS Survial"),
                new Game("Magnet Destroyer", 'E',"Hyper-Causal"),
                new Game("Paddle balls", 'E',"Arcade causal "),
                new Game("Rocket league", 'E',"Action Racing"),
                new Game("Fifa 22", 'E',"Sport"),
            };

            // Filters for titles shorter than 9 characters and converts the output to Uppercase.
            var shortGames = from game in games
                             where game.Title.Length < 9
                             select $"Game Title: {game.Title.ToUpper()}";

            foreach (var game in shortGames)
            {
                Console.WriteLine(game);
            }

            // Uses Method Syntax (Lambda) to find "Minecraft" and format its full details.
            var mineCraft = games.Where(game => game.Title == "Minecraft")
                                    .Select(game => $"Title: {game.Title}, ESRB: {game.Esrb}, Genre :{game.Genre} " );

            // Displays the first match found, or null if no match exists.
            Console.WriteLine(mineCraft.FirstOrDefault());


            // Retrieves only the titles of games rated 'T' for Teen.
            var tRated = from game in games
                         where game.Esrb == 'T'
                         select game.Title;


            Console.WriteLine("T Rated Games:");
            foreach (var game in tRated)
            {
                Console.WriteLine(game);
            }

            var eRatedAction = from game in games
                               where game.Esrb == 'E' && game.Genre.Contains("Action")
                               select game.Title;


            Console.WriteLine("E Rated Action Games:");
            foreach (var game in eRatedAction)
            {
                Console.WriteLine(game);
            }
        }
    }
}
