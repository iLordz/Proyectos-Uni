using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebAMVCVacio_1.Controllers
{
    public class HolaController : Controller
    {
        // GET: Hola
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult OtraAcccion()
        {
            return View();
        }
    }
}