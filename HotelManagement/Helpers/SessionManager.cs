using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Helpers
{
    public static class SessionManager
    {
        // Thuộc tính lưu role hiện tại, ví dụ: "admin" hoặc "receptionist"
        public static string CurrentUserRole { get; set; } = "admin";

        // Bạn có thể mở rộng thêm nếu cần
        public static string CurrentUserName { get; set; }
        public static int CurrentUserId { get; set; }
    }
}

