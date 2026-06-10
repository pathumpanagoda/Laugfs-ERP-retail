using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Manufacturing
{
    public class BillOfOperationsController : BaseController  
    {
        // GET: Sales
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Bill Of Operations", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Bill Of Operations", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Bill Of Operations", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Manufacturing/BillOfOperations/Index.cshtml");
        }

        public ActionResult New()
        {
            ViewBag.PageHeading = "New Bill Of Operation";
            ViewBag.Id = 0;

            return View("~/Views/Manufacturing/BillOfOperations/BillOfOperationForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit Bill Of Operation";
            ViewBag.Id = id;

            return View("~/Views/Manufacturing/BillOfOperations/BillOfOperationForm.cshtml");
        }
    }
}