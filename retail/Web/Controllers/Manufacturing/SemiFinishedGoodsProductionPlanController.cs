using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Manufacturing
{
    public class SemiFinishedGoodsProductionPlanController : BaseController 
    {
        public ActionResult Index()
        {
            return View("~/Views/Manufacturing/SemiFinishedGoodsProductionPlan/Index.cshtml");
        }
    }
}