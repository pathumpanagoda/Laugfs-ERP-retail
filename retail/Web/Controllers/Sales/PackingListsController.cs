using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Sales
{
    public class PackingListsController : BaseController
    {
        // GET: PackingLists
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Packing Lists", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Packing Lists", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Packing Lists", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Sales/PackingLists/Index.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit Packing List";
            ViewBag.Id = id;

            return View("~/Views/Sales/PackingLists/PackingListForm.cshtml");
        }

        public ActionResult PrintPreview(int id)
        {
            ViewBag.Id = id;

            return View("~/Views/Sales/PackingLists/ReceiptTemplate.cshtml");
        }
    }
}