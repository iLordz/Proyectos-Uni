using ClassBll;
using ClassEntidades;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;

namespace Constructora
{
    public partial class WebForm3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarObras();
            }
        }


        private void CargarObras()
        {
            Bllconstructora obBL = new Bllconstructora(ConfigurationManager.ConnectionStrings["constructora2024"].ConnectionString);
            string mensaje = "";

            List<obra> obras = obBL.obtenerdatosobra(ref mensaje);

            if (obras != null)
            {
                DropDownList1.Items.Clear();
                foreach (obra w in obras)
                {
                    DropDownList1.Items.Add(new ListItem($"{w.Nombreobra}", w.id));
                }
            }
            else
            {
                DropDownList1.Items.Add(new ListItem("No hay datos disponibles", ""));
            }
        }

        private void CargarDatos(int obraID)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["constructora2024"].ConnectionString;

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                string query = @"
SELECT
   ob.NombreObra,
   m.NombreMat,
   m.UnidadMedida,
   p.AgenteVentas,
   o.Recibio
FROM obramaterialproveedor o
inner JOIN material m ON o.material = m.Idmaterial
inner JOIN proveedormaterial p ON o.proveedor = p.idproveedor
inner JOIN obra ob ON o.Obra = ob.idObra

           ";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ObraID", obraID);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);


            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int obraID = int.Parse(DropDownList1.SelectedValue);
            CargarDatos(obraID);
        }

        protected void TextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
        }
    }
    
}