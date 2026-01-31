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
    public partial class WebForm10 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            BLLHorarios obBL = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);
            string msj = "";
            Docentes nuevodocente = new Docentes
            {
                Nombre = TextBox1.Text,
                APP = TextBox4.Text,
                APM = TextBox2.Text
            };

            obBL.InserDocentes(nuevodocente, ref msj);

            TextBox3.Text = msj;
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            BLLHorarios obBL = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);
            List<Docentes> docente = null;
            string m = "";
            docente = obBL.ObtenerDocentes(ref m);
            TextBox3.Text = m;
            if (docente != null)
            {
                DropDownList1.Items.Clear();
                foreach (Docentes w in docente)
                {
                    DropDownList1.Items.Add(new ListItem($" {w.Nombre} {w.APP}, {w.APM}", w.idDocente));
                }
                GridView1.DataSource = docente;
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
            string iddocente = DropDownList1.SelectedValue;

            string msj = "";
            BLLHorarios bll = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);

            List<Docentes> aulasEliminadas = bll.EliminarDocentes(iddocente, ref msj);

            if (!string.IsNullOrEmpty(msj))
            {
                TextBox3.Text = msj;
            }

        }
    }
}