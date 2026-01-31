using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassEntidades;

namespace ClassPersistencia
{
    public class ListaLPastel
    {
        private NodoP ancla = null;

        public string AgregarNodo(Pastel p1)
        {
            NodoP reciente = new NodoP();
            reciente.AsociaPastel(p1);
            string msj = "";

            if (ancla == null)
            {
                ancla = reciente;
                msj = "Primer nodo de la lista";
            }
            else
            {
                NodoP temp = null;
                temp = ancla;
                while (temp.siguiente !=null)
                {
                    temp = temp.siguiente;
                }
                temp.siguiente = reciente;
                msj = "Nodo normal en la lista";
            }
            return msj;
        }

        public List<string> MostrarLista()
        {
            List<string> cadenas
                = new List<string>();
            
            //referencia para recorrer la lista nodo a nodo

            NodoP t = null;
            t = ancla;
            while(t!=null)
            {
                cadenas.Add(t.DatoPastel());
                t = t.siguiente;
            }
            return cadenas;
        }
    }
}
