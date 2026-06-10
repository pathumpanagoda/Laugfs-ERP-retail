using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Retail.ERP.Domain.Entities.Sales
{
    public class PriceListHead
    {
        public int? Id { get; set; }
        public int CompanyId { get; set; }
        public string Description { get; set; }
        public int PriceListId { get; set; }
    }
}
