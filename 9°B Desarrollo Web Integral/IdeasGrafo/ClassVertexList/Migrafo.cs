using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassVertexList
{
    public class Migrafo
    {
        private List<Vertice> ListaAdy
            = new List<Vertice>();
        public string AgregarVertice(ciudad objinfo)
        {
            ListaAdy.Add(new Vertice(objinfo));
            return "Nuevo Vértice Creado";
        }
        public string AgregarArista(int VertOrig, int VertDest, 
            float cost3)
        {
            string msg = "";
            //hay que verificar que VertOrig y VertDest estén
            //en el rango de los objetos de List<>
            if (VertOrig >= 0 && VertOrig <= (ListaAdy.Count - 1))
            {
                if (VertDest >= 0 && VertDest <= (ListaAdy.Count - 1))
                {
                    ListaAdy[VertOrig].AgregarArista(VertDest, cost3);
                    msg = "Arista agregada";
                }
                else
                {
                    msg = "La posición del vértice destino" +
                          "no existe en la Lista de Adyacencia ";
                }
            }
            else
            {
                msg = "La posición del vértice destino" +
                      "no existe en la Lista de Adyacencia ";
            }
            return msg;
           
        }
        public string[] MostrarAristasVertices(int posiVert,
            ref string msg)
        {
            string[] salida = null;
            if (posiVert >= 0 && posiVert <= (ListaAdy.Count - 1))
            {
                salida = ListaAdy[posiVert].MuestraAristas();
                msg = "Correcto";
            }
            else
            {
                msg = "La posición del vértice destino" +
                      "no existe en la Lista de Adyacencia ";
            }
            return salida;
        }

        public string[] MostrarVertices()
        {
            string[] cads = new string[ListaAdy.Count];
            int h = 0;
            for(h=0; h <= ListaAdy.Count - 1; h++)
            {
                cads[h]=
                    ListaAdy[h].infoCiudad();
            }
            return cads;
        }
    }
}
