using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using ClassEntitiesInventario;
using ClassBLLInventario;
using System.Configuration;

namespace WebInventarioCapas
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        MarcaBL objBL1 = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            if(IsPostBack)
            {
                objBL1 = new MarcaBL
                    (ConfigurationManager.ConnectionStrings["con1"].ConnectionString);
                Session["objBL"] = objBL1;
            }
            else
            {
                objBL1 = Session["objBL1"];
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string ms = "";
            Marca nuevo = new Marca();
            nuevo.marca = txtMarca.Text;
            nuevo.idcomponente = 
                int.Parse(DropComponente.SelectedValue);
            nuevo.extra = txtExtra.Text;
        }
    }
}