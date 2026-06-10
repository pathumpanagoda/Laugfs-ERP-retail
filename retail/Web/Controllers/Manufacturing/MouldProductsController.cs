using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Manufacturing
{
    public class MouldProductsController : BaseController      
    {
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Mould to Products Mapping", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Mould to Products Mapping", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Mould to Products Mapping", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            ViewBag.Title = "Mould to Products Mapping";
            ViewBag.Module = "Manufacturing";
            ViewBag.SubModule = "Settings";

            return View("~/Views/Manufacturing/MouldProducts/Index.cshtml");
        } 
    }
}