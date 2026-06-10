using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Auth;
using Web.Controllers.Foundation;

namespace Web.Controllers
{
    public class HomeController : BaseController
    {
        public ActionResult Index()
        {
            string clientName = ConfigurationManager.AppSettings["Client"];

            var messageDisplayStartDate = new DateTime(2020, 8, 25);
            var showExpireMessage = false;
            if (clientName.Equals("MITL") && DateTime.Now >= messageDisplayStartDate)
                showExpireMessage = true;

            ViewBag.ShowEExpireMessage = showExpireMessage;

            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}