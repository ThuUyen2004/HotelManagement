using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Models
{
    public class RoomType
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double PriceHour { get; set; }
        public double PriceDay { get; set; }
    }

}
