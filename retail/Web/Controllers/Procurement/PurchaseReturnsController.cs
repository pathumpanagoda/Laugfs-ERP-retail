using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Procurement
{
    public class PurchaseReturnsController : BaseController
    {
        // GET: PurchaseReturns
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Purchase Returns", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Purchase Returns", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Purchase Returns", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Procurement/PurchaseReturns/Index.cshtml");
        }

        public ActionResult New()
        {
            ViewBag.Title = "New Purchase Return";
            ViewBag.PurchaseReturnId = 0;

            return View("~/Views/Procurement/PurchaseReturns/PurchaseReturnForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.Title = "Edit Purchase Return";
            ViewBag.PurchaseReturnId = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();

            return View("~/Views/Procurement/PurchaseReturns/PurchaseReturnForm.cshtml");
        }

        public ActionResult PrintPreview(int id)
        {
            ViewBag.Id = id;

            return View("~/Views/Procurement/PurchaseReturns/PrintPreview.cshtml");
        }
    }
}