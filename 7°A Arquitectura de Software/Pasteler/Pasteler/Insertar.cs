using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pasteler
{
    public class Insertar
    {
        private List<Pastel> pasteles;

        public Insertar()
        {
            pasteles = new List<Pastel>();
        }

        public void InsertarPastel(string sabor, string tamaño, string color, decimal precioVenta, int numPersonas, double peso, string distribuidor)
        {

            Pastel pastel = new Pastel(sabor, tamaño, color, precioVenta, numPersonas, peso, distribuidor);
            pasteles.Add(pastel);
        }

        public List<Pastel> ObtenerPasteles()
        {
            return pasteles;
        }
    }
}
