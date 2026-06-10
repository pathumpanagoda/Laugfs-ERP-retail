using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Manufacturing
{
    public class MachinesController : BaseController
    {
        // GET: Sales
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Machine & Process Informations", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Machine & Process Informations", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Machine & Process Informations", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Manufacturing/Machines/Index.cshtml");
        }

        public ActionResult New()
        {
            ViewBag.PageHeading = "New Resource";
            ViewBag.Id = 0;

            return View("~/Views/Manufacturing/Machines/MachineForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit Resource";
            ViewBag.Id = id;

            return View("~/Views/Manufacturing/Machines/MachineForm.cshtml");
        }
    }
}