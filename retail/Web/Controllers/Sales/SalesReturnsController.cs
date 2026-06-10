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
    public class SalesReturnsController : BaseController
    {
        // GET: SalesReturns
        public ActionResult Index()
        {
            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Client = clientName;

            ViewBag.CanCreate = IsPermissionAssigned("Sales Returns", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Sales Returns", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Sales Returns", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Sales/SalesReturns/Index.cshtml");
        }
        public ActionResult ConsignmentIndex()
        {
            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Client = clientName;

            ViewBag.CanCreate = IsPermissionAssigned("Sales Returns", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Sales Returns", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Sales Returns", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Sales/SalesReturns/ConsignmentIndex.cshtml");
        }

        public ActionResult New()
        {
            ViewBag.PageHeading = "New Sales Returns";
            ViewBag.SalesReturnId = 0;

            return View("~/Views/Sales/SalesReturns/SalesReturnForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit Sales Returns";
            ViewBag.SalesReturnId = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();

            return View("~/Views/Sales/SalesReturns/SalesReturnForm.cshtml");
        }

        public ActionResult PrintPreview(int id)
        {
            ViewBag.Id = id;
            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Client = clientName;
            return View("~/Views/Sales/SalesReturns/ReceiptTemplate.cshtml");
        }

        public ActionResult PrintPreviewReturn(int id)
        {
            ViewBag.Id = id;
            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Client = clientName;
            return View("~/Views/Sales/SalesReturns/PrintTemplate.cshtml");
        }
    }
}
