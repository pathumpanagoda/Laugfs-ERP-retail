using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Administration
{
    public class CompaniesController : BaseController
    {


        //Create Ne Company
        public ActionResult New()
        {
            ViewBag.PageHeading = "New Outlet";
            ViewBag.SelectedCompanyId = 0;
            ViewBag.ServiceUrl = System.Configuration.ConfigurationManager.AppSettings["ServiceUrl"];
            return View("~/Views/Administration/Companies/CompanyForm.cshtml");
        }
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Companies", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Companies", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Companies", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Administration/Companies/Index.cshtml");
        }

    }
}