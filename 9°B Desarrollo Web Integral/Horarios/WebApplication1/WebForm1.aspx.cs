using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using ClassBLLHorarios;
using ClassEntidadesHorarios;
using System.Configuration;

namespace WebApplication1
{
    public partial class WebForm1 : System.Web.UI.Page
    {


        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void Button1_Click(object sender, EventArgs e)
        {

        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            BLLHorarios obBL
               = new BLLHorarios(
                  ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);
            TextBox1.Text = obBL.ProbarConexion();
        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            BLLHorarios obBL = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);
            List<horario> horario = null;
            string m = "";
            horario = obBL.ObtenerHorario(ref m);
            TextBox1.Text = m;
            if (horario != null)
            {
                DropDownList1.Items.Clear();
                foreach (horario w in horario)
                {
                    DropDownList1.Items.Add(new ListItem($"{w.grupo} - {w.asignatura} ({w.docente}, {w.dia}, {w.aula}, {w.periodo}, {w.hrinicio}, {w.hrfinal}, {w.especialidad})", w.idhorario));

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

        protected void Button7_Click(object sender, EventArgs e)
        {
            BLLHorarios obBL = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);
            List<horario> horario = null;
            string m = "";
            horario = obBL.Obtenerhorcarre(ref m);
            TextBox1.Text = m;
            if (horario != null)
            {
                DropDownList1.Items.Clear();
                foreach (horario w in horario)
                {
                    DropDownList1.Items.Add(new ListItem($" {w.asignatura}, {w.dia}, {w.aula}, {w.periodo}, {w.hrinicio}, {w.hrfinal})", w.idhorario));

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

        protected void Button18_Click(object sender, EventArgs e)
        {
            BLLHorarios obBL = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);
            List<horario> horario = null;
            string m = "";
            horario = obBL.Obtenergrupomateria(ref m);
            TextBox1.Text = m;
            if (horario != null)
            {
                DropDownList1.Items.Clear();
                foreach (horario w in horario)
                {
                    DropDownList1.Items.Add(new ListItem($" {w.grupo}, {w.materia}, {w.docente}, {w.periodo})", w.idhorario));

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

        protected void Button19_Click(object sender, EventArgs e)
        {
            BLLHorarios obBL = new BLLHorarios(ConfigurationManager.ConnectionStrings["horariosutp"].ConnectionString);
            List<horario> horario = null;
            string m = "";
            horario = obBL.Obtenerprofmater(ref m);
            TextBox1.Text = m;
            if (horario != null)
            {
                DropDownList1.Items.Clear();
                foreach (horario w in horario)
                {
                    DropDownList1.Items.Add(new ListItem($" {w.docente}, {w.materia}, {w.cuatri})", w.idhorario));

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

        protected void Button8_Click(object sender, EventArgs e)
        {
            Response.Redirect("WebForm2.aspx");
        }
        protected void Button9_Click(object sender, EventArgs e)
        {
            Response.Redirect("WebForm3.aspx");

        }
        protected void Button10_Click(object sender, EventArgs e)
        {
            Response.Redirect("WebForm4.aspx");

        }

        protected void Button12_Click(object sender, EventArgs e)
        {
            Response.Redirect("WebForm5.aspx");

        }

        protected void Button13_Click(object sender, EventArgs e)
        {
            Response.Redirect("WebForm6.aspx");

        }

        protected void Button14_Click(object sender, EventArgs e)
        {
            Response.Redirect("WebForm7.aspx");

        }

        protected void Button15_Click(object sender, EventArgs e)
        {
            Response.Redirect("WebForm8.aspx");

        }


        protected void Button16_Click(object sender, EventArgs e)
        {
            Response.Redirect("WebForm9.aspx");
        }

        protected void Button17_Click(object sender, EventArgs e)
        {
            Response.Redirect("WebForm10.aspx");

        }

  
    }
}