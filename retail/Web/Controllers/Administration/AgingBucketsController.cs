using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Administration
{
    public class AgingBucketsController : BaseController  
    {
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Aging Buckets", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Aging Buckets", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Aging Buckets", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            ViewBag.Title = "Customer  & Supplier Aging Buckets";
            ViewBag.Module = "Administration";
            ViewBag.SubModule = "Settings";
            ViewBag.AddHeader = "New Aging Bucket";
            ViewBag.EditHeader = "Edit Aging Bucket";

            return View("~/Views/Administration/AgingBuckets/Index.cshtml");
        } 
    }
}