using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassPersistencia;
using ClassEntidades;

namespace ClassBusinessL
{
    public class BLPastel
    {
        private ListaLPastel
            milista = new ListaLPastel();

        //reglas del negocio o las reglas empresariales
        //los procesos u operaciones más importantes

        public string GuardaPastel(Pastel nuevecito)
        {
            return milista.AgregarNodo(nuevecito);
        }
        public List<string> MostrarPasteles()
        {
            return milista.MostrarLista();
        }
    }
}
