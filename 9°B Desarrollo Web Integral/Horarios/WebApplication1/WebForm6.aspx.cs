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
    public partial class WebForm6 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            BLLHorarios obBL = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);
            string msj = "";
            Divisiones nuevaDivision = new Divisiones
            {
                Nombre = TextBox1.Text,
                Descripcion = TextBox2.Text,
            };

            obBL.InserDivisiones(nuevaDivision, ref msj);

            TextBox3.Text = msj;
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            BLLHorarios obBL = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);
            List<Divisiones> division = null;
            string m = "";
            division = obBL.ObtenerDivisiones(ref m);
            if (division != null)
            {
                TextBox3.Text = m;
                DropDownList1.Items.Clear();
                foreach (Divisiones w in division)
                {
                    DropDownList1.Items.Add(new ListItem($" {w.Nombre} ({w.Descripcion}", w.iddivi));
                }
                GridView1.DataSource = division;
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
            string idAula = DropDownList1.SelectedValue;

            string msj = "";
            BLLHorarios bll = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);

            List<Divisiones> divisionEliminadas = bll.EliminarDivisiones(idAula, ref msj);

            if (!string.IsNullOrEmpty(msj))
            {
                TextBox3.Text = msj;
            }

        }
    }
}