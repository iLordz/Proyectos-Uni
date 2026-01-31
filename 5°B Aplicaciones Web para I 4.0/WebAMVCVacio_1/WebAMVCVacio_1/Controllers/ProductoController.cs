using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


using WebAMVCVacio_1.Models;

namespace WebAMVCVacio_1.Controllers
{
    public class ProductoController : Controller
    {
        // GET: Producto
        public ActionResult Index()
        {
            Producto nuevo = new Producto()
            {
                id = 14,
                nombre = "Chocorol",
                marca = "Marinela",
                Precio = 20.5f
            };

            return View(nuevo);
        }

        public JsonResult ObtenJson()
        {
            Producto nuevo = new Producto()
            {
                id = 14,
                nombre = "Chocorol",
                marca = "Marinela",
                Precio = 20.5f
            };
            return Json(nuevo, JsonRequestBehavior.AllowGet);
        }
        public ContentResult holaSinVista()
        {
            return Content("Hola mundo Sin Vista");
        }
    }
}