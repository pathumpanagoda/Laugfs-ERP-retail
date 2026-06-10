using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Retail.ERP.Domain.Entities.Manufacturing
{    
    public class Machine
    {
        public enum CategoryType
        {
            Machine = 1,
            Process = 2
        }

        public enum Type
        {
            Normal = 1,
            Press = 2
        }

        public int Id { get; set; }
        public string Text { get; set; }
        public int MachineId { get; set; }
        public int? CompanyId { get; set; }
        public int? PressLineId { get; set; }
        [StringLength(50)]
        public string MachineCode { get; set; }
        [StringLength(255)]
        public string MachineName { get; set; }
        public byte? CategoryEnum { get; set; }
        public string CategoryName { get; set; }
        public byte? TypeEnum { get; set; }
        public byte? DayLightCount { get; set; }
        public decimal? StandardRate { get; set; }
        public decimal? LabourRate { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal? HandlingTimePerHour { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal? HandlingTimePerUnit { get; set; }
        public bool? IsBarcodePrinting { get; set; }
        public bool? IsProfile { get; set; }
        public int? MaxNumberWorkers { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public virtual IEnumerable<MachineLine> MachineLines { get; set; }
        public virtual IEnumerable<MachineProductComponent> MachineProductComponents { get; set; }

    }
}
