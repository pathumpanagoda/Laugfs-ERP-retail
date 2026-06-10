using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Manufacturing
{
    public class MachineMouldsController : BaseController      
    {
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Machine to Moulds Mapping", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Machine to Moulds Mapping", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Machine to Moulds Mapping", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            ViewBag.Title = "Machine to Moulds Mapping";
            ViewBag.Module = "Manufacturing";
            ViewBag.SubModule = "Settings";

            return View("~/Views/Manufacturing/MachineMoulds/Index.cshtml");
        } 
    }
}