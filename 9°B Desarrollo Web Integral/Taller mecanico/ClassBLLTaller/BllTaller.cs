using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using ClassEntidades;
using ClassDalSQL;

namespace ClassBLLTaller
{
    public class BllTaller
    {
        private string cad = "";
        private DalSQL objdal = null;
        public BllTaller(string cadconex)
        {
            cad = cadconex;
            objdal = new DalSQL(cad);

        }

        public string ProbarConexion()
        {
            string m = "";
            objdal.AbrirConexion(ref m);
            return m;
        }

        public void Inserautol(Entradaauto nuevoperiod, ref string msj)
        {
            MySqlConnection cnt1 = null;

            try
            {
                cnt1 = objdal.AbrirConexion(ref msj);



                string query = " insert into entradaauto (cliente, auto, fecha,Falla,extra)"+
                               "values(@cliente, @auto, @fecha, @falla, @extra)";

                MySqlCommand cmd = new MySqlCommand(query, cnt1);

                cmd.Parameters.AddWithValue("@cliente", nuevoperiod.Nombre);
                cmd.Parameters.AddWithValue("@auto", nuevoperiod.auto);
                cmd.Parameters.AddWithValue("@fecha", nuevoperiod.fecha);
                cmd.Parameters.AddWithValue("@falla", nuevoperiod.falla);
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
        public List<Entradaauto> obtenerobra(
       ref string msj)
        {
            List<Entradaauto> listasalida = null;
            MySqlConnection cnt1 = null;

            cnt1 = objdal.AbrirConexion(ref msj);
            MySqlDataReader repo2 = null;
            repo2 = objdal.ConsultaDR("SELECT  ea.idEntradaAuto,   c.Nombre,   c.App,    c.Apm,   a.Modelo,    m.Marca,    a.año,   a.color,    a.placas,   a.estado,    ea.fecha,   ea.falla,   ea.extra FROM entradaauto ea INNER JOIN cliente c ON ea.cliente = c.Id_Cliente\r\n   inner join automovil a on ea.auto = a.Id_Auto\r\n   inner join marca m on a.marca = m.Id_marca ",
                cnt1, ref msj);
            if (repo2 != null)
            {
                listasalida = new List<Entradaauto>();
                while (repo2.Read())
                {
                   
                        listasalida.Add(new Entradaauto()
                        {
                            idEntradaAuto = repo2[0].ToString(),
                            Nombre = repo2[1].ToString(),
                            App = repo2[2].ToString(),
                            Apm = repo2[3].ToString(),                            
                            auto = repo2[4].ToString(),
                            marca = repo2[5].ToString(),
                            año = repo2[6].ToString(),
                            color =repo2[7].ToString(),
                            placas = repo2[8].ToString(),
                            estado = repo2[9].ToString(),
                            fecha = repo2[10].ToString(),
                            falla = repo2[11].ToString(),
                            extra = repo2[12].ToString()                            
                        });
                    
                }
                cnt1.Close();
                cnt1.Dispose();
            }
            return listasalida;
        }

        public List<cliente> obtenercliente(
       ref string msj)
        {
            List<cliente> listasalida = null;
            MySqlConnection cnt1 = null;

            cnt1 = objdal.AbrirConexion(ref msj);
            MySqlDataReader repo2 = null;
            repo2 = objdal.ConsultaDR("select * from cliente",
                cnt1, ref msj);
            if (repo2 != null)
            {
                listasalida = new List<cliente>();
                while (repo2.Read())
                {
                   
                        listasalida.Add(new cliente()
                        {
                            idcliente = repo2[0].ToString(),
                            nombre = repo2[1].ToString(),                           
                            app = repo2[2].ToString(),
                            apm = repo2[3].ToString(),                            
                        });
                    
                }
                cnt1.Close();
                cnt1.Dispose();
            }
            return listasalida;
        }

        public List<auto> obtenerauto(ref string msj)
        {
            List<auto> listasalida = null;
            MySqlConnection cnt1 = null;

            cnt1 = objdal.AbrirConexion(ref msj);
            MySqlDataReader repo2 = null;
            repo2 = objdal.ConsultaDR("SELECT  \r\n" +
                                      "    a.Id_Auto,\r\n" +
                                      "    a.Modelo,\r\n" +
                                      "    m.Marca,\r\n" +
                                      "    a.año,\r\n" +
                                      "    a.color,\r\n" +
                                      "    a.placas,\r\n" +
                                      "    a.estado\r\n" +
                                      "FROM automovil a\r\n" +
                                      "INNER JOIN marca m ON a.marca = m.Id_marca",
                                      cnt1, ref msj);

            if (repo2 != null)
            {
                listasalida = new List<auto>();
                while (repo2.Read())
                {
                    listasalida.Add(new auto()
                    {
                        idauto = repo2[0].ToString(),
                        modelo = repo2[1].ToString(),
                        marca = repo2[2].ToString(),
                        año = repo2[3].ToString(),
                        color = repo2[4].ToString(),
                        placas = repo2[5].ToString(),
                        estado = repo2[6].ToString(),
                    });
                }
                cnt1.Close();
                cnt1.Dispose();
            }
            return listasalida;
        }

    }
}

