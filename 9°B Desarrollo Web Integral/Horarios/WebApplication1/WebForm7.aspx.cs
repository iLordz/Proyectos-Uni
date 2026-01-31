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
    public partial class WebForm7 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            BLLHorarios obBL = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);
            string msj = "";
            Asignaturas nuevaAsignatura= new Asignaturas
            {
                Nombre = TextBox1.Text,
                Descripcion = TextBox2.Text,
                hrSemana = TextBox4.Text,
                cuatri = TextBox5.Text
               
            };

            obBL.InserAsignaturas(nuevaAsignatura, ref msj);

            TextBox3.Text = msj;
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            BLLHorarios obBL = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);
            List<Asignaturas> asignatura = null;
            string m = "";
            asignatura = obBL.ObtenerAsignatura(ref m);
            TextBox3.Text = m;
            if (asignatura != null)
            {
                DropDownList1.Items.Clear();
                foreach (Asignaturas w in asignatura)
                {
                    DropDownList1.Items.Add(new ListItem($" {w.Nombre} ({w.Descripcion}, {w.hrSemana})", w.idAsig));
                }
                GridView1.DataSource = asignatura;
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
            string idsignatura = DropDownList1.SelectedValue;

            string msj = "";
            BLLHorarios bll = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);

            List<Asignaturas> asignaturaEliminadas = bll.EliminarAsignatura(idsignatura, ref msj);

            if (!string.IsNullOrEmpty(msj))
            {
                TextBox3.Text = msj;
            }

        }
    }
}