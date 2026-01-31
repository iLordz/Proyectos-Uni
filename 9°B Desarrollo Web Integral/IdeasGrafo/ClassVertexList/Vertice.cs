using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassVertexList
{
    public class Vertice
    {
        private ciudad info = null;
        private ListaAristas ListaEnlaces = 
            new ListaAristas();
        public Vertice (ciudad datos)
        {
            info = datos;
        }
        public string AgregarArista(int numV2, float costo2)
        {
            return ListaEnlaces.InsertaObjeto1(numV2, costo2);
        }

        public string[] MuestraAristas()
        {
            return ListaEnlaces.MostrarDatosColeccion();
        }

        public string infoCiudad()
        {
            return $"id: {info.idCiudad}" +
                $"Ciudad: {info.NomCiudad} " +
                $"Habitantes: {info.totalhabitantes} " +
                $"Superficie: {info.superficiekm}";
        }
    }
}
