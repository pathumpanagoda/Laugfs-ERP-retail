using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Sales
{
    public class LoadingBaysController : BaseController  
    {
        // GET: LoadingBays
        public ActionResult Index(int id)
        {
            ViewBag.CanCreate = IsPermissionAssigned("Loading Bays", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Loading Bays", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Loading Bays", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());
            ViewBag.LoadingPlanId = id;
            return View("~/Views/Sales/LoadingBays/Index.cshtml");
        }

        public ActionResult PrintPreview(int userId)
        {
            ViewBag.UserId = userId;

            return View("~/Views/Sales/LoadingBays/PrintPreview.cshtml");
        }
    }
}