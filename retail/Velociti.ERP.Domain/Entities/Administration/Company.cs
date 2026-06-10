using System;
namespace Retail.ERP.Domain.Entities.Administration
{
    public class Company
    {
        public int CompanyId { get; set; }
        public string CompanyCode { get; set; }
        public string CompanyName { get; set; }

        public int SubGroupId { get; set; }

        public DateTime CreationDate { get; set; }
    }
}