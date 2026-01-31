using ClassEntidadesHorarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ClassBLLHorarios;
using System.Configuration;

namespace WebApplication1
{
    public partial class WebForm3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            BLLHorarios obBL = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);
            string msj = "";
            Edificios nuevoEdificio = new Edificios
            {
                Nombre = TextBox1.Text,
                Descripcion = TextBox2.Text,
                DivisionId = DropDownList1.SelectedValue
            };

            obBL.InserEdificio(nuevoEdificio, ref msj);

            TextBox3.Text = msj;
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            BLLHorarios obBL = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);
            List<Edificios> edificios = null;
            string m = "";
            edificios = obBL.ObtenerEdifico(ref m);
            TextBox3.Text = m;
            if (edificios != null)
            {
                DropDownList2.Items.Clear();
                foreach (Edificios w in edificios)
                {
                    TextBox1.Text = w.Nombre;
                    DropDownList1.Items.Add(new ListItem($"{w.DivisionId}"));
                    TextBox2.Text = w.Descripcion;
                    DropDownList2.Items.Add(new ListItem($" {w.Nombre} ({w.Descripcion}, {w.DivisionId})", w.idEdificio));
                }
                GridView1.DataSource = edificios;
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
            string idEdificio = DropDownList1.SelectedValue;

            string msj = "";
            BLLHorarios bll = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);

            List<Edificios> edificiosEliminados = bll.EliminarEdificio(idEdificio, ref msj);

            if (!string.IsNullOrEmpty(msj))
            {
                TextBox3.Text = msj;
            }

        }

    }
}