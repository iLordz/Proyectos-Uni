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
    public partial class WebForm12 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BLLHorarios obBL = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);
                string mensaje = "";

                List<grupo> grupos = obBL.ObtenerGrupos(ref mensaje);
                List<Asignaturas> asignaturas = obBL.ObtenerAsignatura(ref mensaje);
                List<Docentes> docentes = obBL.ObtenerDocentes(ref mensaje);


                if (grupos != null)
                {
                    DropDownList1.Items.Clear();
                    DropDownList2.Items.Clear();
                    DropDownList3.Items.Clear();


                    foreach (grupo w in grupos)
                    {
                        DropDownList1.Items.Add(new ListItem($"{w.nomGrupo}", w.idgrupo));
                    }
                    foreach (Asignaturas w in asignaturas)
                    {
                        DropDownList3.Items.Add(new ListItem($"{w.Nombre}", w.idAsig));
                    }
                    foreach (Docentes w in docentes)
                    {
                        DropDownList2.Items.Add(new ListItem($"{w.Nombre} {w.APP} {w.APM}", w.idDocente));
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
            BLLHorarios obBL = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);
            string msj = "";
            AsignacionCuatrimestral nuevaasig = new AsignacionCuatrimestral
            {
                GrupoID = DropDownList1.SelectedValue,
                DocenteID = DropDownList2.SelectedValue,
                AsignaturaID = DropDownList3.SelectedValue
            };

            obBL.inserasigcuatri(nuevaasig, ref msj);

        



        }


    }


}