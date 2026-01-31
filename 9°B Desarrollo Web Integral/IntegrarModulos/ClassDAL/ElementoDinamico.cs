using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassEntidades;

namespace ClassDAL
{
    public class ElementoDinamico
    {
        public Pase_lista datos = new Pase_lista();
        public ElementoDinamico next = null;  // referencia al siguiente nodo
        public ElementoDinamico prev = null;  // referencia al nodo anterior
    }
}
