using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int RoomId { get; set; }
        public int CustomerId { get; set; }
        public string CheckInTime { get; set; }
        public string CheckOutTime { get; set; }
        public string ActualCheckOutTime { get; set; }
        public string Status { get; set; }
    }
}
