using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ClassDalSQL;
using ClassEntidadesHorarios;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Relational;

namespace ClassBLLHorarios
{
    public class BLLHorarios
    {
        private string cad = "";
        private DalSQL objdal = null;

        public BLLHorarios(string cadconex)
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

  


        public List<horario> ObtenerHorario(ref string msj)
        {
            List<horario> listasalida = null;
            MySqlConnection cnt1 = null;

            try
            {
                cnt1 = objdal.AbrirConexion(ref msj);
                string query = @"
            SELECT 
                g.NomGrupo AS grupos,
                a.NomAsignatura AS asignaturas,
                d.Nombre AS docentes,
                di.NomDia AS diasemana,
                au.NombAula AS aulas,
                pe.NombrePeriodo AS periodos,
                h.HrInicio AS hrinicio,
                h.HrFinal AS hrfinal,
                espe.NombreEsp AS especialidades
            FROM 
                asignacioncuatrimestral ac
            JOIN 
                grupos g ON ac.GrupoID = g.Idgrupo
            JOIN 
                asignaturas a ON ac.AsignaturaID = a.idasignatura
            JOIN 
                docentes d ON ac.DocenteID = d.idDocente
            JOIN 
                horario h ON ac.idAsignacion = h.AsignacionID
            JOIN 
                periodos pe ON g.PeriodoID = pe.idPeriodo 
            JOIN 
                aulas au ON h.AulaID = au.idAula 
            JOIN 
                diasemana di ON h.DiaID = di.iddia 
            JOIN 
                especialidades espe ON g.EspecialidadID = espe.idEspecialidad";

                MySqlDataReader repo2 = objdal.ConsultaDR(query, cnt1, ref msj);

                if (repo2 != null)
                {
                    listasalida = new List<horario>();
                    while (repo2.Read())
                    {
                        listasalida.Add(new horario()
                        {
                            grupo = repo2["grupos"].ToString(),
                            asignatura = repo2["asignaturas"].ToString(),
                            docente = repo2["docentes"].ToString(),
                            dia = repo2["diasemana"].ToString(),
                            aula = repo2["aulas"].ToString(),
                            periodo = repo2["periodos"].ToString(),
                            hrinicio = repo2["hrinicio"].ToString(),
                            hrfinal = repo2["hrfinal"].ToString(),
                            especialidad = repo2["especialidades"].ToString()
                        });
                    }
                    repo2.Close();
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
            return listasalida;
        }

        public List<horario> Obtenerhorcarre(ref string msj)
        {
            List<horario> listasalida = null;
            MySqlConnection cnt1 = null;

            try
            {
                cnt1 = objdal.AbrirConexion(ref msj);
                string query = @"
           SELECT 
    a.NomAsignatura AS asignaturas,
    di.NomDia AS diasemana,
    au.NombAula AS aulas,
    pe.NombrePeriodo AS periodos,
    h.HrInicio,
    h.HrFinal
FROM 
    asignacioncuatrimestral ac
JOIN 
    grupos g ON ac.GrupoID = g.Idgrupo
JOIN 
    asignaturas a ON ac.AsignaturaID = a.idasignatura
JOIN 
    docentes d ON ac.DocenteID = d.idDocente
JOIN 
    horario h ON ac.idAsignacion = h.AsignacionID
JOIN 
    periodos pe ON g.PeriodoID = pe.idPeriodo 
JOIN 
    aulas au ON h.AulaID = au.idAula 
JOIN 
    diasemana di ON h.DiaID = di.iddia ";

                MySqlDataReader repo2 = objdal.ConsultaDR(query, cnt1, ref msj);

                if (repo2 != null)
                {
                    listasalida = new List<horario>();
                    while (repo2.Read())
                    {
                        listasalida.Add(new horario()
                        {
                            asignatura = repo2["asignaturas"].ToString(),
                            dia = repo2["diasemana"].ToString(),
                            aula = repo2["aulas"].ToString(),
                            periodo = repo2["periodos"].ToString(),
                            hrinicio = repo2["hrinicio"].ToString(),
                            hrfinal = repo2["hrfinal"].ToString(),
                        });
                    }
                    repo2.Close();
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
            return listasalida;
        }
        public List<horario> Obtenergrupomateria(ref string msj)
        {
            List<horario> listasalida = null;
            MySqlConnection cnt1 = null;

            try
            {
                cnt1 = objdal.AbrirConexion(ref msj);
                string query = @"
          SELECT
    g.NomGrupo AS Grupo,
    a.NomAsignatura AS Materia,
    d.Nombre AS Docente,
    pe.NombrePeriodo AS Periodo
FROM
    asignacioncuatrimestral ac
JOIN
    grupos g ON ac.GrupoID = g.Idgrupo
JOIN
    asignaturas a ON ac.AsignaturaID = a.idasignatura
JOIN
    docentes d ON ac.DocenteID = d.idDocente
JOIN
    periodos pe ON g.PeriodoID = pe.idPeriodo ";

                MySqlDataReader repo2 = objdal.ConsultaDR(query, cnt1, ref msj);

                if (repo2 != null)
                {
                    listasalida = new List<horario>();
                    while (repo2.Read())
                    {
                        listasalida.Add(new horario()
                        {
                            grupo = repo2["grupo"].ToString(),
                            materia = repo2["materia"].ToString(),
                            docente= repo2["docente"].ToString(),
                            periodo = repo2["periodo"].ToString(),
                            
                        });
                    }
                    repo2.Close();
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
            return listasalida;
        }
        public List<horario> Obtenerprofmater(ref string msj)
        {
            List<horario> listasalida = null;
            MySqlConnection cnt1 = null;

            try
            {
                cnt1 = objdal.AbrirConexion(ref msj);
                string query = @"
            SELECT DISTINCT
                d.idDocente AS iddocente,
                d.Nombre AS docente,
                a.NomAsignatura AS materia,
                pe.NombrePeriodo AS cuatri
            FROM
                asignacioncuatrimestral ac
            JOIN
                docentes d ON ac.DocenteID = d.idDocente
            JOIN
                asignaturas a ON ac.AsignaturaID = a.idasignatura
            JOIN
                grupos g ON ac.GrupoID = g.Idgrupo
            JOIN
                periodos pe ON g.PeriodoID = pe.idPeriodo;";

                MySqlDataReader repo2 = objdal.ConsultaDR(query, cnt1, ref msj);

                if (repo2 != null)
                {
                    listasalida = new List<horario>();
                    while (repo2.Read())
                    {
                        listasalida.Add(new horario()
                        {
                            iddocente = repo2["iddocente"].ToString(),
                            docente = repo2["docente"].ToString(),
                            materia = repo2["materia"].ToString(),
                            cuatri = repo2["cuatri"].ToString(),
                        });
                    }
                    repo2.Close();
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
            return listasalida;
        }

        public void insercontrarecibo (contrarecibo nuevorecibo, ref string msj)
        {
            MySqlConnection conexion = null;

            try
            {
                conexion = objdal.AbrirConexion(ref msj);

                string query = "INSERT INTO contrarecibo (idcontrarecibo, Nombre, Direccion, Dueño, extra) " +
                               "VALUES (@idcontrarecibo, @Nombre, @Direccion, @Dueño, @extra)";
                MySqlCommand cmd = new MySqlCommand(query, conexion);

                cmd.Parameters.AddWithValue("@idcontrarecibo", nuevorecibo.idcontrarecibo);
                cmd.Parameters.AddWithValue("@Nombre", nuevorecibo.nombre);
                cmd.Parameters.AddWithValue("@Direccion", nuevorecibo.direccion);
                cmd.Parameters.AddWithValue("@Dueño", nuevorecibo.dueño);
                cmd.Parameters.AddWithValue("@extra", nuevorecibo.extra);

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
            catch (MySqlException ex)
            {
                msj = "Error SQL: " + ex.Message;
            }
            catch (Exception ex)
            {
                msj = "Error: " + ex.Message;
            }
            finally
            {
                if (conexion != null)
                {
                    conexion.Close();
                    conexion.Dispose();
                }
            }
        }

        public List<contrarecibo> Obtenercontrarecibo(ref string msj)
        {
            List<contrarecibo> listasalidas = null;
            MySqlConnection cnt1 = null;


            cnt1 = objdal.AbrirConexion(ref msj);
            MySqlDataReader repo2 = null;
            repo2 = objdal.ConsultaDR("SELECT\r\n\tcr.fecha,\r\n\to.NombreObra,\r\n    o.Direccion,\r\n    o.Dueño,\r\n    cr.extra\r\nfrom contrarecibo cr \r\ninner join obra o on cr.obra = o.idObra",
                cnt1, ref msj);

            if (repo2 != null)
            {
                listasalidas = new List<contrarecibo>();
                while (repo2.Read())
                {
                    listasalidas.Add(new contrarecibo()
                    {
                        idcontrarecibo = repo2[0].ToString(),
                        nombre = repo2[1].ToString(),
                        direccion = repo2[2].ToString(),
                        dueño = repo2[3].ToString(),
                        extra = repo2[4].ToString(),
                    });
                }

            }
            cnt1.Close();
            cnt1.Dispose();

            return listasalidas;
        }


        public void inserdetalle(detallecontrarecibo nuevorecibo, ref string msj)
        {
            MySqlConnection conexion = null;

            try
            {
                conexion = objdal.AbrirConexion(ref msj);

                string query = "INSERT INTO detallecontrarecibo (iddetallecontrar, contrarecibo, nota, total, pagada, Extra) " +
                               "VALUES (@iddetallecontrar, @contrarecibo, @nota, @total, @pagada, @Extra)";
                MySqlCommand cmd = new MySqlCommand(query, conexion);

                cmd.Parameters.AddWithValue("@iddetallecontrar", nuevorecibo.iddetallecontrar);
                cmd.Parameters.AddWithValue("@contrarecibo", nuevorecibo.contrarecibo);
                cmd.Parameters.AddWithValue("@nota", nuevorecibo.nota);
                cmd.Parameters.AddWithValue("@total", nuevorecibo.total);
                cmd.Parameters.AddWithValue("@pagada", nuevorecibo.pagada);
                cmd.Parameters.AddWithValue("@Extra", nuevorecibo.extra);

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
            catch (MySqlException ex)
            {
                msj = "Error SQL: " + ex.Message;
            }
            catch (Exception ex)
            {
                msj = "Error: " + ex.Message;
            }
            finally
            {
                if (conexion != null)
                {
                    conexion.Close();
                    conexion.Dispose();
                }
            }
        }

        public void InserHorario(horario nuevohorario, ref string msj)
        {
            MySqlConnection conexion = null;

            try
            {
                conexion = objdal.AbrirConexion(ref msj);

                string query = "INSERT INTO horario (DiaID, HrInicio, HrFinal, AsignacionID, AulaID) " +
                               "VALUES (@dia, @hrinicio, @hrfinal, @asignacionID, @aula)";
                MySqlCommand cmd = new MySqlCommand(query, conexion);

                cmd.Parameters.AddWithValue("@dia", nuevohorario.dia);
                cmd.Parameters.AddWithValue("@hrinicio", nuevohorario.hrinicio);
                cmd.Parameters.AddWithValue("@hrfinal", nuevohorario.hrfinal);
                cmd.Parameters.AddWithValue("@asignacionID", nuevohorario.AsignacionID);
                cmd.Parameters.AddWithValue("@aula", nuevohorario.aula);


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
            catch (MySqlException ex)
            {
                msj = "Error SQL: " + ex.Message;
            }
            catch (Exception ex)
            {
                msj = "Error: " + ex.Message;
            }
            finally
            {
                if (conexion != null)
                {
                    conexion.Close();
                    conexion.Dispose();
                }
            }
        }



        public void InserEdificio(Edificios nuevoEdificio, ref string msj)
        {
            MySqlConnection conexion = null;

            try
            {
                // Abrir la conexión
                conexion = objdal.AbrirConexion(ref msj);

                string query = "INSERT INTO edificios (NombreEdificio, DescripcionEdif, DivisionID) " +
                               "VALUES (@Nombre, @Descripcion, @DivisionId)";

                // Crear el comando SQL con la conexión y la consulta
                MySqlCommand cmd = new MySqlCommand(query, conexion);

                // Añadir parámetros para los valores del nuevo edificio
                cmd.Parameters.AddWithValue("@Nombre", nuevoEdificio.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", nuevoEdificio.Descripcion);
                cmd.Parameters.AddWithValue("@DivisionId", nuevoEdificio.DivisionId);

                // Ejecutar la consulta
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
                // Cerrar y liberar la conexión en el bloque finally
                if (conexion != null)
                {
                    conexion.Close();
                    conexion.Dispose();
                }
            }
        }            

        public void InserAula(Aula nuevaAula, ref string msj)
        {
            MySqlConnection cnt1 = null;

            try
            {
                cnt1 = objdal.AbrirConexion(ref msj);

                string query = "INSERT INTO aulas (NombAula, Descripcion, EdificioID) " +
                               "VALUES (@Nombre, @Descripcion, @EdificioId)";

                MySqlCommand cmd = new MySqlCommand(query, cnt1);

                cmd.Parameters.AddWithValue("@Nombre", nuevaAula.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", nuevaAula.Descripcion);
                cmd.Parameters.AddWithValue("@EdificioId", nuevaAula.EdificioId);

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

        public void InserAsignaturas(Asignaturas nuevaAsignatura, ref string msj)
        {
            MySqlConnection cnt1 = null;

            try
            {
                cnt1 = objdal.AbrirConexion(ref msj);

                string query = "INSERT INTO asignaturas (NomAsignatura, DescripcionAsig, HrsxSemana, Cuatrimestre) " +
                               "VALUES (@Nombre, @Descripcion, @hrsemana, @cuatri)";

                MySqlCommand cmd = new MySqlCommand(query, cnt1);

                cmd.Parameters.AddWithValue("@Nombre", nuevaAsignatura.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", nuevaAsignatura.Descripcion);
                cmd.Parameters.AddWithValue("@hrsemana", nuevaAsignatura.hrSemana);
                cmd.Parameters.AddWithValue("@cuatri", nuevaAsignatura.cuatri);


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

        public void InserEspecialidades(Especialidades nuevaEsp, ref string msj)
        {
            MySqlConnection cnt1 = null;

            try
            {
                cnt1 = objdal.AbrirConexion(ref msj);

                string query = "INSERT INTO especialidades (NombreEsp, DescripcionEsp, DivisionID) " +
                               "VALUES (@Nombre, @Descripcion, @EdificioId)";

                MySqlCommand cmd = new MySqlCommand(query, cnt1);

                cmd.Parameters.AddWithValue("@Nombre", nuevaEsp.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", nuevaEsp.Descripcion);
                cmd.Parameters.AddWithValue("@EdificioId", nuevaEsp.DivisionID);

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

        public void InserDivisiones(Divisiones nuevaDivi, ref string msj)
        {
            MySqlConnection cnt1 = null;

            try
            {
                cnt1 = objdal.AbrirConexion(ref msj);

                string query = "INSERT INTO divisiones (NombreDivision, DescripcionDiv) " +
                               "VALUES (@Nombre, @Descripcion)";

                MySqlCommand cmd = new MySqlCommand(query, cnt1);

                cmd.Parameters.AddWithValue("@Nombre", nuevaDivi.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", nuevaDivi.Descripcion);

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

        public void InserGrupos(grupo nuevogrupo, ref string msj)
        {
            MySqlConnection cnt1 = null;

            try
            {
                cnt1 = objdal.AbrirConexion(ref msj);

                string query = "INSERT INTO grupos (NomGrupo, Cuatrimestre, Turno, PeriodoID ,AulaID, TutorID, EspecialidadID) " +
                               "VALUES (@Nombre, @cuatri, @turno,@periodo, @Aula, @tutor, @especialidad)";

                MySqlCommand cmd = new MySqlCommand(query, cnt1);

                cmd.Parameters.AddWithValue("@Nombre", nuevogrupo.nomGrupo);
                cmd.Parameters.AddWithValue("@cuatri", nuevogrupo.cuatrimestre);
                cmd.Parameters.AddWithValue("@turno", nuevogrupo.turno);
                cmd.Parameters.AddWithValue("@periodo", nuevogrupo.periodo);
                cmd.Parameters.AddWithValue("@aula", nuevogrupo.aula);
                cmd.Parameters.AddWithValue("@tutor", nuevogrupo.tutor);
                cmd.Parameters.AddWithValue("@especialidad", nuevogrupo.especialidad);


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

        public void InserPeriodos(Periodos nuevoperiod, ref string msj)
        {
            MySqlConnection cnt1 = null;

            try
            {
                cnt1 = objdal.AbrirConexion(ref msj);

                string query = "INSERT INTO periodos (NombrePeriodo, P_inicio, P_Fin,Año) " +
                               "VALUES (@Nombre, @P_inicio, @P_fin, @Año)";

                MySqlCommand cmd = new MySqlCommand(query, cnt1);

                cmd.Parameters.AddWithValue("@Nombre", nuevoperiod.Nombre);
                cmd.Parameters.AddWithValue("@P_inicio", nuevoperiod.P_inicio);
                cmd.Parameters.AddWithValue("@P_fin", nuevoperiod.P_fin);
                cmd.Parameters.AddWithValue("@Año", nuevoperiod.Año);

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

        public void InserDocentes(Docentes nuevodocente, ref string msj)
        {
            MySqlConnection cnt1 = null;

            try
            {
                cnt1 = objdal.AbrirConexion(ref msj);

                string query = "INSERT INTO docentes (Nombre, A_Paterno, A_Materno) " +
                               "VALUES (@Nombre, @APP, @APM)";

                MySqlCommand cmd = new MySqlCommand(query, cnt1);

                cmd.Parameters.AddWithValue("@Nombre", nuevodocente.Nombre);
                cmd.Parameters.AddWithValue("@APP", nuevodocente.APP);
                cmd.Parameters.AddWithValue("@APM", nuevodocente.APM);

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

        public List<Edificios> ObtenerEdifico(
        ref string msj)
        {
            List<Edificios> listasalida = null;
            MySqlConnection cnt1 = null;

            cnt1 = objdal.AbrirConexion(ref msj);
            MySqlDataReader repo2 = null;
            repo2 = objdal.ConsultaDR("SELECT e.idEdificio, e.NombreEdificio, e.DescripcionEdif, d.NombreDivision\r\nFROM edificios e\r\nINNER JOIN divisiones d ON e.DivisionID = d.Id_Division\r\n",
                cnt1, ref msj);
            if (repo2 != null)
            {
                listasalida = new List<Edificios>();
                while (repo2.Read())
                {
                    listasalida.Add(new Edificios()
                    {
                        idEdificio = repo2[0].ToString(),
                        Nombre = repo2[1].ToString(),
                        Descripcion = repo2[2].ToString(),
                        DivisionId = repo2[3].ToString(),

                    });
                }
                cnt1.Close();
                cnt1.Dispose();
            }
            return listasalida;
        }
        public List<Aula> ObtenerAula(
        ref string msj)
        {
            List<Aula> listasalida = null;
            MySqlConnection cnt1 = null;

            cnt1 = objdal.AbrirConexion(ref msj);
            MySqlDataReader repo2 = null;
            repo2 = objdal.ConsultaDR("SELECT a.idAula, a.NombAula, a.Descripcion, e.NombreEdificio\r\nFROM aulas a\r\nINNER JOIN edificios e ON e.idEdificio = a.EdificioID;",
                cnt1, ref msj);
            if (repo2 != null)
            {
                listasalida = new List<Aula>();
                while (repo2.Read())
                {
                    listasalida.Add(new Aula()
                    {
                        idAula = repo2[0].ToString(),
                        Nombre = repo2[1].ToString(),
                        Descripcion = repo2[2].ToString(),
                        EdificioId = repo2[3].ToString(),

                    });
                }
                cnt1.Close();
                cnt1.Dispose();
            }
            return listasalida;
        }
        public List<Asignaturas> ObtenerAsignatura(
        ref string msj)
        {
            List<Asignaturas> listasalida = null;
            MySqlConnection cnt1 = null;

            cnt1 = objdal.AbrirConexion(ref msj);
            MySqlDataReader repo2 = null;
            repo2 = objdal.ConsultaDR("select * from asignaturas;",
                cnt1, ref msj);
            if (repo2 != null)
            {
                listasalida = new List<Asignaturas>();
                while (repo2.Read())
                {
                    listasalida.Add(new Asignaturas()
                    {
                        idAsig = repo2[0].ToString(),
                        Nombre = repo2[1].ToString(),
                        Descripcion = repo2[2].ToString(),
                        hrSemana = repo2[3].ToString(),
                        cuatri = repo2[4].ToString(),

                    });
                }
                cnt1.Close();
                cnt1.Dispose();
            }
            return listasalida;
        }
        public List<Especialidades> ObtenerEspecialidades(
        ref string msj)
        {
            List<Especialidades> listasalida = null;
            MySqlConnection cnt1 = null;

            cnt1 = objdal.AbrirConexion(ref msj);
            MySqlDataReader repo2 = null;
            repo2 = objdal.ConsultaDR("SELECT e.idEspecialidad, e.NombreEsp, e.DescripcionEsp, d.NombreDivision\r\nFROM especialidades e\r\nINNER JOIN divisiones d ON e.DivisionID = d.Id_Division;",
                cnt1, ref msj);
            if (repo2 != null)
            {
                listasalida = new List<Especialidades>();
                while (repo2.Read())
                {
                    listasalida.Add(new Especialidades()
                    {
                        idEspe = repo2[0].ToString(),
                        Nombre = repo2[1].ToString(),
                        Descripcion = repo2[2].ToString(),
                        DivisionID = repo2[3].ToString(),

                    });
                }
                cnt1.Close();
                cnt1.Dispose();
            }
            return listasalida;
        }
        public List<Divisiones> ObtenerDivisiones(
        ref string msj)
        {
            List<Divisiones> listasalida = null;
            MySqlConnection cnt1 = null;

            cnt1 = objdal.AbrirConexion(ref msj);
            MySqlDataReader repo2 = null;
            repo2 = objdal.ConsultaDR("select * from divisiones;",
                cnt1, ref msj);
            if (repo2 != null)
            {
                listasalida = new List<Divisiones>();
                while (repo2.Read())
                {
                    listasalida.Add(new Divisiones()
                    {
                        iddivi = repo2[0].ToString(),
                        Nombre = repo2[1].ToString(),
                        Descripcion = repo2[2].ToString()

                    });
                }
                cnt1.Close();
                cnt1.Dispose();
            }
            return listasalida;
        }
        public List<grupo> ObtenerGrupos(
            ref string msj)
        {
            List<grupo> listasalida = null;
            MySqlConnection cnt1 = null;

            cnt1 = objdal.AbrirConexion(ref msj);
            MySqlDataReader repo2 = null;
            repo2 = objdal.ConsultaDR("SELECT g.Idgrupo, g.NomGrupo, g.Cuatrimestre, g.Turno,p.NombrePeriodo, a.NombAula, t.Nombre, t.A_Paterno, e.NombreEsp\r\nFROM grupos g\r\nINNER JOIN periodos p ON g.PeriodoID = p.idPeriodo\r\nINNER JOIN aulas a ON g.AulaID = a.idAula\r\nINNER JOIN docentes t ON g.TutorID = t.idDocente\r\nINNER JOIN especialidades e ON g.EspecialidadID = e.idEspecialidad",
                cnt1, ref msj);
            if (repo2 != null)
            {
                listasalida = new List<grupo>();
                while (repo2.Read())
                {
                    listasalida.Add(new grupo()
                    {
                        idgrupo = repo2[0].ToString(),
                        nomGrupo = repo2[1].ToString(),
                        cuatrimestre = repo2[2].ToString(),
                        turno = repo2[3].ToString(),
                        periodo = repo2[4].ToString(),
                        aula = repo2[5].ToString(),
                        tutor = repo2[6].ToString(),
                        especialidad = repo2[7].ToString(),
                        

                    });
                }
                cnt1.Close();
                cnt1.Dispose();
            }
            return listasalida;
        }
        
        
        public List<Docentes> ObtenerDocentes(
        ref string msj)
        {
            List<Docentes> listasalida = null;
            MySqlConnection cnt1 = null;

            cnt1 = objdal.AbrirConexion(ref msj);
            MySqlDataReader repo2 = null;
            repo2 = objdal.ConsultaDR("select * from docentes;",
                cnt1, ref msj);
            if (repo2 != null)
            {
                listasalida = new List<Docentes>();
                while (repo2.Read())
                {
                    listasalida.Add(new Docentes()
                    {
                        idDocente = repo2[0].ToString(),
                        Nombre = repo2[1].ToString(),
                        APP = repo2[2].ToString(),
                        APM = repo2[3].ToString(),

                    });
                }
                cnt1.Close();
                cnt1.Dispose();
            }
            return listasalida;
        }
        public List<horario> Obtenerhorarios(
        ref string msj)
        {
            List<horario> listasalida = null;
            MySqlConnection cnt1 = null;

            cnt1 = objdal.AbrirConexion(ref msj);
            MySqlDataReader repo2 = null;
            repo2 = objdal.ConsultaDR("SELECT h.idHorario, d.NomDia, h.HrInicio, h.HrFinal, a.NombAula\r\nFROM horario h\r\nINNER JOIN diasemana d ON h.DiaID = d.iddia\r\nINNER JOIN aulas a on h.AulaID = a.idAula;",
                cnt1, ref msj);
            if (repo2 != null)
            {
                listasalida = new List<horario>();
                while (repo2.Read())
                {
                    listasalida.Add(new horario()
                    {
                        idhorario = repo2[0].ToString(),
                        dia = repo2[1].ToString(),
                        hrinicio = repo2[2].ToString(),
                        hrfinal = repo2[3].ToString(),
                        aula = repo2[4].ToString(),

                    });
                }
                cnt1.Close();
                cnt1.Dispose();
            }
            return listasalida;
        }

        public List<Edificios> EliminarEdificio(string idEdificio, ref string msj)
        {
            List<Edificios> listasalida = null;
            MySqlConnection cnt1 = null;

            try
            {
                cnt1 = objdal.AbrirConexion(ref msj);

                // Preparar el comando SQL para eliminar el edificio
                string query = "DELETE FROM edificios WHERE idEdificio = @IdEdificio";
                MySqlCommand cmd = new MySqlCommand(query, cnt1);
                cmd.Parameters.AddWithValue("@IdEdificio", idEdificio);

                // Ejecutar el comando
                int rowsAffected = cmd.ExecuteNonQuery();

                // Verificar si se eliminó correctamente
                if (rowsAffected > 0)
                {
                    msj = "Edificio eliminado correctamente.";
                }
                else
                {
                    msj = "No se encontró ningún edificio con el ID proporcionado.";
                }
            }
            catch (Exception ex)
            {
                msj = "Error al eliminar el edificio: " + ex.Message;
            }
            finally
            {
                if (cnt1 != null)
                {
                    cnt1.Close();
                    cnt1.Dispose();
                }
            }

            return listasalida; 
        }
        public List<Aula> EliminarAula(string idAula, ref string msj)
        {
            List<Aula> listasalida = null;
            MySqlConnection cnt1 = null;

            try
            {
                cnt1 = objdal.AbrirConexion(ref msj);

               
                string query = "DELETE FROM aulas WHERE idAula = @IdAula";
                MySqlCommand cmd = new MySqlCommand(query, cnt1);
                cmd.Parameters.AddWithValue("@IdAula", idAula);

                // Ejecutar el comando
                int rowsAffected = cmd.ExecuteNonQuery();

                // Verificar si se eliminó correctamente
                if (rowsAffected > 0)
                {
                    msj = "Aula eliminado correctamente.";
                }
                else
                {
                    msj = "No se encontró ningún Aula con el ID proporcionado.";
                }
            }
            catch (Exception ex)
            {
                msj = "Error al eliminar el Alula: " + ex.Message;
            }
            finally
            {
                if (cnt1 != null)
                {
                    cnt1.Close();
                    cnt1.Dispose();
                }
            }

            return listasalida; 
        }

        public List<Asignaturas> EliminarAsignatura(string idasignatura, ref string msj)
        {
            List<Asignaturas> listasalida = null;
            MySqlConnection cnt1 = null;

            try
            {
                cnt1 = objdal.AbrirConexion(ref msj);

                // Preparar el comando SQL para eliminar el edificio
                string query = "DELETE FROM asignaturas WHERE idasignatura = @Idasignatura";
                MySqlCommand cmd = new MySqlCommand(query, cnt1);
                cmd.Parameters.AddWithValue("@Idasignatura", idasignatura);

                // Ejecutar el comando
                int rowsAffected = cmd.ExecuteNonQuery();

                // Verificar si se eliminó correctamente
                if (rowsAffected > 0)
                {
                    msj = "Asignatura eliminado correctamente.";
                }
                else
                {
                    msj = "No se encontró ningún Asignatura con el ID proporcionado.";
                }
            }
            catch (Exception ex)
            {
                msj = "Error al eliminar el Asignatura: " + ex.Message;
            }
            finally
            {
                if (cnt1 != null)
                {
                    cnt1.Close();
                    cnt1.Dispose();
                }
            }

            return listasalida; // Aquí deberías devolver alguna información si fuera necesaria
        }

        public List<Especialidades> EliminarEspecialidad(string idEspecialidad, ref string msj)
        {
            List<Especialidades> listasalida = new List<Especialidades>();
            MySqlConnection cnt1 = null;

            try
            {
                cnt1 = objdal.AbrirConexion(ref msj);



                string query = "DELETE FROM especialidades WHERE idEspecialidad = @IdEspecialidad";
                MySqlCommand cmd = new MySqlCommand(query, cnt1);
                cmd.Parameters.AddWithValue("@IdEspecialidad", idEspecialidad);

                // Ejecutar el comando
                int rowsAffected = cmd.ExecuteNonQuery();

                // Verificar si se eliminó correctamente
                if (rowsAffected > 0)
                {
                    msj = "Especialidad eliminada correctamente.";
                }
                else
                {
                    msj = "No se encontró ninguna especialidad con el ID proporcionado.";
                }
            }
            catch (Exception ex)
            {
                msj = "Error al eliminar la especialidad: " + ex.Message;
            }
            finally
            {
                if (cnt1 != null)
                {
                    cnt1.Close();
                    cnt1.Dispose();
                }
            }

            return listasalida;
        }

        public List<Divisiones> EliminarDivisiones(string idDivision, ref string msj)
        {
            List<Divisiones> listasalida = null;
            MySqlConnection cnt1 = null;

            try
            {
                cnt1 = objdal.AbrirConexion(ref msj);

                // Preparar el comando SQL para eliminar el edificio
                string query = "DELETE FROM divisiones WHERE Id_Division = @id_Division";
                MySqlCommand cmd = new MySqlCommand(query, cnt1);
                cmd.Parameters.AddWithValue("@Id_Division", idDivision);

                // Ejecutar el comando
                int rowsAffected = cmd.ExecuteNonQuery();

                // Verificar si se eliminó correctamente
                if (rowsAffected > 0)
                {
                    msj = "Division eliminado correctamente.";
                }
                else
                {
                    msj = "No se encontró ningúna Division con el ID proporcionado.";
                }
            }
            catch (Exception ex)
            {
                msj = "Error al eliminar la Division: " + ex.Message;
            }
            finally
            {
                if (cnt1 != null)
                {
                    cnt1.Close();
                    cnt1.Dispose();
                }
            }

            return listasalida; // Aquí deberías devolver alguna información si fuera necesaria
        }

        public List<grupo> EliminarGrupos(string Idgrupo, ref string msj)
        {
            List<grupo> listasalida = new List<grupo>(); 
            MySqlConnection cnt1 = null;

            try
            {
                // Abrir la conexión
                cnt1 = objdal.AbrirConexion(ref msj);

                // Preparar el comando SQL para eliminar el grupo
                string query = "DELETE FROM grupos WHERE Idgrupo = @idgrupo";
                MySqlCommand cmd = new MySqlCommand(query, cnt1);
                cmd.Parameters.AddWithValue("@idgrupo", Idgrupo);

                // Ejecutar el comando
                int rowsAffected = cmd.ExecuteNonQuery();

                // Verificar si se eliminó correctamente
                if (rowsAffected > 0)
                {
                    msj = "Grupo eliminado correctamente.";
                }
                else
                {
                    msj = "No se encontró ningún grupo con el ID proporcionado.";
                }
            }
            catch (Exception ex)
            {
                msj = "Error al eliminar el grupo: " + ex.Message;
            }
            finally
            {
                if (cnt1 != null)
                {
                    cnt1.Close();
                    cnt1.Dispose();
                }
            }

            return listasalida;
        }

        public List<Periodos> EliminarPeriodos(string idPeriodo, ref string msj)
        {
            List<Periodos> listasalida = null;
            MySqlConnection cnt1 = null;

            try
            {
                cnt1 = objdal.AbrirConexion(ref msj);

                // Preparar el comando SQL para eliminar el edificio
                string query = "DELETE FROM periodos WHERE idPeriodo = @IdPeriodo";
                MySqlCommand cmd = new MySqlCommand(query, cnt1);
                cmd.Parameters.AddWithValue("@IdPeriodo", idPeriodo);

                // Ejecutar el comando
                int rowsAffected = cmd.ExecuteNonQuery();

                // Verificar si se eliminó correctamente
                if (rowsAffected > 0)
                {
                    msj = "Edificio eliminado correctamente.";
                }
                else
                {
                    msj = "No se encontró ningún edificio con el ID proporcionado.";
                }
            }
            catch (Exception ex)
            {
                msj = "Error al eliminar el edificio: " + ex.Message;
            }
            finally
            {
                if (cnt1 != null)
                {
                    cnt1.Close();
                    cnt1.Dispose();
                }
            }

            return listasalida; // Aquí deberías devolver alguna información si fuera necesaria
        }

        public List<Docentes> EliminarDocentes(string idDocente, ref string msj)
        {
            List<Docentes> listasalida = null;
            MySqlConnection cnt1 = null;

            try
            {
                cnt1 = objdal.AbrirConexion(ref msj);

                // Preparar el comando SQL para eliminar el edificio
                string query = "DELETE FROM docentes WHERE idDocente = @IdDocente";
                MySqlCommand cmd = new MySqlCommand(query, cnt1);
                cmd.Parameters.AddWithValue("@IdDocente", idDocente);

                // Ejecutar el comando
                int rowsAffected = cmd.ExecuteNonQuery();

                // Verificar si se eliminó correctamente
                if (rowsAffected > 0)
                {
                    msj = "Edificio eliminado correctamente.";
                }
                else
                {
                    msj = "No se encontró ningún edificio con el ID proporcionado.";
                }
            }
            catch (Exception ex)
            {
                msj = "Error al eliminar el edificio: " + ex.Message;
            }
            finally
            {
                if (cnt1 != null)
                {
                    cnt1.Close();
                    cnt1.Dispose();
                }
            }

            return listasalida; 
        }

        public List<horario> EliminarHorarios(string idhorario, ref string msj)
        {
            List<horario> listasalida = null;
            MySqlConnection cnt1 = null;

            try
            {
                cnt1 = objdal.AbrirConexion(ref msj);

                // Preparar el comando SQL para eliminar el edificio
                string query = "DELETE FROM horario WHERE idHorario = @Idhorario";
                MySqlCommand cmd = new MySqlCommand(query, cnt1);
                cmd.Parameters.AddWithValue("@Idhorario", idhorario);

                // Ejecutar el comando
                int rowsAffected = cmd.ExecuteNonQuery();

                // Verificar si se eliminó correctamente
                if (rowsAffected > 0)
                {
                    msj = "Edificio eliminado correctamente.";
                }
                else
                {
                    msj = "No se encontró ningún edificio con el ID proporcionado.";
                }
            }
            catch (Exception ex)
            {
                msj = "Error al eliminar el edificio: " + ex.Message;
            }
            finally
            {
                if (cnt1 != null)
                {
                    cnt1.Close();
                    cnt1.Dispose();
                }
            }

            return listasalida;
        }

        public void ModificarEdificio(Edificios edificio, ref string msj)
        {
            MySqlConnection conexion = null; // Declaración de la conexión
            try
            {
                conexion = objdal.AbrirConexion(ref msj); // Abrir conexión y asignarla

                string query = "UPDATE edificios SET DescripcionEdif = @Descripcion, DivisionID = @DivisionId WHERE NombreEdificio = @Nombre";

                using (MySqlCommand cmd = new MySqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@Descripcion", edificio.Descripcion);
                    cmd.Parameters.AddWithValue("@DivisionId", edificio.DivisionId); 
                    cmd.Parameters.AddWithValue("@Nombre", edificio.Nombre); 

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        msj = "Edificio actualizado correctamente.";
                    }
                    else
                    {
                        msj = "No se encontró el edificio para actualizar.";
                    }
                }
            }
            catch (Exception ex)
            {
                msj = "Error al actualizar el edificio: " + ex.Message;
            }
            finally
            {
                if (conexion != null && conexion.State == System.Data.ConnectionState.Open)
                {
                }
            }
        }
    }

}


