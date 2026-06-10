using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class User
    {
        public int UserId { get; set; }
        public int? TitleId { get; set; }
        public string Title { get; set; }
        public string UserCode { get; set; }
        public string Fullname { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public byte[] Signature { get; set; }
        public IFormFile SignatureFile { get; set; }
        public bool? IsFilteredByDepartment { get; set; }
        public int? EmployeeId { get; set; }
        public int DefaultCompanyId { get; set; }
        public int? DefaultDepartmentId { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? ModifiedUserId { get; set; }

        public int LoginId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public Login Login { get; set; }

        public byte? DesignationTypeEnum { get; set; }
        public string DesignationName { get; set; }
        public string NotificationMessage { get; set; }
    }
}
