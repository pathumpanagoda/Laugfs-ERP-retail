using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;


namespace Web.Controllers.Sales
{
    public class CustomerPaymentsController : BaseController  
    {
        // GET: Users
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Inbound Receipts", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Inbound Receipts", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Inbound Receipts", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Sales/CustomerPayments/Index.cshtml");
        }

        public ActionResult New(int customerId = 0)
        {
            ViewBag.PageHeading = "New Customer Payment";
            ViewBag.Id = 0;
            ViewBag.CustomerId = customerId;

            return View("~/Views/Sales/CustomerPayments/CustomerPaymentForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit Customer Payment";
            ViewBag.Id = id;
            ViewBag.CustomerId = 0;

            return View("~/Views/Sales/CustomerPayments/CustomerPaymentForm.cshtml");
        }
        public ActionResult PrintPreview(int id)
        {
            string clientName = ConfigurationManager.AppSettings["Client"];

            ViewBag.Id = id;
            ViewBag.Client = clientName;
            return View("~/Views/Sales/CustomerPayments/ReceiptTemplate.cshtml");
        }

    }
}