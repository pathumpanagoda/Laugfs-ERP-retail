using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Web.Models;

namespace Web.ssrstemplates
{
    public partial class ReceiptTemplate : System.Web.UI.Page, ICallbackEventHandler
    {
        private string _reportName = null;
        private string _fileName = null;
        private string _marginTop = null;
        private string _marginBottom = null;
        private string _reportWidth = null;
        private string _reportHeight = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            _reportName = Request.Params["ReportName"];
            _fileName = _reportName + "_" + Session.SessionID.ToString() + ".pdf";

            _marginTop = Request.Params["MarginTop"];
            _marginBottom = Request.Params["MarginBottom"];
            _reportHeight = Request.Params["ReportHeight"];
            _reportWidth = Request.Params["ReportWidth"];

            //Attach pdf to the iframe
            string url = String.Format("{0}://{1}{2}/SSRSTempReports/{3}", HttpContext.Current.Request.Url.Scheme, HttpContext.Current.Request.Url.Authority, HttpContext.Current.Request.ApplicationPath, _fileName);
            txtHiddenIFrameUrl.Value = url;
            txtHiddenFileName.Value = _fileName;
            HiddenMarginTop.Value = _marginTop;
            HiddenMarginBottom.Value = _marginBottom;
            HiddenHeight.Value = _reportHeight;
            HiddenWidth.Value = _reportWidth;

            RegisterClientsCallBackReference();
            RegisterClientCallBackAfterPrint();

            if (!IsPostBack)
            {
                try
                {
                    string id = Request.Params["TxnId"];

                    var paramTxnId = new ReportParameter("GTxnId", id, false);

                    string credentialsUser = ConfigurationManager.AppSettings["ReportCredentialsUserName"];
                    string credentialsPwd = ConfigurationManager.AppSettings["ReportCredentialsPwd"];
                    string credentialsDomain = ConfigurationManager.AppSettings["ReportCredentialsDomain"];

                    var rsc = new ReportServerCredentials(credentialsUser, credentialsPwd, credentialsDomain);

                    string reportServerURL = ConfigurationManager.AppSettings["ReportServerURL"].ToString();
                    string reportFolder = ConfigurationManager.AppSettings["ReportFolder"].ToString();

                    reportViewer.Height = Unit.Pixel(Convert.ToInt32(Request["Height"]) - 58);
                    reportViewer.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote;

                    reportViewer.ServerReport.ReportServerUrl = new Uri(reportServerURL);
                    reportViewer.ServerReport.ReportPath = String.Format("{0}{1}", reportFolder, _reportName);

                    rsc.ReportServerUrl = reportViewer.ServerReport.ReportServerUrl;
                    reportViewer.ServerReport.ReportServerCredentials = rsc;

                    reportViewer.ServerReport.SetParameters(new ReportParameter[] { paramTxnId });

                    reportViewer.ServerReport.Refresh();
                }
                catch (Exception)
                {

                }
            }
        }

        #region Javascript Method Helpers ---------------------------------------------------------

        protected void ShowPrintButton()
        {
            string script = "<SCRIPT LANGUAGE='JavaScript'> ";
            script += "showPrintButton()";
            script += "</SCRIPT>";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowStatus", "javascript:showPrintButton();", true);
        }

        protected void SavePDF()
        {
            _fileName = txtHiddenFileName.Value;
            _marginTop = HiddenMarginTop.Value;
            _marginBottom = HiddenMarginBottom.Value;
            _reportWidth = HiddenWidth.Value;
            _reportHeight = HiddenHeight.Value;

            string deviceInfo = "<DeviceInfo>" +
             "<OutputFormat>PDF</OutputFormat>" +
             "  <PageWidth>" + _reportWidth + "</PageWidth>" +
             "  <PageHeight>" + _reportHeight + "</PageHeight>" +
             "  <MarginTop>" + _marginTop + "</MarginTop>" +
             "  <MarginLeft>0.25in</MarginLeft>" +
             "  <MarginRight>0.25in</MarginRight>" +
             "  <MarginBottom>" + _marginBottom + "</MarginBottom>" +
             "</DeviceInfo>";

            string _reportPath = ConfigurationManager.AppSettings["ReportPath"];

            Warning[] warnings;
            string[] streamids;
            string mimeType;
            string encoding;
            string extension;
            reportViewer.LocalReport.ReportPath = _reportPath + _reportName;
            //rptRNDViewer.ZoomMode = ZoomMode.PageWidth;// GetPageSettings().PaperSize = new PaperSize("Custom", 1000, 1000);
            byte[] bytes = reportViewer.ServerReport.Render("PDF", deviceInfo, out mimeType, out encoding, out extension, out streamids, out warnings);
            //save the pdf byte to the folder
            if (!File.Exists(Server.MapPath(_fileName)))
            {
                using (StreamWriter sw = new StreamWriter(File.Create(Server.MapPath("~/SSRSTempReports/" + _fileName))))
                {
                    sw.Write("");
                }
            }
            FileStream fs = new FileStream(Server.MapPath("~/SSRSTempReports/" + _fileName), FileMode.Open);
            byte[] data = new byte[fs.Length];
            fs.Write(bytes, 0, bytes.Length);
            fs.Close();
        }

        protected void rrptRNDViewer_ReportRefresh(object sender, CancelEventArgs e)
        {
            //ShowPrintButton();
        }

        public string AjaxCall(string name)
        {
            //var ajaxcall = Request.Form["ajaxcall"];
            if (name != null)
            {
                if (File.Exists(Server.MapPath(_fileName)))
                {
                    frmPrint.Attributes["src"] = "";
                    File.Delete(Server.MapPath(_fileName));
                }
                else
                {
                    SavePDF();
                }
            }
            return name;
        }

        string returnValue;

        string ICallbackEventHandler.GetCallbackResult()
        {
            return returnValue;
        }

        void ICallbackEventHandler.RaiseCallbackEvent(string eventArgument)
        {
            returnValue = AjaxCall(eventArgument);
        }

        private void RegisterClientsCallBackReference()
        {

            String myClientsCallBack = Page.ClientScript.GetCallbackEventReference(this, "arg", "ServerCallSucceeded", "context", "ServerCallFailed", true);
            //Could also call this wtihout the callback succeeded or failed methods:
            String myCompleteClientFunction = @"function CallServerMethodBeforePrint(arg, context)
                                      { " +
                                            myClientsCallBack + @"; 
                                      }";
            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "TheScriptToCallServer", myCompleteClientFunction, true);

        }

        private void RegisterClientCallBackAfterPrint()
        {
            String myClientAfterPrintCallBack = Page.ClientScript.GetCallbackEventReference(this, "arg", "ServerCallSucceededAfterPrint", "context", "ServerCallFailed", true);

            String myAfterPrintCompleteClientFunction = @"function CallServerAfterPrint(arg, context)
                                      { " +
                                            myClientAfterPrintCallBack + @"; 
                                      }";
            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "TheScriptToCallServerAfterPrint", myAfterPrintCompleteClientFunction, true);
        }
        #endregion
    }
}