using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pasteler
{
    public class Eliminar
    {
        private List<Pastel> pasteles;

        public Eliminar(List<Pastel> pasteles)
        {
            this.pasteles = pasteles;
        }

        public void EliminarPastel(int indice)
        {
            if (indice >= 0 && indice < pasteles.Count)
            {
                pasteles.RemoveAt(indice);
            }
        }
    }

}
