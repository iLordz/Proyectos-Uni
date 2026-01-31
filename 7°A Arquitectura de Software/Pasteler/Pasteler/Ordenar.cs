using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pasteler
{
    public class ordenar : IComparer<Pastel>
    {
        private string OrdenarPastel;

        public ordenar(string propiedad)
        {
            OrdenarPastel = propiedad;
        }

        public int Compare(Pastel x, Pastel y)
        {
            switch (OrdenarPastel)
            {
                case "Sabor":
                    return x.Sabor.CompareTo(y.Sabor);
                case "Tamaño":
                    return x.Tamaño.CompareTo(y.Tamaño);
                case "Color":
                    return x.Color.CompareTo(y.Color);
                case "PrecioVenta":
                    return x.PrecioVenta.CompareTo(y.PrecioVenta);
                case "NumPersonas":
                    return x.NumPersonas.CompareTo(y.NumPersonas);
                case "Peso":
                    return x.Peso.CompareTo(y.Peso);
                case "Distribuidor":
                    return x.Distribuidor.CompareTo(y.Distribuidor);
                default:
                    return 0; // En caso de propiedad no válida o ninguna especificada.
            }
        }
    }

}
