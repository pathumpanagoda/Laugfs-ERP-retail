using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Common
{
    public class WorkFlowsController : BaseController
    {
        // GET: WorkFlows
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Work Flows", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Work Flows", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Work Flows", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Common/WorkFlows/Index.cshtml");
        }

        public ActionResult New()
        {
            ViewBag.PageHeading = "New Work Flow";
            ViewBag.Id = 0;

            return View("~/Views/Common/WorkFlows/WorkFlowForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit Work Flow";
            ViewBag.Id = id;

            return View("~/Views/Common/WorkFlows/WorkFlowForm.cshtml");
        }
    }
}