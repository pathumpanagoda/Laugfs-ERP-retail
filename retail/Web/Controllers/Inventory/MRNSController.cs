using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Inventory
{
    public class MRNSController : BaseController
    {
        // GET: MRNS
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Material Requisition Notes", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Material Requisition Notes", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Material Requisition Notes", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/MRNS/Index.cshtml");
        }

        public ActionResult New()
        {
            ViewBag.PageHeading = "New Material Requisition Note";
            ViewBag.Id = 0;

            return View("~/Views/Inventory/MRNS/MRNForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit Material Requisition Note";
            ViewBag.Id = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();


            return View("~/Views/Inventory/MRNS/MRNForm.cshtml");
        }
    }
}