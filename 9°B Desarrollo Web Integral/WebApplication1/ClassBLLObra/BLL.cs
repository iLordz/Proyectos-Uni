using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ClassDALSQL;
using ClassEntidades;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Relational;

namespace ClassBLLObra
{
    public class BLL
    {
        private string cad = "";
        private DALSQL objdal = null;

        public BLL(string cadconex)
        {
            cad = cadconex;
            objdal = new DALSQL(cad);

        }

        public string ProbarConexion()
        {
            string m = "";
            objdal.AbrirConexion(ref m);
            return m;
        }

        public void insertarobra(contrarecibo nuevoperiod, ref string msj)
        {
            MySqlConnection cnt1 = null;

            try
            {
                cnt1 = objdal.AbrirConexion(ref msj);



                string query = " insert into contrarecibo (fecha, obra, extra)" +
                               "values(@fecha, @obra, @extra)";

                MySqlCommand cmd = new MySqlCommand(query, cnt1);

                cmd.Parameters.AddWithValue("@fecha", nuevoperiod.fecha);
                cmd.Parameters.AddWithValue("@obra", nuevoperiod.obra);
                cmd.Parameters.AddWithValue("@extra", nuevoperiod.extra);


                int filasAfectadas = cmd.ExecuteNonQuery();

                if (filasAfectadas > 0)
                {
                    msj = "Inserción exitosa";
                }
                else
                {
                    msj = "La inserción no se pudo realizar";
                }
            }
            catch (Exception ex)
            {
                msj = "Error: " + ex.Message;
            }
            finally
            {
                if (cnt1 != null)
                {
                    cnt1.Close();
                    cnt1.Dispose();
                }
            }
        }


        public List<obra> obtenerobra(ref string msj)
        {
            List<obra> listasalida = null;
            MySqlConnection cnt1 = null;

            cnt1 = objdal.AbrirConexion(ref msj);
            MySqlDataReader repo2 = null;
            repo2 = objdal.ConsultaDR("select * from obra;",
                cnt1, ref msj);
            if (repo2 != null)
            {
                listasalida = new List<obra>();
                while (repo2.Read())
                {

                    listasalida.Add(new obra()
                    {
                        idObra = repo2[0].ToString(),
                        nombreObra = repo2[1].ToString(),
                    });
                }
                cnt1.Close();
                cnt1.Dispose();
            }
            return listasalida;
        }

        public List<obra> obtenerobras(ref string msj)
        {
            List<obra> listasalida = null;
            MySqlConnection cnt1 = null;

            cnt1 = objdal.AbrirConexion(ref msj);
            MySqlDataReader repo2 = null;
            repo2 = objdal.ConsultaDR("SELECT \r\n\tcr.fecha,\r\n    o.NombreObra,\r\n    cr.extra\r\nFROM contrarecibo cr \r\nINNER JOIN obra o ON cr.obra = o.idObra;",
                cnt1, ref msj);
            if (repo2 != null)
            {
                listasalida = new List<obra>();
                while (repo2.Read())
                {

                    listasalida.Add(new obra()
                    {
                        idObra = repo2[0].ToString(),
                        nombreObra = repo2[1].ToString(),
                        extra = repo2[2].ToString(),
                    });
                }
                cnt1.Close();
                cnt1.Dispose();
            }
            return listasalida;
        }


        public void insertarcontrarecibo(detallecontra nuevoperiod, ref string msj)
        {
            MySqlConnection cnt1 = null;

            try
            {
                cnt1 = objdal.AbrirConexion(ref msj);



                string query = " insert into contrarecibo (obra, nota, total, pagada, Extra)" +
                               "values(@obra, @nota, @total, @pagada, @Extra)";

                MySqlCommand cmd = new MySqlCommand(query, cnt1);

                cmd.Parameters.AddWithValue("@obra", nuevoperiod.obra);
                cmd.Parameters.AddWithValue("@nota", nuevoperiod.nota);
                cmd.Parameters.AddWithValue("@total", nuevoperiod.total);
                cmd.Parameters.AddWithValue("@pagada", nuevoperiod.pagada);
                cmd.Parameters.AddWithValue("@Extra", nuevoperiod.extra);


                int filasAfectadas = cmd.ExecuteNonQuery();

                if (filasAfectadas > 0)
                {
                    msj = "Inserción exitosa";
                }
                else
                {
                    msj = "La inserción no se pudo realizar";
                }
            }
            catch (Exception ex)
            {
                msj = "Error: " + ex.Message;
            }
            finally
            {
                if (cnt1 != null)
                {
                    cnt1.Close();
                    cnt1.Dispose();
                }
            }
        }

        public List<nota> obtenerrecibo(ref string msj)
        {
            List<nota> listasalida = null;
            MySqlConnection cnt1 = null;

            cnt1 = objdal.AbrirConexion(ref msj);
            MySqlDataReader repo2 = null;
            repo2 = objdal.ConsultaDR("SELECT \r\n\tcr.iddetallecontrar,\r\n    o.NombreObra,\r\n    dcr.numeronota,\r\n    cr.total, \r\n    cr.pagada,\r\n    cr.Extra\r\nFROM notacompra dcr \r\nINNER JOIN obra o ON dcr.obra = o.idObra inner join detallecontrarecibo cr on cr.iddetallecontrar;",
                cnt1, ref msj);
            if (repo2 != null)
            {
                listasalida = new List<nota>();
                while (repo2.Read())
                {

                    listasalida.Add(new nota()
                    {
                        idnotacompra = repo2[0].ToString(),
                        nombreobra = repo2[1].ToString(),
                        numeronota = repo2[2].ToString(),
                        total = repo2[3].ToString(),
                        pagada = repo2[4].ToString(),
                        extra = repo2[5].ToString(),
                    });
                }
                cnt1.Close();
                cnt1.Dispose();
            }
            return listasalida;
        }


    }
}
