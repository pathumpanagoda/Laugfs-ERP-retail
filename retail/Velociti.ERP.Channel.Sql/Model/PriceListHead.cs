using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Retail.ERP.Domain.Entities.Sales;

namespace Retail.ERP.Channel.Sql.Model
{
    [Table("PriceListHead", Schema = "sales")]
    public partial class PriceListHead
    {
        public PriceListHead()
        {
            PriceLists = new HashSet<PriceList>();
        }
        [Key]
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string Description { get; set; }
        public int PriceListId { get; set; }

        [ForeignKey(nameof(CompanyId))]
        [InverseProperty("PriceListHeads")]
        public virtual Company Company { get; set; }

        [InverseProperty(nameof(PriceList.PriceListHeadNavigation))]
        public virtual ICollection<PriceList> PriceLists { get; set; }
    }
}
