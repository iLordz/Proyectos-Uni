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
    public partial class WebForm8 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            BLLHorarios obBL = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);
            string msj = "";
            grupo nuevogrupo = new grupo
            {
                nomGrupo = DropDownList7.SelectedValue,
                cuatrimestre = TextBox4.Text,
                turno = DropDownList1.SelectedValue,
                periodo = DropDownList3.SelectedValue,
                aula = DropDownList4.SelectedValue,
                tutor = DropDownList5.SelectedValue,
                especialidad = DropDownList2.SelectedValue
            };

            obBL.InserGrupos(nuevogrupo, ref msj);

            TextBox3.Text = msj;
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            BLLHorarios obBL = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);
            List<grupo> grupos = null;
            string m = "";
            grupos = obBL.ObtenerGrupos(ref m);
            TextBox3.Text = m;
            if (grupos != null)
            {
                DropDownList6.Items.Clear();
                foreach (grupo w in grupos)
                {
                    DropDownList6.Items.Add(new ListItem($"{w.nomGrupo} ({w.cuatrimestre}, {w.turno},{w.periodo}, {w.aula},{w.tutor}, {w.especialidad})", w.idgrupo));
                }
                GridView1.DataSource = grupos;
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
            string idGrupo = DropDownList6.SelectedValue;

            string msj = "";
            BLLHorarios bll = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);

            List<grupo> GrupposEliminados = bll.EliminarGrupos(idGrupo, ref msj);

            if (!string.IsNullOrEmpty(msj))
            {
                TextBox3.Text = msj;
            }

        }
    }
}