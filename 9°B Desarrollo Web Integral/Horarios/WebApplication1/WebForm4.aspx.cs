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
    public partial class WebForm4 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            BLLHorarios obBL = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);
            string msj = "";
            Aula nuevaAula = new Aula
            {
                Nombre = TextBox1.Text,
                Descripcion = TextBox2.Text,
                EdificioId = DropDownList1.SelectedValue
            };

            obBL.InserAula(nuevaAula, ref msj);

            TextBox3.Text = msj;
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            BLLHorarios obBL = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);
            List<Aula> aulas = null;
            string m = "";
            aulas = obBL.ObtenerAula(ref m);
            TextBox1.Text = m;
            if (aulas != null)
            {
                DropDownList1.Items.Clear();
                foreach (Aula w in aulas)
                {
                    TextBox1.Text = w.Nombre;
                    DropDownList1.Items.Add(new ListItem($"{w.EdificioId}"));
                    TextBox2.Text = w.Descripcion;
                    DropDownList2.Items.Add(new ListItem($" {w.Nombre} ({w.Descripcion}, {w.EdificioId})", w.idAula));
                }
                GridView1.DataSource = aulas;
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

            List<Aula> aulasEliminadas = bll.EliminarAula(idAula, ref msj);

            if (!string.IsNullOrEmpty(msj))
            {
                TextBox3.Text = msj;
            }

        }
    }
}