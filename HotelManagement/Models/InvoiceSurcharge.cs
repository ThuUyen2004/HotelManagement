using System;

namespace HotelManagement.Models
{
    public class InvoiceSurcharge
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public int SurchargeItemId { get; set; }
    }
}
