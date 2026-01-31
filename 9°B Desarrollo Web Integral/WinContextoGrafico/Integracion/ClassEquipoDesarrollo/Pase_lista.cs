using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassEquipoDesarrollo
{
    public class Pase_lista
    {
        public DateTime fecha { get; set; }
        public string matricula { get; set; }
        public Boolean asistencia { get; set; }

        public Pase_lista()
        {
            asistencia = false;
        }

        public string MostrarDatos()
        {
            return $"Fecha:  {fecha.ToShortDateString()} matrícula: {matricula} asistencia: {asistencia}";
                
        }
    }
}
