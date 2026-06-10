using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Sales
{
    public class SalesDeskController : BaseController
    {
        // GET: SalesDesk
        public ActionResult Index()
        {
            return View("~/Views/Sales/SalesDesk/Index.cshtml");
        }
    }
}