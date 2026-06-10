using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Administration
{
    public class AppSettingsController : BaseController
    {
        public ActionResult Index()
        {
            return View("~/Views/Administration/AppSettings/Index.cshtml");
        }
    }
}