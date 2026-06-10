using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Manufacturing
{
    public class MouldCavity
    {
        public int CavityId { get; set; }
        public int MouldId { get; set; }
        public string CavityCode { get; set; }
        public string CavityDescription { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
