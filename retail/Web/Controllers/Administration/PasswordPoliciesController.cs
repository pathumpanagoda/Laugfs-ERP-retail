using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Administration
{
    public class PasswordPoliciesController : BaseController
    {
        // GET: PasswordPolicies
        public ActionResult Index()
        {
            return View("~/Views/Administration/PasswordPolicies/PasswordPolicyForm.cshtml");
        }
    }
}