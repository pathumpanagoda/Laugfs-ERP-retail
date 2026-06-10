using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Procurement
{
    public class SubContractOrdersController : BaseController
    {
        public ActionResult Inbound()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Inbound Sub Contract Orders", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Inbound Sub Contract Orders", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Inbound Sub Contract Orders", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            ViewBag.TypeEnum = 1; // Inbound Sub Contract Orders
            ViewBag.Title = "Inbound - Sub Contract Orders";

            return View("~/Views/Procurement/SubContractOrders/InboundSubContractOrders.cshtml");
        }

        public ActionResult Outbound()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Outbound Sub Contract Orders", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Outbound Sub Contract Orders", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Outbound Sub Contract Orders", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            ViewBag.TypeEnum = 2; // Outbound Sub Contract Orders
            ViewBag.Title = "Outbound - Sub Contract Orders";

            return View("~/Views/Procurement/SubContractOrders/OutboundSubContractOrders.cshtml");
        }

        public ActionResult NewInbound()
        {
            ViewBag.Title = "New Inbound - Sub Contract Orders";
            ViewBag.TypeEnum = 1;
            ViewBag.SubContractOrderId = 0;
            ViewBag.SalesOrderLineIds = null;

            return View("~/Views/Procurement/SubContractOrders/InboundSubContractOrderForm.cshtml");
        }

        public ActionResult InboundFromSalesOrderLines(string salesOrderLineIds)
        {
            ViewBag.Title = "New Inbound - Sub Contract Orders";
            ViewBag.TypeEnum = 1;
            ViewBag.SubContractOrderId = 0;
            ViewBag.SalesOrderLineIds = salesOrderLineIds;

            return View("~/Views/Procurement/SubContractOrders/InboundSubContractOrderForm.cshtml");
        }

        public ActionResult NewOutbound()
        {
            ViewBag.Title = "New Outbound - Sub Contract Orders";
            ViewBag.TypeEnum = 2;
            ViewBag.SubContractOrderId = 0;

            return View("~/Views/Procurement/SubContractOrders/OutboundSubContractOrderForm.cshtml");
        }

        public ActionResult EditInbound(int id)
        {
            ViewBag.Title = "Edit Inbound - Sub Contract Orders";
            ViewBag.TypeEnum = 1;
            ViewBag.SubContractOrderId = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();

            return View("~/Views/Procurement/SubContractOrders/InboundSubContractOrderForm.cshtml");
        }

        public ActionResult EditOutbound(int id)
        {
            ViewBag.Title = "Edit Outbound - Sub Contract Orders";
            ViewBag.TypeEnum = 2;
            ViewBag.SubContractOrderId = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();

            return View("~/Views/Procurement/SubContractOrders/OutboundSubContractOrderForm.cshtml");
        }
    }
}