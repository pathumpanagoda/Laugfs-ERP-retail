using System;
using System.ComponentModel.DataAnnotations;

namespace Web.Models
{
    public class AttendencesViewModel  
    {
        public int AttendanceId { get; set; }
        public int? CompanyId { get; set; }
        public int? EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public DateTime Date { get; set; }
        public string TimeIn { get; set; }
        public string TimeOut { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
    }
}