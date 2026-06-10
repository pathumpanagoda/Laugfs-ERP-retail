using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;

namespace Web.Controllers.Manufacturing
{
    public class ProductionPlanController : BaseController
    {
        public ActionResult Index()
        {
            return View("~/Views/Manufacturing/ProductionPlan/Index.cshtml");
        }

        // GET: ProductionPlan
        public ActionResult ManualPlan(string salesOrderLines, byte? docTypeEnum)
        {
            ViewBag.SalesOrderLineIds = salesOrderLines;
            ViewBag.DocTypeEnum = docTypeEnum;

            //using (var client = new HttpClient())
            //{
            //    client.BaseAddress = new Uri("http://localhost:64189/api/");
            //    client.DefaultRequestHeaders.Authorization = 
            //    //HTTP GET
            //    var responseTask = client.GetAsync("student");
            //    responseTask.Wait();

            //    var result = responseTask.Result;
            //    if (result.IsSuccessStatusCode)
            //    {
            //        var readTask = result.Content.ReadAsAsync<IList<StudentViewModel>>();
            //        readTask.Wait();

            //        students = readTask.Result;
            //    }
            //    else //web api sent error response 
            //    {
            //        //log response status here..

            //        students = Enumerable.Empty<StudentViewModel>();

            //        ModelState.AddModelError(string.Empty, "Server error. Please contact administrator.");
            //    }
            //}

            return View("~/Views/Manufacturing/ProductionPlan/ManualPlan.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.SalesOrderLineId = id;

            return View("~/Views/Manufacturing/ProductionPlan/ManualPlanForm.cshtml");
        }
    }
}