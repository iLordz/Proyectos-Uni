using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ClassEntitiesInventario; //caoa de entidades
using ClassADOsql5B; //capa DAL
using System.Data.SqlClient; //proveedor de datos 
using System.Data; //para DataSet

namespace ClassBLLInventario
{
    public class MarcaBL
    {
        public string cadenaBD { get; set; }
        private ClassSQLOperaciones obj_DAL = new ClassSQLOperaciones();

        //se hace un único constructor de la clase, para obligar que
        //pasen la cadena de conexión a la BD

        public MarcaBL(string cad)
        {
            cadenaBD = cad;
            obj_DAL.cadenaconx = cadenaBD;
        }

        //primer regla: Insertar una marca

        public Boolean insertarMarca (Marca nueva, ref string msj)
        {
            Boolean salida = false;
            SqlConnection cnt = null;
            cnt = obj_DAL.AbrirConexion(ref msj);
            string sentencia = "insert into Marca(Marca, id_Componente, Extra) values('" + nueva.marca + "'," + nueva.idcomponente + ",'" + nueva.extra + "');";
            salida = obj_DAL.ModificarBD(sentencia, cnt, ref msj);
            return salida;
        }

        public DataTable MostrarTodasMarcas(ref string msj)
        {
            DataTable dt = null;
            DataSet caja = null;
            SqlConnection cnt = null;
            cnt = obj_DAL.AbrirConexion(ref msj);

            string consul = "select * from marca;";
            caja = obj_DAL.ConsultaDS(consul, cnt, ref msj);
            if(caja!=null)
            {
                dt = caja.Tables[0];
            }
            return dt;
        }

        private DataTable EjecutarConsulta(ref string msj)
        {
            return EjecutarConsulta("select* from marca;", ref msj)
        }

        public Marca [] ObtenerMarcaseIds()
        {
            string j = "";
            DataTable dtresultante = null;
            Marca[] arresalida = null;
            //obtenemos la consulta de todas las marcas
            dtresultante = MostrarTodasMarcas(ref j);
            int c = 0, totalren = 0;
            DataRow renten = null;
            //Este DataRow va a servir para "brincar" entre los DataRows
            //del DataTable resultante
            if(dtresultante!=null)
            {
                totalren = dtresultante.Rows.Count;
                arresalida = new Marca[totalren];
                for (c=0; c<=totalren-1; c++)
                {
                    renten = dtresultante.Rows[c];
                    arresalida[c] = new Marca();
                    arresalida[c].idmarca = (int)renten[0];
                    arresalida[c].marca = renten["Marca"].ToString();

                }
            }
            return arresalida;
        }
    }
}
