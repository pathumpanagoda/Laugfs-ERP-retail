using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;


namespace Web.Controllers.Sales
{
    public class CustomersController : BaseController  
    {
        // GET: Users
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Customers", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Customers", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Customers", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Sales/Customers/Index.cshtml");
        }

        public ActionResult New()
        {
            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Client = clientName;
            ViewBag.PageHeading = "New Customer";
            ViewBag.Id = 0;

            return View("~/Views/Sales/Customers/CustomerForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Client = clientName;
            ViewBag.PageHeading = "Edit Customer";
            ViewBag.Id = id;

            return View("~/Views/Sales/Customers/CustomerForm.cshtml");
        }

    }
}