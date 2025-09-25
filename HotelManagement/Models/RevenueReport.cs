using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Models
{
    public class RevenueReport
    {
        public DateTime Period { get; set; }          // Ngày, tháng hoặc quý
        public double TotalRevenue { get; set; }      // Tổng doanh thu
        public int InvoiceCount { get; set; }         // Số lượng hóa đơn
    }
}
