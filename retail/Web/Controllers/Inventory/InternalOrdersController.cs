using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Procurement
{
    public class InternalOrdersController : BaseController
    {
        // GET: InternalOrders
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Internal Orders", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Internal Orders", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Internal Orders", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/InternalOrders/Index.cshtml");
        }

        public ActionResult New()  
        {
            ViewBag.Title = "New Wastage Issue Note";
            ViewBag.Id = 0;

            return View("~/Views/Inventory/InternalOrders/InternalOrderForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.Title = "Edit Wastage Issue Note";
            ViewBag.Id = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();


            return View("~/Views/Inventory/InternalOrders/InternalOrderForm.cshtml");
        }
    }
}