using HotelManagement.Database;
using Syncfusion.Licensing;
using System;
using System.Windows;

namespace HotelManagement
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // Đăng ký license Syncfusion
            SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjHTQxAR8/V1NNaF5cXmBCeEx0WmFZfVtgdl9HZlZTTWYuP1ZhSXxWdkBjWn9ccXJWQmVZUUB9XUs=");

            // Gọi phương thức khởi tạo CSDL nếu chưa có
            DatabaseInitializer.InitializeDatabase();

            // Gọi phương thức mặc định
            base.OnStartup(e);
        }
    }
}
