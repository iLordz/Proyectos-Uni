using ClassBLLHorarios;
using ClassEntidadesHorarios;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1
{
    public partial class WebForm9 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            BLLHorarios obBL = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);
            string msj = "";
            Periodos nuevoperiodo = new Periodos
            {
                Nombre = TextBox1.Text,
                P_inicio = TextBox2.Text,
                P_fin = TextBox4.Text,
                Año = TextBox5.Text
            };

            obBL.InserPeriodos(nuevoperiodo, ref msj);

            TextBox3.Text = msj;
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            BLLHorarios obBL = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);
            List<Periodos> periodo = null;
            string mensaje = "";

            // Obtener los periodos y el mensaje
            periodo = obBL.ObtenerPeriodos(ref mensaje);

            // Mostrar el mensaje en el TextBox
            TextBox3.Text = mensaje;

            // Verificar si se obtuvo información
            if (periodo != null && periodo.Count > 0)
            {
                // Limpiar los ítems existentes en el DropDownList
                DropDownList1.Items.Clear();

                // Agregar nuevos ítems al DropDownList
                foreach (Periodos p in periodo)
                {
                    // Convertir las fechas al formato yyyy-MM-dd para el DropDownList
                    string fechaInicioFormateada = DateTime.Parse(p.P_inicio).ToString("yyyy-MM-dd");
                    string fechaFinFormateada = DateTime.Parse(p.P_fin).ToString("yyyy-MM-dd");

                    DropDownList1.Items.Add(new ListItem(
                        $"{p.Nombre} ({fechaInicioFormateada}, {fechaFinFormateada}, {p.Año})",
                        p.idPeriodo));
                }

                // Configurar el GridView con la lista de periodos
                GridView1.DataSource = periodo;
                GridView1.DataBind();
            }
            else
            {
                // Si no hay datos, limpiar el GridView
                GridView1.DataSource = null;
                GridView1.DataBind();
            }
        }



        protected void Button3_Click(object sender, EventArgs e)
        {
            string idPeriodo = DropDownList1.SelectedValue;

            string msj = "";
            BLLHorarios bll = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);

            List<Periodos> periodoEliminados = bll.EliminarPeriodos(idPeriodo, ref msj);

            if (!string.IsNullOrEmpty(msj))
            {
                TextBox3.Text = msj;
            }

        }
    }
}