using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace testplanning.Controllers
{
    public class AuthentificationController : Controller
    {
        //
        // GET: /Authentification/

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Login()
        {

            return View();
        }

        [HttpPost]
        public ActionResult Login(int id)
        {

            return View();
        }

    }
}
