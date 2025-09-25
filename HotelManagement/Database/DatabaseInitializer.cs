using System;
using System.IO;
using System.Data.SQLite;
using System.Windows;

namespace HotelManagement.Database
{
    public class DatabaseInitializer
    {
        // Đường dẫn tuyệt đối đến file database nằm cùng thư mục với file exe
        private static readonly string DbFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hotel.db");

        public static void InitializeDatabase()
        {
            // Nếu file đã tồn tại => không làm gì cả
            if (File.Exists(DbFile)) return;

            try
            {
                // Tạo mới file database
                SQLiteConnection.CreateFile(DbFile);

                using (var connection = new SQLiteConnection($"Data Source={DbFile};Version=3;"))
                {
                    connection.Open();

                    string sql = @"
                        CREATE TABLE Users (
                            id INTEGER PRIMARY KEY AUTOINCREMENT,
                            username TEXT NOT NULL UNIQUE,
                            password TEXT NOT NULL,
                            role TEXT CHECK(role IN ('admin', 'receptionist')) NOT NULL,
                            full_name TEXT
                        );
                        INSERT INTO Users (username, password, role, full_name)
                        VALUES 
                        ('admin', 'admin123', 'admin', 'Administrator'),
                        ('nv01', '123456', 'receptionist', 'Nguyễn Văn A');

                        CREATE TABLE RoomTypes (
                            id INTEGER PRIMARY KEY AUTOINCREMENT,
                            name TEXT NOT NULL,
                            price_hour REAL NOT NULL,
                            price_day REAL NOT NULL
                                                );
                        CREATE TABLE SurchargeItems (
                            id INTEGER PRIMARY KEY AUTOINCREMENT,
                            name TEXT NOT NULL,
                            amount REAL NOT NULL
                        );



                        CREATE TABLE InvoiceSurcharges (
                            id INTEGER PRIMARY KEY AUTOINCREMENT,
                            invoice_id INTEGER NOT NULL,
                            surcharge_item_id INTEGER NOT NULL,
                            FOREIGN KEY (invoice_id) REFERENCES Invoices(id),
                            FOREIGN KEY (surcharge_item_id) REFERENCES SurchargeItems(id)
                        );
                                                CREATE TABLE Rooms (
                            id INTEGER PRIMARY KEY AUTOINCREMENT,
                            room_number TEXT NOT NULL UNIQUE,
                            type_id INTEGER NOT NULL,
                            status TEXT CHECK(status IN ('available', 'booked', 'occupied', 'dirty')) DEFAULT 'available',
                            FOREIGN KEY (type_id) REFERENCES RoomTypes(id)
                        );

                        CREATE TABLE Customers (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        name TEXT NOT NULL,
                        id_number TEXT,
                        phone TEXT,
                        email TEXT,
                        address TEXT,
                        note TEXT
                    );


                        CREATE TABLE Bookings (
                            id INTEGER PRIMARY KEY AUTOINCREMENT,
                            room_id INTEGER NOT NULL,
                            customer_id INTEGER NOT NULL,
                            checkin_time TEXT NOT NULL,
                            checkout_time TEXT NOT NULL,
                            actual_checkout_time TEXT,
                            status TEXT CHECK(status IN ('booked', 'checked_in', 'checked_out')) DEFAULT 'booked',
                            FOREIGN KEY (room_id) REFERENCES Rooms(id),
                            FOREIGN KEY (customer_id) REFERENCES Customers(id)
                        );

                        CREATE TABLE Invoices (
                            id INTEGER PRIMARY KEY AUTOINCREMENT,
                            booking_id INTEGER NOT NULL,
                            invoice_date TEXT NOT NULL,
                            base_price REAL NOT NULL,
                            surcharge REAL DEFAULT 0,
                            discount REAL DEFAULT 0,
                            total_amount REAL NOT NULL,
                            issued_by INTEGER NOT NULL,
                            FOREIGN KEY (booking_id) REFERENCES Bookings(id),
                            FOREIGN KEY (issued_by) REFERENCES Users(id)
                        );
                    ";

                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("Khởi tạo cơ sở dữ liệu thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tạo database: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }


}
