using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using WebMVCDetalles.Models;
using ClassEntitiesInventario;

namespace WebMVCDetalles.Models
{
    public class GabineteController : Controller
    {
        ArregloGabinete losgabinetes = null;
        // GET: Gabinete
        public ActionResult Index()
        {
            losgabinetes = new ArregloGabinete();
            losgabinetes.ArregloGabinete(
                new Gabinete()
                {
                    idgabinete = 10,
                    modelo = "Cx10",
                    tipoforma = "Micro-Tower",
                    fmarca = 22
                });
            losgabinetes.ArregloGabinete(
                new Gabinete()
                {
                    idgabinete = 14,
                    modelo = "Cx10",
                    tipoforma = "Micro-Tower",
                    fmarca = 11
                });
            losgabinetes.ArregloGabinete(
                new Gabinete()
                {
                    idgabinete = 18,
                    modelo = "Cx10",
                    tipoforma = "Micro-Tower",
                    fmarca = 8
                });
            return Content("Gabinetes creados");
        }
        public ActionResult Mostrar()
        {
            if(Session["losgabinetes"] != null)
                losgabinetes = (ArregloGabinete)Session["losgabinetes"];
            Gabinete[] temp = null;
            temp = losgabinetes.ObtenerGabinetes();
            return View(temp);
        }
    }
}