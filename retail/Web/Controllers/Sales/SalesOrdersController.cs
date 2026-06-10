using ExcelDataReader;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Web.Controllers.Foundation;
using Web.Models;

namespace Web.Controllers.Sales
{
    public class SalesOrdersController : BaseController
    {
        // GET: Sales
        public ActionResult Index()
        {
            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Client = clientName;

            ViewBag.CanCreate = IsPermissionAssigned("Sales Orders", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Sales Orders", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Sales Orders", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Sales/SalesOrders/Index.cshtml");
        }

        public ActionResult New()
        {
            ViewBag.PageHeading = "New Sales Order";
            ViewBag.Id = 0;

            return View("~/Views/Sales/SalesOrders/SalesOrderForm.cshtml");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.PageHeading = "Edit Sales Order";
            ViewBag.Id = id;
            ViewBag.BackDateEnabledUserIds = WebConfigurationManager.AppSettings["BackDateEnabledUserIds"].ToString();

            return View("~/Views/Sales/SalesOrders/SalesOrderForm.cshtml");
        }

        public ActionResult Upload()
        {
            ViewBag.PageHeading = "Upload Sales Order";
            ViewBag.Id = 0;

            return View("~/Views/Sales/SalesOrders/SalesOrderUploadForm.cshtml");
        }

        public ActionResult Approval()
        {
            ViewBag.CanApprove = IsPermissionAssigned("Sales Orders", Permission.PermissionEnum.Approve, DesignationEnum.ToString());

            return View("~/Views/Sales/SalesOrders/Approval.cshtml");
        }

        [HttpPost]
        public ActionResult UploadSave(HttpPostedFileBase file)
        {
            try
            {
                int userId = 0;
                var user = HttpContext.Request.Form.Get("hiddenCreatedUserId");
                int.TryParse(user, out userId);

                if (file != null && file.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(file.FileName);
                    string fileExtention = Path.GetExtension(fileName);
                    if (!fileExtention.Equals(".xlsx") && !fileExtention.Equals(".xls"))
                        throw new Exception("Invalid file type.");

                    fileName = "SO_" + DateTime.Now.Ticks + fileExtention;

                    string path = Path.Combine(Server.MapPath("~/uploadfiles"), fileName);
                    file.SaveAs(path);

                    DataSet dataSet = null;
                    string json = null;

                    using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    {
                        IExcelDataReader reader = ExcelReaderFactory.CreateOpenXmlReader(stream);

                        dataSet = reader.AsDataSet(new ExcelDataSetConfiguration()
                        {
                            ConfigureDataTable = (tableReader) => new ExcelDataTableConfiguration()
                            {
                                UseHeaderRow = true
                            }
                        });

                        List<SalesOrderViewModel> vmList = new List<SalesOrderViewModel>();

                        foreach (DataRow dataRow in dataSet.Tables[0].Rows)
                        {
                            int quantity = 0;

                            SalesOrderViewModel vm = new SalesOrderViewModel();

                            for (int colIndex = 0; colIndex <= 6; colIndex++)
                            {
                                object obj = dataRow[colIndex];
                                if (obj != null && !String.IsNullOrEmpty(obj.ToString()))
                                {
                                    if (colIndex == 0)
                                    {
                                        vm.DocNumber = obj.ToString();
                                    }
                                    else if (colIndex == 1)
                                    {
                                        vm.DocDate = Convert.ToDateTime(obj);
                                    }
                                    else if (colIndex == 2)
                                    {
                                        vm.CustomerName = obj.ToString();
                                    }
                                    else if (colIndex == 3)
                                    {
                                        vm.ProductCode = obj.ToString();
                                    }
                                    else if (colIndex == 4)
                                    {
                                        vm.ProductName = obj.ToString();
                                    }
                                    else if (colIndex == 5)
                                    {
                                        vm.RequestingUom = obj.ToString();
                                    }
                                    else if (colIndex == 6)
                                    {
                                        string stQuantity = obj.ToString().Replace(",", "");
                                        int.TryParse(stQuantity, out quantity);
                                        vm.Quantity = quantity;
                                    }                                    
                                }
                            }
                            vm.ModifiedUserId = userId;
                            vmList.Add(vm);
                        }
                        json = JsonConvert.SerializeObject(vmList, Formatting.Indented);
                    }

                    using (var client = new HttpClient())
                    {
                        string serviceURL = ConfigurationManager.AppSettings["ServiceUrl"];
                        client.BaseAddress = new Uri(serviceURL);

                        string token = ViewBag.AccessToken.Substring(7);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");

                        //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                        client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);

                        //HTTP POST
                        var responseTask = client.PostAsync("Sales/SalesOrders/Upload", content);
                        responseTask.Wait();

                        var result = responseTask.Result;
                        if (result.IsSuccessStatusCode)
                        {
                            var readTask = result.Content.ReadAsAsync<IList<SalesOrderViewModel>>();
                            readTask.Wait();
                        }
                        else //web api sent error response 
                        {
                            //log response status here..
                            ModelState.AddModelError(string.Empty, "Server error. Please contact administrator.");
                        }
                    }
                }
                else
                    throw new Exception("Please select a file.");

                ViewBag.Error = "0";
                ViewBag.PageHeading = "Upload Sales Orders";

                return View("~/Views/Sales/SalesOrders/SalesOrderUploadForm.cshtml");  
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public ActionResult PrintPreview(int id)
        {
            ViewBag.Id = id;
            string clientName = ConfigurationManager.AppSettings["Client"];
            ViewBag.Client = clientName;
            return View("~/Views/Sales/SalesOrders/ReceiptTemplate.cshtml");
        }
    }
}