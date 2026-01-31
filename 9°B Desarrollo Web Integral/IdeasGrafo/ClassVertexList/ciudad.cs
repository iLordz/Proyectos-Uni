using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassVertexList
{
    public class ciudad
    {
        public int idCiudad {  get; set; }
        public string NomCiudad { get; set; }
        public int totalhabitantes { get; set; }
        public float superficiekm { get; set; }

        public ciudad() {}

        public ciudad(int id1, string nomC, int toth,
            float sup)
        {
            idCiudad = id1;
            NomCiudad = nomC;  
            totalhabitantes = toth;
            superficiekm = sup;
        }
    }
}
