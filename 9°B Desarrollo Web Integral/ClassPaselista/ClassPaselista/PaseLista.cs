using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassPaselista
{
    public class PaseLista
    {
        public DateTime fecha { get; set; }
        public string Matricula { get; set; }
        public Boolean asistencia { get; set; }
        public PaseLista()
        {
            asistencia = false;
        }

        public string MostrarDatos()
        {
            return $"Fecha: {fecha.ToShortDateString()} Matricula: {Matricula} Asistencia: {asistencia}";
        }
    }
}
