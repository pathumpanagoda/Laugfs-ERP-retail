using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class ShipmentCostLine
    {
        public enum Nature
        {
            Actual = 1,
            Provision = 2
        }

        public int ShipmentCostLineId { get; set; }
        public int? ShipmentCostId { get; set; }
        public int? ChargeGroupId { get; set; }
        public byte? NatureEnum { get; set; }
        public int? CurrencyId { get; set; }
        public decimal? ExchangeRate { get; set; }
        public decimal? ChargeValue { get; set; }
        public decimal? ChargeValueInBaseCurrency { get; set; }
        public bool? IsAllocated { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public string ChargeGroupName { get; set; }
        public string CurrencyName { get; set; }
        public string PaymentAdviceDocNumber { get; set; }  
        public decimal PaymentAdviceLineAmount { get; set; }
        public string NatureName { get; set; }
    }
}
