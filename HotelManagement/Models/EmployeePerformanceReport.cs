using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Models
{
    public class EmployeePerformanceReport
    {
        public string EmployeeName { get; set; }
        public int InvoiceCount { get; set; }
        public double TotalHandledAmount { get; set; }
    }

}
