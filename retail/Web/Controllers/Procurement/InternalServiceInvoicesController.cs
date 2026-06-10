using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Procurement
{
    public class InternalServiceInvoicesController : BaseController  
    {        
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Internal Service Invoices", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Internal Service Invoices", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Internal Service Invoices", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Procurement/InternalServiceInvoices/Index.cshtml");
        }

        public ActionResult New()  
        {
            ViewBag.Title = "New Internal Service Invoice";
            ViewBag.InternalServiceInvoiceId = 0;

            return View("~/Views/Procurement/InternalServiceInvoices/InternalServiceInvoiceForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.Title = "Edit Internal Service Invoice";
            ViewBag.InternalServiceInvoiceId = id;

            return View("~/Views/Procurement/InternalServiceInvoices/InternalServiceInvoiceForm.cshtml");
        }
    }
}