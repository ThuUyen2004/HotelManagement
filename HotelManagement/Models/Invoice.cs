using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Models
{
    public class Invoice
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public string InvoiceDate { get; set; }
        public double BasePrice { get; set; }
        public double Surcharge { get; set; }
        public double Discount { get; set; }
        public double TotalAmount { get; set; }
        public int IssuedBy { get; set; }

        public string PaymentMethod { get; set; } // Thêm thuộc tính này
    }
}
