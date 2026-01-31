using ClassBLLTaller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Configuration;
using System.Web.UI.WebControls;
using ClassEntidades;
using MySql.Data.MySqlClient;

namespace WebApplication4
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BllTaller obBL = new BllTaller(ConfigurationManager.ConnectionStrings["taller2024"].ConnectionString);
                string mensaje = "";

                List<cliente> clientes = obBL.obtenercliente(ref mensaje);
                List<auto> autos = obBL.obtenerauto(ref mensaje);

                DropDownList2.Items.Clear();
                DropDownList3.Items.Clear();

                if (clientes != null && clientes.Count > 0)
                {
                    foreach (cliente w in clientes)
                    {
                        DropDownList2.Items.Add(new ListItem($"{w.nombre},{w.app},{w.apm}", w.idcliente));
                    }
                }
                else
                {
                    DropDownList2.Items.Add(new ListItem("No hay datos disponibles", ""));
                }

                if (autos != null && autos.Count > 0)
                {
                    foreach (auto w in autos)
                    {
                        DropDownList3.Items.Add(new ListItem($"{w.modelo},{w.marca},{w.año},{w.color},{w.placas},{w.estado}", w.idauto));
                    }
                }
                else
                {
                    DropDownList3.Items.Add(new ListItem("No hay datos disponibles", ""));
                }
            }

        }


        protected void Button1_Click(object sender, EventArgs e)
        {
            int asignacionID = 1;
            string asignacionIDStr = asignacionID.ToString();
            BllTaller obBL = new BllTaller(ConfigurationManager.ConnectionStrings["taller2024"].ConnectionString);
            string msj = "";

            Entradaauto nuevoMaterial = new Entradaauto
            {

                Nombre = DropDownList2.SelectedValue,
                auto = DropDownList3.SelectedValue,
                fecha = Calendar1.SelectedDate.ToString("yyyy-MM-dd"),
                falla = TextBox4.Text,
                extra = TextBox5.Text

            };

            obBL.Inserautol(nuevoMaterial, ref msj);

            TextBox5.Text = msj;
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            BllTaller obBL = new BllTaller(ConfigurationManager.ConnectionStrings["taller2024"].ConnectionString);
            List<Entradaauto> auto = null;
            string m = "";
            auto = obBL.obtenerobra(ref m);
            TextBox5.Text = m;
            if (auto != null)
            {              
                GridView1.DataSource = auto;
                GridView1.DataBind();
            }
            else
            {
                GridView1.DataSource = null;
                GridView1.DataBind();
            }
        }

        protected void TextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void Calendar1_SelectionChanged(object sender, EventArgs e) {

        }
    }
}