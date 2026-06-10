using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Inventory
{
    public class ItemCategoryController : BaseController
    {
        // GET: ItemCategory
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Products", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Products", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Products", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/ItemCategory/Index.cshtml");
        }

        public ActionResult New()
        {
            ViewBag.PageHeading = "New Product";
            ViewBag.SelectedProductId = 0;

            return View("~/Views/Inventory/ItemCategory/Index.cshtml");
        }

        //public ActionResult Edit(int id)
        //{
        //    ViewBag.PageHeading = "Edit Product";
        //    ViewBag.SelectedProductId = id;

        //    return View("~/Views/Inventory/Products/ProductForm.cshtml");
        //}
    }
}