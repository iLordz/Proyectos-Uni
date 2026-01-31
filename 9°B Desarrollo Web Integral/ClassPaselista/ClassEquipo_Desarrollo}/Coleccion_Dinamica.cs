using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassPaselista;


namespace ClassEquipo_Desarrollo_
{
    class Coleccion_Dinamica
    {
        private ElementoDinamico inicio = null;
        private int contElemnts = 0;

        public string insertaObjeto(PaseLista info)
        {
            string mensaje = "";
            ElementoDinamico nuevo = new ElementoDinamico();
            nuevo.datos = info;
            if (inicio == null)
            {   //no habia obj en la coleccion 
                //es el primero 
                inicio = nuevo;
                contElemnts++;
                mensaje = "Primer elemento de la colección";
            }
            else
            { // ya hay obj en la coleccion, 
                //hay que recorrer esos objetos y dejar una referencia
                // en el último objeto
                ElementoDinamico t = null;
                t = inicio;
                while (t.next!= null)
                {
                    t=t.next;
                }
                //Cuando llego aquí estoy seguro que t está en el
                //último 
                t.next = nuevo;
                contElemnts++;
                mensaje = "Ya no es el primer elemento";
            }
            return mensaje;
        }
        public string[] MostrarDatosColeccion_()
        {
            string[] cads = new string[contElemnts];
            ElementoDinamico z = null;
            z = inicio;
            int w = 0; //para la localidad el arreglo
            while (z.next != null)
            {
                cads[w] = z.datos.MostrarDatos();
                z=z.next;
            }
            return cads;
        }

    }
}
