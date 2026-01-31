using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pasteler
{
    public class Modificar
    {
        private List<Pastel> pasteles;

        public Modificar(List<Pastel> pasteles)
        {
            this.pasteles = pasteles;
        }

        public void ModificarPastel(int indice, string nuevoSabor, string nuevoTamaño, string nuevoColor, decimal nuevoPrecioVenta, int nuevoNumPersonas, double nuevoPeso, string nuevoDistribuidor)
        {
            if (indice >= 0 && indice < pasteles.Count)
            {
                Pastel pastel = pasteles[indice];
                pastel.Sabor = nuevoSabor;
                pastel.Tamaño = nuevoTamaño;
                pastel.Color = nuevoColor;
                pastel.PrecioVenta = nuevoPrecioVenta;
                pastel.NumPersonas = nuevoNumPersonas;
                pastel.Peso = nuevoPeso;
                pastel.Distribuidor = nuevoDistribuidor;
            }
        }
    }

}
