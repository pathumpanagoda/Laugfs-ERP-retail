using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Auth;
using Web.Controllers.Foundation;

namespace Web.Controllers.Administration
{
    public class CurrencyController : BaseController
    {
        public ActionResult Index()
        {
            ViewBag.CanDelete = IsPermissionAssigned("Currency", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Administration/Currency/Index.cshtml");
        }
    }
}