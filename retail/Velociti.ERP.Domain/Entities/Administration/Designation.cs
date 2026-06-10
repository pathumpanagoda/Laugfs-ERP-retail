using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class Designation
    {
        public enum Type
        {
            SalesRep = 1,
            Cashier = 5,
            DepartmentUser = 10,
            Administrator = 254,
            SuperAdministrator = 255
        }

        public int DesignationId { get; set; }
        public int CompanyId { get; set; }

        [Required]
        [StringLength(50)]
        public string DesignationCode { get; set; }

        [Required]
        [StringLength(255)]
        public string DesignationName { get; set; }
        public int? ParentDesignationId { get; set; }
        public byte? TypeEnum { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
