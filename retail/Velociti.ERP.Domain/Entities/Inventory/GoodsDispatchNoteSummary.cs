using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class GoodsDispatchNoteSummary
    {
        public int GoodsDispatchNoteId { get; set; }
        public string DocNumber { get; set; }
        public DateTime DocDate { get; set; }
        public int? CurrencyId { get; set; }
        public decimal? GrossValueTotal { get; set; }
        public decimal? NetValue { get; set; }
        public decimal? LineDiscTotal { get; set; }
        public decimal? DocDiscValue { get; set; }
    }
}
