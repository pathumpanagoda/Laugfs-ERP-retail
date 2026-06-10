using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Procurement
{
    public class ExchangeOrdersController : BaseController
    {
        // GET: EchangeOrders
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Exchange Orders", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Exchange Orders", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Exchange Orders", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Procurement/ExchangeOrders/Index.cshtml");
        }

        public ActionResult Approval()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Exchange Orders", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Exchange Orders", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Exchange Orders", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());
            ViewBag.CanApprove = IsPermissionAssigned("Exchange Orders", Models.Permission.PermissionEnum.Approve, DesignationEnum.ToString());

            return View("~/Views/Procurement/ExchangeOrders/Approval.cshtml");
        }

        public ActionResult New()
        {
            ViewBag.Title = "New Exchange Order";
            ViewBag.ExchangeOrderId = 0;

            return View("~/Views/Procurement/ExchangeOrders/ExchangeOrderForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.Title = "Edit Exchange Order";
            ViewBag.ExchangeOrderId = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();

            return View("~/Views/Procurement/ExchangeOrders/ExchangeOrderForm.cshtml");
        }
    }
}