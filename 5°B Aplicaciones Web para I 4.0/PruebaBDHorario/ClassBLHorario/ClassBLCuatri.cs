using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassADOsql5B;
using System.Data.SqlClient;
using System.Data;

namespace ClassBLHorario
{
    public class ClassBLCuatri
    {
        private ClassSQLOperaciones obDAL = null;

        public ClassBLCuatri(string cadcnx)
        {
            obDAL = new ClassSQLOperaciones();
            obDAL.cadenaconx = cadcnx;
        }

        public DataTable MuestraCuatrimestre(ref string msg)
        {
            DataTable dtsalida = null;
            DataSet ds1 = null;
            SqlConnection cnt = obDAL.AbrirConexion(ref msg);
            ds1 = obDAL.ConsultaDS("select * from cuatrimestre",
                cnt, ref msg);
            if (ds1 != null)
            {
                dtsalida = ds1.Tables[0];
            }
            return dtsalida;
        }
    }
}
