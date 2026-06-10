using ExcelDataReader;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Web.Controllers.Foundation;
using Web.Models;

namespace Web.Controllers.Inventory
{
    public class RawMaterialPlanningsController : BaseController   
    {
        public object JSONConvert { get; private set; }

        // GET: RawMaterialPlannings
        public ActionResult Index()
        {
            ViewBag.CanCreate = IsPermissionAssigned("Raw Material Plannings", Models.Permission.PermissionEnum.Create, DesignationEnum.ToString());
            ViewBag.CanUpdate = IsPermissionAssigned("Raw Material Plannings", Models.Permission.PermissionEnum.Update, DesignationEnum.ToString());
            ViewBag.CanDelete = IsPermissionAssigned("Raw Material Plannings", Models.Permission.PermissionEnum.Delete, DesignationEnum.ToString());

            return View("~/Views/Inventory/RawMaterialPlannings/Index.cshtml");
        }

        public ActionResult Upload()  
        {
            ViewBag.PageHeading = "Upload Raw Material Plannings";
            ViewBag.Id = 0;
            ViewBag.WarehouseId = 0;

            return View("~/Views/Inventory/RawMaterialPlannings/RawMaterialPlanningForm.cshtml");
        }

        public ActionResult DownloadCurrentStockXlsx(int companyId, bool isMonth, DateTime date)  
        {
            byte[] fileContents;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("RawMaterialPlanningLines");  

                #region Header row
                worksheet.Cells[1, 1].Value = "Product Code";               
                worksheet.Cells[1, 2].Value = "Product Name";
                worksheet.Cells[1, 3].Value = "Consumption (Kg)";
                worksheet.Cells[1, 1, 1, 3].Style.Font.Bold = true;
                #endregion                

                IEnumerable<RawMaterialPlanningViewModel> rawMaterialPlannings = null;    

                using (var client = new HttpClient())
                {
                    string serviceURL = ConfigurationManager.AppSettings["ServiceUrl"];
                    client.BaseAddress = new Uri(serviceURL);
                    //HTTP GET
                    var responseTask = client.GetAsync("Inventory/RawMaterialPlannings/Company/" + companyId);
                    responseTask.Wait();

                    var result = responseTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsAsync<IList<RawMaterialPlanningViewModel>>();
                        readTask.Wait();

                        rawMaterialPlannings = readTask.Result;
                    }
                    else //web api sent error response 
                    {
                        //log response status here..

                        rawMaterialPlannings = Enumerable.Empty<RawMaterialPlanningViewModel>();

                        ModelState.AddModelError(string.Empty, "Server error. Please contact administrator.");
                    }

                    var i = 2;
                    foreach (var rawMaterialPlanning in rawMaterialPlannings)
                    {
                        #region other rows
                        worksheet.Cells[i, 1].Value = rawMaterialPlanning.ProductCode;// "ProductCode";
                        worksheet.Cells[i, 2].Value = rawMaterialPlanning.ProductName;// "ProductName";
                        worksheet.Cells[i, 3].Value = String.Empty; // "Consumption";
                        i++;
                        #endregion

                    }
                }

                fileContents = package.GetAsByteArray();
            }

            if (fileContents == null || fileContents.Length == 0 )
            {
                return HttpNotFound();
            }

            return File(
                fileContents : fileContents,
                contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileDownloadName: "RMP_" + isMonth + "_" + date.Ticks + "-" + DateTime.Now.Ticks + ".xlsx"
                );
        }

        [HttpPost]
        public ActionResult UploadSave(HttpPostedFileBase file)
        {           
            try
            {
                int userId = 0;
                bool isMonth = false;
                DateTime date = DateTime.MinValue;

                var month = HttpContext.Request.Form.Get("hiddenIsMonth");
                var deDate = HttpContext.Request.Form.Get("hiddenDate");    
                var user = HttpContext.Request.Form.Get("hiddenCreatedUserId");
                
                bool.TryParse(month, out isMonth);
                int.TryParse(user, out userId);
                date = Convert.ToDateTime(deDate);

                if (file != null && file.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(file.FileName);
                    string fileExtention = Path.GetExtension(fileName);
                    if (!fileExtention.Equals(".xlsx") && !fileExtention.Equals(".xls"))
                        throw new Exception("Invalid file type.");

                    fileName = "RMP_" + isMonth + "_" + date.Ticks + "-" + DateTime.Now.Ticks + fileExtention;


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

                        List<RawMaterialPlanningViewModel> vmList = new List<RawMaterialPlanningViewModel>();

                        foreach (DataRow dataRow in dataSet.Tables[0].Rows)
                        {
                            RawMaterialPlanningViewModel vm = new RawMaterialPlanningViewModel();

                            for (int colIndex = 0; colIndex <= 2; colIndex++)
                            {
                                object obj = dataRow[colIndex];
                                if (obj != null && !String.IsNullOrEmpty(obj.ToString()))
                                {
                                    decimal consumption = 0;
                                    if (colIndex == 0)
                                    {
                                        vm.ProductCode = obj.ToString();
                                    }
                                    else if (colIndex == 1)
                                    {
                                        vm.ProductName = obj.ToString();
                                    }
                                    else if (colIndex == 2)
                                    {
                                        string stConsumption = obj.ToString().Replace(",", "");
                                        decimal.TryParse(stConsumption, out consumption);
                                        vm.Consumption = consumption;
                                    }
                                }
                            }
                            vm.ModifiedUserId = userId;
                            vm.IsMonth = isMonth;
                            vm.Date = date;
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
                        var responseTask = client.PostAsync("Inventory/RawMaterialPlannings/Upload", content);
                        responseTask.Wait();

                        var result = responseTask.Result;
                        if (result.IsSuccessStatusCode)
                        {
                            var readTask = result.Content.ReadAsAsync<IList<WarehouseProductsViewModel>>();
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
                ViewBag.IsMonth = isMonth;
                ViewBag.Date = date;
                ViewBag.PageHeading = "Upload Raw Material Plannings";

                return View("~/Views/Inventory/RawMaterialPlannings/RawMaterialPlanningForm.cshtml");
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}