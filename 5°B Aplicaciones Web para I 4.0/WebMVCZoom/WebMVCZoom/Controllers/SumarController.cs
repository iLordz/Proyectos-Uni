using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebMVCZoom.Controllers
{
    public class SumarController : Controller
    {
        // GET: Sumar
        public ActionResult Index()
        {
            return View();
        }

        //Version Post de la accion Index
        [HttpPost] //atributo que indica que la accion sea para un post
        public ActionResult Index(FormCollection form1)
        {
            int a, b, c;
            a = int.Parse( form1["txtnum1"]);
            b = int.Parse(form1["txtnum2"]);
            c = a + b;
            ViewBag.resultado = c;
            ViewBag.cadenita = "Algo desde el controlador a la vista";
            return View();
        }
    }
}