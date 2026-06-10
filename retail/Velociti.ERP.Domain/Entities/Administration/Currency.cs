using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Retail.ERP.Domain.Entities.Administration
{
    public class Currency
    {
        public int CurrencyId { get; set; }

        [Required]
        [StringLength(10)]
        public string CurrencyCode { get; set; }
        [StringLength(50)]
        public string CurrencyName { get; set; }
        [StringLength(10)]
        public string CurrencySymbol { get; set; }
        [StringLength(255)]
        public string CurrencyDescription { get; set; }
        [Column(TypeName = "decimal(18, 4)")]
        public decimal? CurrencyRate { get; set; }
        public decimal? BuyingRate { get; set; }
        [Column(TypeName = "decimal(18, 4)")]
        public decimal? SellingRate { get; set; }
        [Column(TypeName = "date")]
        public DateTime? CurrencyRateDate { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ExpiryDate { get; set; }
    }
}
