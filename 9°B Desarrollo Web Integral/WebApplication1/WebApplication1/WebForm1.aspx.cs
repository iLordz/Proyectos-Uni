using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using ClassBLLObra;
using ClassDALSQL;
using ClassEntidades;

namespace WebApplication1
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BLL obBL = new BLL(ConfigurationManager.ConnectionStrings["pagosobra2024"].ConnectionString);
                string mensaje = "";

                List<obra> obras = obBL.obtenerobra(ref mensaje);
                if (obras != null && obras.Count > 0)
                {
                    foreach (obra w in obras)
                    {
                        DropDownList1.Items.Add(new ListItem($"{w.nombreObra}", w.idObra));
                    }
                }
                else
                {
                    DropDownList1.Items.Add(new ListItem("No hay datos disponibles", ""));
                }

                //List<nota> recibo = obBL.obtenerrecibo(ref mensaje);
                //if (recibo != null && recibo.Count > 0)
                //{
                //    foreach (nota w in recibo)
                //    {
                //        DropDownList2.Items.Add(new ListItem($"{w.nombreobra}", w.idnotacompra));
                //        DropDownList3.Items.Add(new ListItem($"{w.numeronota}", w.idnotacompra));
                //        DropDownList4.Items.Add(new ListItem($"{w.total}", w.idnotacompra));
                //    }
                //}
                //else
                //{
                //    DropDownList2.Items.Add(new ListItem("No hay datos disponibles", ""));
                //}

            }

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int asignacionID = 1;
            string asignacionIDStr = asignacionID.ToString();
            BLL obBL = new BLL(ConfigurationManager.ConnectionStrings["pagosobra2024"].ConnectionString);
            string msj = "";

            contrarecibo nuevoMaterial = new contrarecibo
            {

                fecha = Calendar1.SelectedDate.ToString("yyyy-MM-dd"),
                obra = DropDownList1.Text,
                extra = TextBox1.Text

            };

            obBL.insertarobra(nuevoMaterial, ref msj);

            TextBox2.Text = msj;
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            BLL obBL = new BLL(ConfigurationManager.ConnectionStrings["pagosobra2024"].ConnectionString);
            List<obra> auto = null;
            string m = "";
            auto = obBL.obtenerobras(ref m);
            TextBox2.Text = m;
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

        //protected void Button3_Click(object sender, EventArgs e)
        //{
        //    int asignacionID = 1;
        //    string asignacionIDStr = asignacionID.ToString();
        //    BLL obBL = new BLL(ConfigurationManager.ConnectionStrings["pagosobra2024"].ConnectionString);
        //    string msj = "";

        //    detallecontra nuevodetalle = new detallecontra
        //    {
        //        obra = DropDownList2.Text,
        //        nota = DropDownList3.Text,
        //        total = DropDownList4.Text,
        //        pagada = TextBox4.Text,
        //        extra = TextBox5.Text,
        //    };

        //    obBL.insertarcontrarecibo(nuevodetalle, ref msj);

        //    TextBox3.Text = msj;
        //}

        //protected void Button4_Click(object sender, EventArgs e)
        //{
        //    BLL obBL = new BLL(ConfigurationManager.ConnectionStrings["pagosobra2024"].ConnectionString);
        //    List<nota> auto = null;
        //    string m = "";
        //    auto = obBL.obtenerrecibo(ref m);
        //    TextBox3.Text = m;
        //    if (auto != null)
        //    {
        //        GridView2.DataSource = auto;
        //        GridView2.DataBind();
        //    }
        //    else
        //    {
        //        GridView2.DataSource = null;
        //        GridView2.DataBind();
        //    }
        //}
    }
}