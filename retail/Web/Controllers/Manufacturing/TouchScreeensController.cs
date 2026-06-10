using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Manufacturing
{
    public class TouchScreeensController : BaseController
    {
        // GET: TouchScreeens
        public ActionResult FGQualityControlTC01()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Finished Goods QC Touch Screen 01", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Finished Goods QC Touch Screen 01", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Finished Goods QC Touch Screen 01", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Manufacturing/TouchScreeens/FGQualityControlTC01.cshtml");
        }

        public ActionResult FGQualityControlTC02()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Finished Goods QC Touch Screen 02", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Finished Goods QC Touch Screen 02", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Finished Goods QC Touch Screen 02", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Manufacturing/TouchScreeens/FGQualityControlTC02.cshtml");
        }

        public ActionResult CompoundIssuingTC()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Compound Issuing Touch Screen", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Compound Issuing Touch Screen", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Compound Issuing Touch Screen", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Manufacturing/TouchScreeens/CompoundIssuingTC.cshtml");
        }
    }
}