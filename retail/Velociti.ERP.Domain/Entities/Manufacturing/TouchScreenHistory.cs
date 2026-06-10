using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Manufacturing
{
    public class TouchScreenHistory
    {
        public enum TypeEnum
        {
            FinishedGoodsQCTouchScreenI = 1,
            FinishedGoodsQCTouchScreenII = 2,
            CompoundIssuingTouchScreen = 3
        }

        public string ProductCode { get; set; }
        public string ProductDescription { get; set; }
        public string BatchNumber { get; set; }
        public string Barcode { get; set; }
        public string MachineName { get; set; }
        public string PressLineName { get; set; }
        public long Quantity { get; set; }
        public string GradeName { get; set; }
        public string Qcparameters { get; set; }
        public string PalletCode { get; set; }
        public DateTime? CreationDate { get; set; }
    }
}
