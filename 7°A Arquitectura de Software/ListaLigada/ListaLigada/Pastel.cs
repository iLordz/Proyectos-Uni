using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListaLigada
{
    public class Pastel
    {
        public string Sabor { get; set; }
        public string Tamaño { get; set; }
        public string Color { get; set; }
        public decimal PrecioVenta { get; set; }
        public int NumPersonas { get; set; }
        public double Peso { get; set; }
        public string Distribuidor { get; set; }
        public Pastel Siguiente { get; set; }

        public Pastel(string sabor, string tamaño, string color, decimal precioVenta, int numPersonas, double peso, string distribuidor)
        {
            Sabor = sabor;
            Tamaño = tamaño;
            Color = color;
            PrecioVenta = precioVenta;
            NumPersonas = numPersonas;
            Peso = peso;
            Distribuidor = distribuidor;
            Siguiente = null;
        }
    }

}

