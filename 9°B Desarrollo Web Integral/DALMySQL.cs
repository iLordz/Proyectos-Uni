using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MySql.Data.MySqlClient;

namespace ClassDALMySQL
{
    public class DALMySQL
    {
        public string cadconex { get; set; }

        public DALMySQL( string cadenaCon) 
        { cadconex = cadenaCon; }

        //Método que devuelve una conexión con el 
        //servidor mySQL

        public MySqlConnection AbrirConexion(ref string mensaje)
        {
            MySqlConnection cn1 = new MySqlConnection();
            cn1.ConnectionString = cadconex;
            try
            {
                cn1.Open();
                mensaje = "Conexión Abierta, OK";
            }
            catch (Exception ex) 
            {
                cn1 = null;
                mensaje= "ERROR: " + ex.Message;
            }
            return cn1;
        }

        public Boolean ModificacionBD (string sentSQL,
            MySqlConnection cnab, ref string mensaje)
        {
            Boolean salida = false;
            if(cnab!=null)
            {
                MySqlCommand carrito = new MySqlCommand();
                carrito.CommandText = sentSQL;
                carrito.Connection = cnab;
                try
                {
                    carrito.ExecuteNonQuery();
                    mensaje = "Modificaciópn Correcta, OK";
                    salida = true;
                }
                catch   (Exception ex) 
                {
                    salida = false;
                    mensaje="Error: " + ex.Message;
                }
                cnab.Close();
                cnab.Dispose();
            }
            else
            {
                salida= false;
                mensaje = " No hay Conexión con la BD MySQL";
            }
            return salida;
        }


        public Boolean ModificacionBDSegura(string sentSQL, List<MySqlParameter> misparametros,
            MySqlConnection cnab, ref string msj)
        {
            Boolean salida = false;
            if (cnab != null)
            {
                MySqlCommand carrito = new MySqlCommand();
                carrito.CommandText = sentSQL;
                carrito.Connection = cnab;

                //se van a agregar los sqlparameters al carrito
                if (misparametros != null)
                {
                    foreach (MySqlParameter par in misparametros)
                    {
                        carrito.Parameters.Add(par);
                    }
                }

                try
                {
                    carrito.ExecuteNonQuery();
                    msj = "Modificacion Correcta";
                    salida = true;
                }
                catch (Exception e)
                {
                    salida = false;
                    msj = "Error" + e.Message;
                }
                cnab.Close();
                cnab.Dispose();

            }
            else
            {
                msj = "No hay conexion a la BD";
                salida = false;
            }
            return salida;
        }

        public MySqlDataReader ConsultaDR(string querySQL,
            MySqlConnection cnab, ref string mensaje)
        {
            MySqlDataReader repositorio = null;
            if (cnab != null)
            {
                MySqlCommand carrito = new MySqlCommand();
                carrito.CommandText = querySQL;
                carrito.Connection = cnab;
                try
                {
                    repositorio = carrito.ExecuteReader();
                    mensaje = "Consulta Correcta, OK";
                    
                }
                catch (Exception ex)
                {
                    repositorio = null;
                    mensaje = "Error: " + ex.Message;
                }                
            }
            else
            {
                repositorio = null;
                mensaje = " No hay Conexión con la BD MySQL";
            }
            return repositorio;

        }


        public DataSet ConsultaDS(string querysql,
            MySqlConnection cnab, ref string msj)
        {
            DataSet BDVirtual = null;
            MySqlCommand carrito = null;
            MySqlDataAdapter trailer = null;

            if (cnab != null)
            {
                carrito = new MySqlCommand();
                carrito.CommandText = querysql;
                carrito.Connection = cnab;
                trailer = new MySqlDataAdapter();
                BDVirtual = new DataSet();
                //subir el carrito al trailer
                trailer.SelectCommand = carrito;

                try
                {
                    trailer.Fill(BDVirtual);
                    msj = "La consulta en DS es correcta";
                }
                catch (Exception e)
                {
                    msj = "Error" + e.Message;
                    BDVirtual = null;
                }
                cnab.Close();
                cnab.Dispose();
            }
            else
            {
                msj += ",No hay conexion con la base de datos MySQL";
            }
            return BDVirtual;
        }


    }
}
