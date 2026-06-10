using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Administration
{
    public class EmailTemplatesController : BaseController  
    {

        // GET: SupportData
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Email Templates", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Email Templates", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Email Templates", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            ViewBag.Title = "Email Templates";
            ViewBag.Module = "Administration";
            ViewBag.SubModule = "Settings";
            ViewBag.AddHeader = "New Email Template";
            ViewBag.EditHeader = "Edit Email Template";

            return View("~/Views/Administration/EmailTemplates/Index.cshtml");
        } 
    }
}