using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Inventory
{
    public class InternalDispatchesController : BaseController
    {
        // GET: InternalDispatches
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Internal Dispatches", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Internal Dispatches", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Internal Dispatches", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/InternalDispatches/Index.cshtml");
        }
        
        public ActionResult Edit(int id)
        {
            ViewBag.InternalDispatchId = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();


            return View("~/Views/Inventory/InternalDispatches/InternalDispatchForm.cshtml");
        }

        public ActionResult Approval()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Internal Dispatches", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Internal Dispatches", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Internal Dispatches", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());
            ViewBag.CanApprove = IsPermissionAssigned("Internal Dispatches", Models.Permission.PermissionEnum.Approve, DesignationEnum.ToString());

            return View("~/Views/Inventory/InternalDispatches/Approval.cshtml");
        }
    }
}