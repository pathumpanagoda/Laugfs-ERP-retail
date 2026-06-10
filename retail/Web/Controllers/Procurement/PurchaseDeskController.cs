using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Procurement
{
    public class PurchaseDeskController : BaseController
    {
        // GET: PurchaseDesk
        public ActionResult Index()
        {
            return View("~/Views/Procurement/PurchaseDesk/Index.cshtml");
        }
    }
}