using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Inventory
{
    public class ShipmentCostsController : BaseController
    {
        // GET: ShipmentCosts
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Shipment Costs", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Shipment Costs", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Shipment Costs", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/ShipmentCosts/Index.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.Title = "Edit Shipment Cost";
            ViewBag.ShipmentCostId = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();

            return View("~/Views/Inventory/ShipmentCosts/ShipmentCostForm.cshtml");
        }
    }
}