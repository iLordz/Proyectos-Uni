using ClassBLLHorarios;
using ClassEntidadesHorarios;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        protected void Button1_Click1(object sender, EventArgs e)
        {
            int asignacionID = 1; 
            string asignacionIDStr = asignacionID.ToString();
            BLLHorarios obBL = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);
            string msj = "";

            horario nuevoHorario = new horario
            {

                dia = DropDownList2.SelectedValue,
                hrinicio = TextBox4.Text,
                hrfinal = TextBox5.Text,
                AsignacionID = asignacionID.ToString(),
                aula = DropDownList3.SelectedValue
               
                
            };

            // Llamar al método InserHorario
            obBL.InserHorario(nuevoHorario, ref msj);

            // Mostrar el mensaje en el TextBox3 (o en otro control si prefieres)
            TextBox6.Text = msj;
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            BLLHorarios obBL = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);
            List<horario> horario = null;
            string m = "";
            horario = obBL.Obtenerhorarios(ref m);
            TextBox6.Text = m;
            if (horario != null)
            {
                DropDownList4.Items.Clear();
                foreach (horario w in horario)
                {
                    DropDownList4.Items.Add(new ListItem($" {w.dia} ({w.hrinicio},{w.hrfinal}, {w.aula})", w.idhorario));
                }
                GridView1.DataSource = horario;
                GridView1.DataBind();
            }
            else
            {
                GridView1.DataSource = null;
                GridView1.DataBind();
            }
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            string idhorario = DropDownList4.SelectedValue;

            string msj = "";
            BLLHorarios bll = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);

            List<horario> edificiosEliminados = bll.EliminarHorarios(idhorario, ref msj);

            if (!string.IsNullOrEmpty(msj))
            {
                TextBox6.Text = msj;
            }
        }
    }
}