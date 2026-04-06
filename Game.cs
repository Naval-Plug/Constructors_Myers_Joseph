using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Constructors_Myers_Joseph
{
    internal class Game
    {

        public string title, genre;

        public Game(string titleParam = "Unknown Title", string genreParam = "Casual") // Initializes game and its default values
        {
            title = titleParam;
            genre = genreParam;
        }

    }
}
