using ClassDALSQL;
using ClassEntidades;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace ClassBll
{
    public class Bllconstructora
    {
        private string cad = "";
        private DalSQL objdal = null;
        public Bllconstructora(string cadconex)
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

        public void Insermaterial(Material nuevoperiod, ref string msj)
        {
            MySqlConnection cnt1 = null;

            try
            {
                cnt1 = objdal.AbrirConexion(ref msj);



                string query = "INSERT INTO material (NombreMat, Marca, Categoria, UnidadMedida) " +
                               "VALUES (@Nombre, @Marca, @Categoria, @unidadmedida)";

                MySqlCommand cmd = new MySqlCommand(query, cnt1);

                cmd.Parameters.AddWithValue("@Nombre", nuevoperiod.Nombre);
                cmd.Parameters.AddWithValue("@Marca", nuevoperiod.Marca);
                cmd.Parameters.AddWithValue("@Categoria", nuevoperiod.Categoria);
                cmd.Parameters.AddWithValue("@unidadmedida", nuevoperiod.unidadmedida);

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

        public void Inserobra(obramaterial nuevoperiod, ref string msj)
        {
            MySqlConnection cnt1 = null;

            try
            {
                cnt1 = objdal.AbrirConexion(ref msj);



                string query = " insert obramaterialproveedor (Recibio,Entrega,Cantidad,Fecha_entrega,material,proveedor,Obra) " +
                               " values (@Recibio, @Entrega, @Cantidad, @Fecha_entrega,@material, @proveedor, @Obra)";

                MySqlCommand cmd = new MySqlCommand(query, cnt1);

                cmd.Parameters.AddWithValue("@Recibio", nuevoperiod.recibido);
                cmd.Parameters.AddWithValue("@Entrega", nuevoperiod.entregado);
                cmd.Parameters.AddWithValue("@Cantidad", nuevoperiod.cantidad);
                cmd.Parameters.AddWithValue("@Fecha_entrega", nuevoperiod.fecha);
                cmd.Parameters.AddWithValue("@material", nuevoperiod.material);
                cmd.Parameters.AddWithValue("@proveedor", nuevoperiod.proveedor);
                cmd.Parameters.AddWithValue("@Obra", nuevoperiod.obra);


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

        public List<Material> ObtenerMaterial(
        ref string msj)
        {
            List<Material> listasalida = null;
            MySqlConnection cnt1 = null;

            cnt1 = objdal.AbrirConexion(ref msj);
            MySqlDataReader repo2 = null;
            repo2 = objdal.ConsultaDR("SELECT distinct\r\nm.Idmaterial,\r\n m.NombreMat,\r\n m.Marca,\r\n m.UnidadMedida, \r\n c.NomCategoria as categoriamaterial\r\nFROM material m\r\nINNER JOIN categoriamaterial c ON m.Categoria = c.idcategoria",
                cnt1, ref msj);
            if (repo2 != null)
            {
                listasalida = new List<Material>();
                while (repo2.Read())
                {
                    listasalida.Add(new Material()
                    {
                        idMaterial = repo2[0].ToString(),
                        Nombre = repo2[1].ToString(),
                        Marca = repo2[2].ToString(),
                        unidadmedida = repo2[3].ToString(),
                        Categoria = repo2[4].ToString(),

                    });
                }
                cnt1.Close();
                cnt1.Dispose();
            }
            return listasalida;
        }
        public List<obramaterial> obtenerobra(
       ref string msj)
        {
            List<obramaterial> listasalida = null;
            MySqlConnection cnt1 = null;

            cnt1 = objdal.AbrirConexion(ref msj);
            MySqlDataReader repo2 = null;
            repo2 = objdal.ConsultaDR("SELECT distinct\r\n o.id, \r\n o.Recibio,\r\n o.Entrega,\r\n o.Cantidad,\r\n o.Fecha_entrega, \r\n m.NombreMat as material,\r\n p.AgenteVentas as proveedormaterial,\r\n Ob.NombreObra as obra\r\n FROM obramaterialproveedor o\r\n INNER JOIN material m ON o.material = m.Idmaterial\r\n inner join proveedormaterial p on o.proveedor = p.idproveedor\r\n inner join obra ob on o.Obra = ob.idObra",
                cnt1, ref msj);
            if (repo2 != null)
            {
                listasalida = new List<obramaterial>();
                while (repo2.Read())
                {
                    listasalida = new List<obramaterial>();
                    while (repo2.Read())
                    {
                        listasalida.Add(new obramaterial()
                        {
                            idobra = repo2[0].ToString(),
                            recibido = repo2[1].ToString(),
                            entregado = repo2[2].ToString(),
                            cantidad = repo2[3].ToString(),
                            fecha = repo2[4].ToString(),
                            material = repo2[5].ToString(),
                            proveedor = repo2[6].ToString(),
                            obra = repo2[7].ToString(),
                        });
                    }
                }
                cnt1.Close();
                cnt1.Dispose();
            }
            return listasalida;
        }



        ///////////////////////////////////////////

        public List<obra> obtenerdatosobra(
       ref string msj)
        {
            List<obra> listasalida = null;
            MySqlConnection cnt1 = null;

            cnt1 = objdal.AbrirConexion(ref msj);
            MySqlDataReader repo2 = null;
            repo2 = objdal.ConsultaDR("select * from obra",
                cnt1, ref msj);
            if (repo2 != null)
            {
                listasalida = new List<obra>();
                while (repo2.Read())
                {
                    listasalida.Add(new obra()
                    {
                        id = repo2[0].ToString(),
                        Nombreobra = repo2[1].ToString(),
                        Nombrematerial = repo2[2].ToString(),
                        Unidadmedida = repo2[5].ToString(),
                        Proveedor = repo2[6].ToString()                                            
                    });
                }
                cnt1.Close();
                cnt1.Dispose();
            }
            return listasalida;
        }
    }

}
    



