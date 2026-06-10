using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Procurement
{
    public class InternalReturnsController : BaseController
    {
        // GET: InternalReturns
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Internal Returns", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Internal Returns", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Internal Returns", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/InternalReturns/Index.cshtml");
        }

        public ActionResult New()  
        {
            ViewBag.Title = "New Internal Return";
            ViewBag.Id = 0;

            return View("~/Views/Inventory/InternalReturns/InternalReturnForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.Title = "Edit Internal Return";
            ViewBag.Id = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();


            return View("~/Views/Inventory/InternalReturns/InternalReturnForm.cshtml");
        }
    }
}