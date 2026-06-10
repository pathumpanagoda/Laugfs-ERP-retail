using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class SemiFinishedGoodsQCScanningLine : AbstractDTO
    {
        public enum Status
        {
            New = 1,
            Pass = 2,
            Fail = 3
        }
        public string GeneratedId { get; set; }
        public int SemiFinishedGoodsQcscanningLineId { get; set; }
        public int SemiFinishedGoodsQcscanningId { get; set; }
        public int ParameterId { get; set; }
        public string ParameterName { get; set; }
        public int? ParameterSequence { get; set; }  
        public int UnitOfMesureId { get; set; }
        public string UnitOfMesureName { get; set; }  
        public decimal? Value { get; set; }
        public byte? StatusEnum { get; set; }
        public string StatusName { get; set; }  
        public byte? SubStatusEnum { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
    }
}
