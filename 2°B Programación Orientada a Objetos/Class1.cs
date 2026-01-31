using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp4
{
    class Movie
    {
        //Propiedades
        public String Name { get; set; }

        public int Year { get; set; }

        public String Description { get; set; }

        public String Picture { get; set; }

        public String Director { get; set; }

        public String Cast { get; set; }
        //Método construir

        public Movie()
        {
            this.Name = "Sin Nombre";
            this.Year = 2000;
            this.Description = "-";
            this.Picture = "";
            this.Director = "sin director";
            this.Cast = "Desconocido";
        }

        public Movie(String name, int year, string description, string picture,
            string director, string cast)
        {
            this.Name = name;
            this.Year = year;
            this.Description = description; 
        }
   
        //Métodos

    }


}
