using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassModeloPrueba
{
    class ColeccionObra
    {
        Obra[] arre = new Obra[20];

        public void Inicializa()
        {
            arre[0] = new Obra()
            {
                idObra = 50,
                Nombre = "Casa Residencial Azul",
                Direccion = "Fraccionamiento Rincon de San Andrés No, 40",
                Dueno = "Lic Juan Carlos Romero"
            };

            arre[0] = new Obra()
            {
                idObra = 55,
                Nombre = "Casa Residencial Azul",
                Direccion = "Plaza Olivos No, 33",
                Dueno = "Susana Ortega Lara"
            };
            control++;
        }

        public Obra[] ObtenObras(ref int totalelementos)
        {
            totalelementos = control;
            return arre;
        }
    }
}
