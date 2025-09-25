using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Models
{
    public class RoomStatusSummary
    {
        public int AvailableCount { get; set; }   // Số phòng trống
        public int BookedCount { get; set; }      // Số phòng đã đặt
        public int OccupiedCount { get; set; }    // Số phòng đang thuê
        public int DirtyCount { get; set; }       // Số phòng cần dọn
    }
}
