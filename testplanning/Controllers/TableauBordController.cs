using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using testplanning.Models;

namespace testplanning.Controllers
{
    public class TableauBordController : Controller
    {
        //
        // GET: /TableauBord/
        [CustomAuthorize("administrateur")]
        public ActionResult Index()
        {
            return View();
        }

    }
}
