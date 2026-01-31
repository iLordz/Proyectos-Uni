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
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Bllconstructora obBL = new Bllconstructora(ConfigurationManager.ConnectionStrings["constructora2024"].ConnectionString);
                string mensaje = "";

                List<Material> material = obBL.ObtenerMaterial(ref mensaje);
               


                if (material != null)
                {
                    DropDownList1.Items.Clear();
  


                    foreach (Material w in material)
                    {
                        DropDownList2.Items.Add(new ListItem($"{w.Categoria}", w.idMaterial));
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

            Material nuevoMaterial = new Material
            {

                Nombre = TextBox1.Text,
                Marca = TextBox2.Text,
                Categoria = DropDownList2.SelectedValue,
                unidadmedida = TextBox4.Text

            };

            obBL.Insermaterial(nuevoMaterial, ref msj);

            TextBox5.Text = msj;
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Bllconstructora obBL = new Bllconstructora(ConfigurationManager.ConnectionStrings["constructora2024"].ConnectionString);
            List<Material> material = null;
            string m = "";
            material = obBL.ObtenerMaterial(ref m);
            TextBox5.Text = m;
            if (material != null)
            {
                DropDownList1.Items.Clear();
                foreach (Material w in material)
                {
                    DropDownList1.Items.Add(new ListItem($" {w.Nombre} ({w.Marca},{w.Categoria}, {w.unidadmedida})", w.idMaterial));
                }
                GridView1.DataSource = material;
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
    }
}