using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities.Common
{
    public class ViewForm : AbstractDTO
    {
        public int ParameterOne { get; set; }
        public int ParameterTwo { get; set; }
        public bool ParameterThree { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string StringParameterOne { get; set; }
        public List<int> IntegerList { get; set; }
        public string Id { get; set; }
        public string Description { get; set; }
        public string[] StringArray { get; set; }
    }
}
