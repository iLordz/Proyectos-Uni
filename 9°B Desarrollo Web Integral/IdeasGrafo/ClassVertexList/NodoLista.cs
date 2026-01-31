using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassVertexList
{
    public class NodoLista
    {
        //posici+on del vertice en la lista adyacencia 
        //a la que tiene un enlace

        //no se pone cero porque existe el vértice
        //en la posición[0]
        public int vertexNum = -1; 

        //costo para llegar a ese vértice
        public float costo {  get; set; }

        //enlace de la lista ligada 
        public NodoLista next = null;
    }
}
