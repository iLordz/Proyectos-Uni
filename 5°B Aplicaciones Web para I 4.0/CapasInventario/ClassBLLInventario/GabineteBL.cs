using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassADOsql5B;
using System.Data.SqlClient;
using ClassEntitiesInventario;

namespace ClassBLLInventario
{
    public class GabineteBL
    {
        public string cadenaBD { get; set; }
        private ClassSQLOperaciones obj_DAL = new ClassSQLOperaciones();

        //se hace un único constructor de la clase, para obligar que
        //pasen la cadena de conexión a la BD

        public GabineteBL(string cad)
        {
            cadenaBD = cad;
            obj_DAL.cadenaconx = cadenaBD;
        }


        public Boolean insertarGabinete(Gabinete nuevog, ref string msj)
        {
            Boolean salida = false;
            SqlConnection cnt = null;
            cnt = obj_DAL.AbrirConexion(ref msj);
            string sentencia = "insert into Gabinete(Modelo, TipoFprma, f_Marca) values('" + nuevog.modelo + "'," + nuevog.tipoforma + ",'" + nuevog.fmarca + "');";
            salida = obj_DAL.ModificarBD(sentencia, cnt, ref msj);
            return salida;
        }
    }
}
