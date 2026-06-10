using System;
using System.Collections.Generic;
using System.Text;

namespace Retail.ERP.Domain.Entities
{
    public class Response<T>
    {
        public T Data { get; set; }
        public int Status { get; set; }
    }

    public class ResponseDTO
    {
        public string Status { get; set; }
        public string Serieal { get; set; }
    }
}
