using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Inventory
{
    public class ShipmentQualityControlReturnsController : BaseController  
    {
        // GET: ShipmentQualityControl
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Shipment Quality Control Returns", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Shipment Quality Control Returns", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Shipment Quality Control Returns", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/ShipmentQualityControlReturns/Index.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit Shipment QC Return";
            ViewBag.Id = id;

            return View("~/Views/Inventory/ShipmentQualityControlReturns/ShipmentQCReturnForm.cshtml");
        }
    }
}