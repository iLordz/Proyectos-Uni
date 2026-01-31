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
    public partial class WebForm5 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            BLLHorarios obBL = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);
            string msj = "";
            Especialidades nuevaespecialidad = new Especialidades
            {
                Nombre = TextBox1.Text,
                Descripcion = TextBox2.Text,
                DivisionID = DropDownList1.SelectedValue
            };

            obBL.InserEspecialidades(nuevaespecialidad, ref msj);

            TextBox3.Text = msj;
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            BLLHorarios obBL = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);
            List<Especialidades> especialidad = null;
            string m = "";
            especialidad = obBL.ObtenerEspecialidades(ref m);
            TextBox3.Text = m;
            if (especialidad != null)
            {
                DropDownList2.Items.Clear();
                foreach (Especialidades w in especialidad)
                {
                    DropDownList2.Items.Add(new ListItem($" {w.Nombre} ({w.Descripcion}, {w.DivisionID})", w.idEspe));
                }
                GridView1.DataSource = especialidad;
                GridView1.DataBind();
            }
            else
            {
                GridView1.DataSource = null;
                GridView1.DataBind();
            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            string idEspe = DropDownList1.SelectedValue;

            string msj = "";
            BLLHorarios bll = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);

            List<Especialidades> especialidadesEliminadas = bll.EliminarEspecialidad(idEspe, ref msj);

            if (!string.IsNullOrEmpty(msj))
            {
                TextBox3.Text = msj;
            }

        }
    }
}