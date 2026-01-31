using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ClassBLHorario;
using System.Configuration;

namespace WebHorarios
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        ClassBLCuatri obj1 = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                obj1 = new ClassBLCuatri(
                    ConfigurationManager.ConnectionStrings["cnt2"].ConnectionString);
                Session["obj1"] = obj1;
            }
            else
            {
                obj1 = (ClassBLCuatri)Session["obj1"];
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string s = "";
            GridView1.DataSource 
        }
    }
}