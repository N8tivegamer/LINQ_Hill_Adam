using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_Hill_Adam
{
    internal class Game
    {
        /// <summary>
        /// Gets the full name of the game.
        /// </summary>
        public string Title { get; }

        /// <summary>
        /// Gets the ESRB rating character (e.g., 'E', 'T', 'M').
        /// </summary>
        public char Esrb {get; }

        /// <summary>
        /// Gets the genre description. Note: Check for spelling consistency (e.g., "Action").
        /// </summary>
        public string Genre { get; }

        /// <summary>
        /// Initializes a new instance of the Game class.
        /// </summary>
        /// <param name="titleParam">The title of the game.</param>
        /// <param name="esrbParam">The ESRB rating character.</param>
        /// <param name="genreParam">The genre of the game.</param>
        public Game(string titleParam, char esrbParam, string genreParam)
        {
            // Assigning parameters to read-only properties
            Title = titleParam;
            Esrb = esrbParam;
            Genre = genreParam;
        }
    }
}
