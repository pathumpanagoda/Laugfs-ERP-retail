using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web.DTOs
{
    public class ViewFormDTO
    {
        public int ParameterOne { get; set; }
        public int ParameterTwo { get; set; }
        public bool ParameterThree { get; set; }
        public string[] ParameterFour { get; set; }
        public string[] ParameterFive { get; set; }
        public int ParameterSix { get; set; }
        public int? ParameterSeven { get; set; }
        public string[] ParameterEight { get; set; }
        public string ParameterNine { get; set; }
        public string ParameterTen { get; set; }
        public string ParameterEleven { get; set; }
        public string[] ParameterTwelve { get; set; }
        public string[] ParameterThirteen { get; set; }
        public string[] ParameterFourteen { get; set; }
        public string[] ParameterFifteen { get; set; }
        public string[] ParameterSixteen { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}