using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListaLigada
{
    public class ListaLigada
    {
        private Pastel inicio;

        public void Insertar(string sabor, string tamaño, string color, decimal precioVenta, int numPersonas, double peso, string distribuidor)
        {
            Pastel nuevoPastel = new Pastel(sabor, tamaño, color, precioVenta, numPersonas, peso, distribuidor);
            nuevoPastel.Siguiente = inicio;
            inicio = nuevoPastel;
        }

        public void InsertarAlFinal(string sabor, string tamaño, string color, decimal precioVenta, int numPersonas, double peso, string distribuidor)
        {
            Pastel nuevoPastel = new Pastel(sabor, tamaño, color, precioVenta, numPersonas, peso, distribuidor);

            if (inicio == null)
            {
                inicio = nuevoPastel;
            }
            else
            {
                Pastel actual = inicio;
                while (actual.Siguiente != null)
                {
                    actual = actual.Siguiente;
                }
                actual.Siguiente = nuevoPastel;
            }
        }

        public string MostrarNormal()
        {
            List<string> pastelesLista = new List<string>();
            Pastel actual = inicio;

            while (actual != null)
            {
                string pastelInfo = $"{actual.Sabor} {actual.Tamaño} {actual.Color} {actual.PrecioVenta} {actual.NumPersonas} {actual.Peso} {actual.Distribuidor}";
                pastelesLista.Add(pastelInfo);
                actual = actual.Siguiente;
            }
            string resultado = string.Join("\n", pastelesLista);

            return resultado;
        }


        private void MostrarInversoRecursivamente(Pastel actual, ref string resultado)
        {
            if (actual == null)
            {
                return;
            }
            MostrarInversoRecursivamente(actual.Siguiente, ref resultado);
            resultado += $"{actual.Sabor} {actual.Tamaño} {actual.Color} {actual.PrecioVenta} {actual.NumPersonas} {actual.Peso} {actual.Distribuidor} \n ";
            
        }
        public string MostrarInverso()
        {
            string resultado = "";
            MostrarInversoRecursivamente(inicio, ref resultado);
            return resultado;
        }

       
    }

}

