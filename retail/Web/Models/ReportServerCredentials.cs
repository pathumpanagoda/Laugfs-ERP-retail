using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Principal;
using System.Web;

namespace Web.Models
{
    public class ReportServerCredentials : IReportServerCredentials
    {
        private readonly string _username;
        private readonly string _password;
        private readonly string _domain;

        public ReportServerCredentials(string username, string password, string domain)
        {
            _username = username;
            _password = password;
            _domain = domain;
        }

        public Uri ReportServerUrl { get; set; }

        public WindowsIdentity ImpersonationUser
        {
            get
            {
                return null;
            }
        }

        public ICredentials NetworkCredentials
        {
            get
            {
                var nc = new NetworkCredential(_username, _password, _domain);
                var cc = new CredentialCache();

                cc.Add(ReportServerUrl, "Negotiate", nc);

                return cc;
            }
        }

        public bool GetFormsCredentials(out Cookie authCookie, out string userName, out string password, out string authority)
        {
            authCookie = null;
            userName = null;
            password = null;
            authority = null;

            // Not using form credentials
            return false;
        }
    }
}