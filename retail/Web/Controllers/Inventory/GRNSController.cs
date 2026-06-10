using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Inventory
{
    public class GRNSController : BaseController
    {
        // GET: GRNS
        public ActionResult New()
        {
            string clientName = (ConfigurationManager.AppSettings["Client"]).ToString();

            ViewBag.Client = clientName;
            ViewBag.Id = 0;

            ViewBag.CanCreate = IsPermissionAssigned("Goods Received Notes", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Goods Received Notes", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Goods Received Notes", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/GRNS/GRNForm.cshtml");
        }
        public ActionResult Index()
        {
            string clientName = (ConfigurationManager.AppSettings["Client"]).ToString();

            ViewBag.Client = clientName;
            ViewBag.CanCreate = IsPermissionAssigned("Goods Received Notes", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Goods Received Notes", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Goods Received Notes", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/GRNS/Index.cshtml");
        }
        public ActionResult Approval()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Goods Received Notes", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Goods Received Notes", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Goods Received Notes", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());
            ViewBag.CanApprove = IsPermissionAssigned("Goods Received Notes", Models.Permission.PermissionEnum.Approve, DesignationEnum.ToString());

            return View("~/Views/Inventory/GRNS/Approval.cshtml");
        }
        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit GRN";
            ViewBag.Id = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();

            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Client = clientName;

            return View("~/Views/Inventory/GRNS/GRNForm.cshtml");
        }

        public ActionResult ReceiptTemplate(int id)
        {
            string clientName = ConfigurationManager.AppSettings["Client"];

            ViewBag.Client = clientName;
            ViewBag.Id = id;

            return View("~/Views/Inventory/GRNS/ReceiptTemplate.cshtml");
        }

        public ActionResult Barcodes(int id)
        {
            string clientName = ConfigurationManager.AppSettings["Client"];

            ViewBag.Client = clientName;
            ViewBag.Id = id;

            return View("~/Views/Inventory/GRNS/BarcodesPreview.cshtml");
        }
    }
}