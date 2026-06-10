using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Inventory
{
    public class ShipmentQualityControlController : BaseController
    {
        // GET: ShipmentQualityControl
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Shipment Quality Control", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Shipment Quality Control", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Shipment Quality Control", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/ShipmentQualityControl/Index.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit Shipment QC";
            ViewBag.Id = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();

            return View("~/Views/Inventory/ShipmentQualityControl/ShipmentQCForm.cshtml");
        }
    }
}