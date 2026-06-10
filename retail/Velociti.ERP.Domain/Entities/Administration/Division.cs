using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class Division
    {
        public enum OperationType
        {
            CostCenter = 1,
            BusinessUnit = 2,
            Both = 3
        }

        public int DivisionId { get; set; }
        public int DepartmentId { get; set; }
        public string DivisionCode { get; set; }
        public string DivisionName { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public int? WarehouseId { get; set; }
        public int? CurrencyId { get; set; }
        public byte? OperationTypeEnum { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public virtual Currency Currency { get; set; }
        public virtual Department Department { get; set; }
        public virtual ICollection<UserDivision> UserDivisions { get; set; }
    }
}
