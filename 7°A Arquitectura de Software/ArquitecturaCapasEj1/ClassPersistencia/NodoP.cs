using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassEntidades;

namespace ClassPersistencia
{
    public class NodoP
    {
        private Pastel dato = null;
        public NodoP siguiente = null;

        public void AsociaPastel(Pastel nuevo)
        {
            dato = nuevo;
        }

        public string DatoPastel()
        {
            return dato.sabor + " " + dato.tamano + 
                " $" + dato.precio;
        }
    }
}
