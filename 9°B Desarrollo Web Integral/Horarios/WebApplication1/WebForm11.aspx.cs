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
    public partial class WebForm11 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int asignacionID = 1;
            string asignacionIDStr = asignacionID.ToString();
            BLLHorarios obBL = new BLLHorarios(ConfigurationManager.ConnectionStrings["pagosobra2024"].ConnectionString);
            string msj = "";
            contrarecibo nuevorecibo = new contrarecibo
            {
                idcontrarecibo = asignacionID.ToString(),
                nombre = TextBox1.Text,
                direccion = TextBox2.Text,
                dueño = TextBox3.Text,
                extra = TextBox4.Text
            };

            obBL.insercontrarecibo(nuevorecibo, ref msj);

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            BLLHorarios obBL = new BLLHorarios(ConfigurationManager.ConnectionStrings["pagosobra2024"].ConnectionString);
            List<contrarecibo> auto = null;
            string m = "";
            auto = obBL.Obtenercontrarecibo(ref m);
            TextBox5.Text = m;
            if (auto != null)
            {
                GridView1.DataSource = auto;
                GridView1.DataBind();
            }
            else
            {
                GridView1.DataSource =null;
                GridView1.DataBind();
            }
        }
    }
}