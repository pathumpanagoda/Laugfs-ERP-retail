using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Sales
{
    public class SalesServiceOrdersController : BaseController
    {
        // GET: Sales
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Sales Service Orders", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Sales Service Orders", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Sales Service Orders", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Sales/ServiceOrders/Index.cshtml");
        }

        public ActionResult New(int customerId = 0)
        {
            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Client = clientName;
            ViewBag.PageHeading = "New Service Order";
            ViewBag.Id = 0;
            ViewBag.CustomerId = customerId;

            return View("~/Views/Sales/ServiceOrders/ServiceOrderForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Client = clientName;
            ViewBag.PageHeading = "New Service Order";
            ViewBag.Id = id;
            ViewBag.CustomerId = 0;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();

            return View("~/Views/Sales/ServiceOrders/ServiceOrderForm.cshtml");
        }
    }
}