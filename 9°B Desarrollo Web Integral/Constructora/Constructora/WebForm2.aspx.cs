using ClassBll;
using ClassEntidades;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Constructora
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Bllconstructora obBL = new Bllconstructora(ConfigurationManager.ConnectionStrings["constructora2024"].ConnectionString);
                string mensaje = "";

                List<obramaterial> obra = obBL.obtenerobra(ref mensaje);
                List<Material> material = obBL.ObtenerMaterial(ref mensaje);

                if (obra != null)
                {
                    DropDownList4.Items.Clear();
                    DropDownList2.Items.Clear();
                    DropDownList3.Items.Clear();


                    foreach (obramaterial w in obra)
                    {
                        DropDownList2.Items.Add(new ListItem($"{w.proveedor}", w.idobra));
                        DropDownList3.Items.Add(new ListItem($"{w.obra}", w.idobra));
                    }
                    foreach (Material w in material)
                    {
                        DropDownList4.Items.Add(new ListItem($"{w.Nombre}", w.idMaterial));

                    }
                  
                }
                else
                {
                    DropDownList2.Items.Add(new ListItem("No hay datos disponibles", ""));
                }
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int asignacionID = 1;
            string asignacionIDStr = asignacionID.ToString();
            Bllconstructora obBL = new Bllconstructora(ConfigurationManager.ConnectionStrings["constructora2024"].ConnectionString);
            string msj = "";

            obramaterial nuevoObra = new obramaterial
            {

                recibido = TextBox1.Text,
                entregado = TextBox2.Text,
                cantidad = TextBox3.Text,
                fecha = TextBox4.Text,
                material = DropDownList4.SelectedValue,
                proveedor = DropDownList2.SelectedValue,
                obra = DropDownList3.SelectedValue,


            };

            obBL.Inserobra(nuevoObra, ref msj);

            TextBox5.Text = msj;
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Bllconstructora obBL = new Bllconstructora(ConfigurationManager.ConnectionStrings["constructora2024"].ConnectionString);
            List<obramaterial> obra = null;
            string m = "";
            obra = obBL.obtenerobra(ref m);
            TextBox5.Text = m;
            if (obra != null)
            {
                foreach (obramaterial w in obra)
                {
                }
                GridView1.DataSource = obra;
                GridView1.DataBind();
            }
            else
            {
                GridView1.DataSource = null;
                GridView1.DataBind();
            }
        }

        protected void TextBox5_TextChanged(object sender, EventArgs e)
        {

        }
    }
}