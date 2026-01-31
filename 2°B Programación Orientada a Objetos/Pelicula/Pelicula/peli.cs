using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pelicula
{
    internal class peli
    {
        public string name { get; set; }
        public int year { get; set; }
        public string description { get; set; }
        public string cast { get; set; }
        public string director { get; set; }
        public string picture { get; set; }

        public peli(string name, int year, string description, string cast, string director, string picture) { 
        this.name = name;
            this.year = year;
            this.description = description;
            this.cast = cast;
            this.director = director;
            this.picture = picture;

        
        
        
        
        
        }


    }
}
