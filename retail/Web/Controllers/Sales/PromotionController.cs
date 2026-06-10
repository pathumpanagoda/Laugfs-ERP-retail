using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Sales
{
    public class PromotionController : BaseController
    {
        // GET: Promotion
        public ActionResult Index()
        {
            return View("~/Views/Sales/Promotion/Index.cshtml");
        }

        public ActionResult New()
        {
            ViewBag.PageHeading = "New Sales Promotion";
            ViewBag.Id = 0;

            return View("~/Views/Sales/Promotion/PromotionForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit Sales Promotion";
            ViewBag.Id = id;

            return View("~/Views/Sales/Promotion/PromotionForm.cshtml");
        }
    }
}