using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ClassModeloPrueba;

namespace WebMVCDetalles2.Controllers
{
    public class ObraController : Controller
    {
        // GET: Obra
        public ActionResult Index()
        {
            objmodelo = new ColeccionObra();
            objmodelo.Inicializa();
            return Content("Ya se generó el modelo");
        }

        public ActionResult MuestraObras()
        {
            ActionResult salida;
            Obra[] arretemp = null;
            int total = 0;

            if(Session["objmodelo"]!=null)
            {
                objmodelo = (ColeccionObra)Session("objmodelo");
                arretemp = objmodelo.ObtenObras(ref total);
                ViewBag.total = total;
                salida = View(arretemp);
            }
            else
            {
                salida = Content("No hay datos para el modelo");
            }
            return salida;
        }
    }
}