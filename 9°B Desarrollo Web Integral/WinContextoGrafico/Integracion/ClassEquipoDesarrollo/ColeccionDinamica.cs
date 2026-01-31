using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassEquipoDesarrollo
{
    public class ColeccionDinamica
    {
        private ElementoDinamico inicio = null;
        private ElementoDinamico fin = null;
        private int contElements = 0;

        public string InsertaObjeto(Pase_lista info)
        {
            string mensaje = "";
            ElementoDinamico nuevo = new ElementoDinamico();
            nuevo.datos = info;
            if (inicio == null)
            {
                inicio = nuevo;
                fin = nuevo;
                contElements++;
                mensaje = "\nIngresó el primer elemento de la coleccion\n";
            }
            else
            {
                fin.next = nuevo;
                nuevo.prev = fin;
                fin = nuevo;
                contElements++;
                mensaje = "\nIngresó un nuevo elemento, 'ya no es el primer elemento'\n";
            }
            return mensaje;
        }

        public string[] MostrarDatosColeccion()
        {
            string[] cads = new string[contElements];
            ElementoDinamico z = inicio;
            int w = 0;
            while (z != null)
            {
                cads[w] = z.datos.MostrarDatos();
                z = z.next;
                w++;
            }
            return cads;
        }

        public string MostrarPorMatricula3(string matri)
        {
            ElementoDinamico z = inicio;
            Pase_lista encontrado = null;
            while (z != null)
            {
                if (z.datos.matricula == matri)
                {
                    encontrado = z.datos;
                    break;
                }
                z = z.next;
            }
            return encontrado != null ? $"\n si se encontro: {encontrado.MostrarDatos()}\n" : "\nNOO se encontro\n";
        }

       
       private ElementoDinamico busqueda2(string matri)
        {
            // referencia para recorrido
            ElementoDinamico z = inicio;
            // referenci para encontrarlo
            ElementoDinamico enc = null;             
            while (z != null)
            {
                if (z.datos.matricula == matri)
                {
                    enc= z;
                    break; 
                }
                z = z.next;
            }
            return enc;
        }

        public string MostrarPorMatricula(string matri)
        {
            ElementoDinamico res = busqueda2(matri);
            string m = "";
            if (res != null)
                m = "Siii se encontró " + res.datos.MostrarDatos();
            else
                m = "Noo se encontró";
            return m;
        }


            public string[] MostrarDatosColeccionInversa()
        {
            string[] cads = new string[contElements];
            ElementoDinamico z = fin;
            int w = 0;
            while (z != null)
            {
                cads[w] = z.datos.MostrarDatos();
                z = z.prev;
                w++;
            }
            return cads;
        }

        public string EliminarPorMatricula(string matri)
        {
            ElementoDinamico z = busqueda2(matri);
            string m2 = "";
            if (z != null)
            {
                if (z.prev != null)
                {
                    z.prev.next = z.next;
                }
                else
                {
                    inicio = z.next;
                }
                if (z.next != null)
                {
                    z.next.prev = z.prev;
                }
                else
                {
                    fin = z.prev;
                }
                contElements--;
                m2 = $"\n Se eliminó el registro con la siguiente matricula: {matri}\n";
            }
            else
                m2="\nNOO se encontro\n";
            return m2;
        }
    }
}

