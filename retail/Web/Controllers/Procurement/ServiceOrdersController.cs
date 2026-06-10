using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Procurement
{
    public class ServiceOrdersController : BaseController
    {
        // GET: ServiceOrders
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Service Orders", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Service Orders", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Service Orders", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Procurement/ServiceOrders/Index.cshtml");
        }

        public ActionResult Approval()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Service Orders", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Service Orders", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Service Orders", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());
            ViewBag.CanApprove = IsPermissionAssigned("Service Orders", Models.Permission.PermissionEnum.Approve, DesignationEnum.ToString());

            return View("~/Views/Procurement/ServiceOrders/Approval.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.Title = "Edit Service Order";
            ViewBag.ServiceOrderId = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();

            return View("~/Views/Procurement/ServiceOrders/ServiceOrderForm.cshtml");
        }
        public ActionResult New()
        {
            ViewBag.Title = "New Service Order";
            ViewBag.ServiceOrderId = 0;

            return View("~/Views/Procurement/ServiceOrders/ServiceOrderForm.cshtml");
        }

        public ActionResult ReceiptTemplate(int id)
        {
            string clientName = ConfigurationManager.AppSettings["Client"];

            ViewBag.Client = clientName;
            ViewBag.Id = id;

            return View("~/Views/Procurement/ServiceOrders/ReceiptTemplate.cshtml");
        }

        public ActionResult GatePassTemplate(int id)
        {
            ViewBag.Id = id;

            return View("~/Views/Procurement/ServiceOrders/GatePassTemplate.cshtml");
        }

        public ActionResult AODTemplate(int id)
        {
            ViewBag.Id = id;

            return View("~/Views/Procurement/ServiceOrders/AODTemplate.cshtml");
        }
    }
}