using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class Department
    {
        public enum OperationTypeEnum
        {
            CostCenter = 1,
            BusinessUnit = 2,
            Both = 3
        }

        public int DepartmentId { get; set; }
        public int CompanyId { get; set; }
        public string DepaortmentCode { get; set; }
        public string DepartmentName { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public int? CurrencyId { get; set; }
        public int? WarehouseId { get; set; }
        public byte? OperationType { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
