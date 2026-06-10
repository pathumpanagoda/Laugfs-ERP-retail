using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Sales
{
    public class ServiceOrderJobController : BaseController
    {
        // GET: ServiceOrderJob
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Service Order Job", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Service Order Job", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Service Order Job", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Sales/ServiceOrderJob/Index.cshtml");
        }

        public ActionResult Approval()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Service Order Job", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Service Order Job", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Service Order Job", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());
            ViewBag.CanApprove = IsPermissionAssigned("Service Order Job", Models.Permission.PermissionEnum.Approve, DesignationEnum.ToString());

            return View("~/Views/Sales/ServiceOrderJob/Approval.cshtml");
        }

        public ActionResult New()
        {
            ViewBag.PageHeading = "New Service Order Job";
            ViewBag.Id = 0;

            return View("~/Views/Sales/ServiceOrderJob/ServiceOrderJobForm.cshtml");
        }

        public ActionResult Edit(int id, int approval = 0)
        {
            ViewBag.PageHeading = "Edit Service Order Job";
            ViewBag.Id = id;
            ViewBag.Approval = approval;

            return View("~/Views/Sales/ServiceOrderJob/ServiceOrderJobForm.cshtml");
        }
    }
}