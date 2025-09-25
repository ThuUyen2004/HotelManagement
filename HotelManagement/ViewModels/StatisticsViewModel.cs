using LiveCharts;
using LiveCharts.Wpf;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.SQLite;
using System.IO;
using System.Windows;

namespace HotelManagement.ViewModels
{
    public class StatisticsViewModel : INotifyPropertyChanged
    {
        private readonly string connectionString =
            $"Data Source={Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hotel.db")};Version=3;";

        // Chart
        public SeriesCollection RevenueSeries { get; set; }
        public ObservableCollection<string> Labels { get; set; }
        public Func<double, string> YFormatter { get; set; }

        private string _selectedPeriodType = "Tháng";
        public string SelectedPeriodType
        {
            get => _selectedPeriodType;
            set
            {
                if (_selectedPeriodType != value)
                {
                    _selectedPeriodType = value;
                    OnPropertyChanged(nameof(SelectedPeriodType));
                    LoadRevenueChart();
                }
            }
        }
        private double _totalRevenueThisMonth;
        public double TotalRevenueThisMonth
        {
            get => _totalRevenueThisMonth;
            set
            {
                _totalRevenueThisMonth = value;
                OnPropertyChanged(nameof(TotalRevenueThisMonth));
            }
        }

        private DateTime _selectedDate = DateTime.Today;
        public DateTime SelectedDate
        {
            get => _selectedDate;
            set
            {
                if (_selectedDate != value)
                {
                    _selectedDate = value;
                    OnPropertyChanged(nameof(SelectedDate));
                    LoadRevenueChart();
                    LoadRoomStatus();
                    LoadSummaryStats();
                    LoadTotalRevenueThisMonth(); // <- Thêm dòng này
                }
            }
        }


        private RoomStatusSummary _roomSummary = new RoomStatusSummary();
        public RoomStatusSummary RoomSummary
        {
            get => _roomSummary;
            set
            {
                _roomSummary = value;
                OnPropertyChanged(nameof(RoomSummary));
            }
        }

        private double _occupancyRate;
        public double OccupancyRate
        {
            get => _occupancyRate;
            set
            {
                _occupancyRate = value;
                OnPropertyChanged(nameof(OccupancyRate));
            }
        }

        private int _customerCountThisMonth;
        public int CustomerCountThisMonth
        {
            get => _customerCountThisMonth;
            set
            {
                _customerCountThisMonth = value;
                OnPropertyChanged(nameof(CustomerCountThisMonth));
            }
        }

        private int _totalInvoiceCount;
        public int TotalInvoiceCount
        {
            get => _totalInvoiceCount;
            set
            {
                _totalInvoiceCount = value;
                OnPropertyChanged(nameof(TotalInvoiceCount));
            }
        }

        private double _averageInvoiceAmount;
        public double AverageInvoiceAmount
        {
            get => _averageInvoiceAmount;
            set
            {
                _averageInvoiceAmount = value;
                OnPropertyChanged(nameof(AverageInvoiceAmount));
            }
        }


        private void LoadRevenueChart()
        {
            RevenueSeries.Clear();
            Labels.Clear();

            var current = new ChartValues<double>();
            var previous = new ChartValues<double>();

            ObservableCollection<string> currentLabels;

            double[] currentData;
            double[] previousData;

            if (SelectedPeriodType == "Tháng")
            {
                int days = DateTime.DaysInMonth(SelectedDate.Year, SelectedDate.Month);
                currentData = new double[days];
                previousData = new double[days];

                DateTime currentStart = new DateTime(SelectedDate.Year, SelectedDate.Month, 1);
                DateTime previousStart = currentStart.AddMonths(-1);

                LoadRevenueByDay(currentStart, currentData);
                LoadRevenueByDay(previousStart, previousData);

                currentLabels = new ObservableCollection<string>();
                for (int i = 1; i <= days; i++)
                    currentLabels.Add(i.ToString());
            }
            else // tuần
            {
                DateTime startOfWeek = SelectedDate.AddDays(-(int)SelectedDate.DayOfWeek);
                DateTime previousWeek = startOfWeek.AddDays(-7);

                currentData = new double[7];
                previousData = new double[7];

                LoadRevenueByDay(startOfWeek, currentData);
                LoadRevenueByDay(previousWeek, previousData);

                currentLabels = new ObservableCollection<string> { "CN", "T2", "T3", "T4", "T5", "T6", "T7" };
            }

            for (int i = 0; i < currentData.Length; i++)
            {
                current.Add(currentData[i]);
                previous.Add(previousData[i]);
            }

            Labels = currentLabels;

            RevenueSeries.Add(new ColumnSeries { Title = "Hiện tại", Values = current });
            RevenueSeries.Add(new ColumnSeries { Title = "Kỳ trước", Values = previous });

            OnPropertyChanged(nameof(RevenueSeries));
            OnPropertyChanged(nameof(Labels));
        }

        private void LoadRevenueByDay(DateTime startDate, double[] resultArray)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
            SELECT DATE(invoice_date), SUM(total_amount)
            FROM Invoices
            WHERE DATE(invoice_date) >= @start AND DATE(invoice_date) < @end
            GROUP BY DATE(invoice_date);";

                using (var cmd = new SQLiteCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@start", startDate.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@end", startDate.AddDays(resultArray.Length).ToString("yyyy-MM-dd"));

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DateTime date = DateTime.Parse(reader.GetString(0));
                            double amount = reader.GetDouble(1);

                            int idx = (date - startDate).Days;
                            if (idx >= 0 && idx < resultArray.Length)
                                resultArray[idx] = amount;
                        }
                    }
                }
            }
        }
        private void LoadTotalRevenueThisMonth()
        {
            try
            {
                int selectedMonth = SelectedDate.Month;
                int selectedYear = SelectedDate.Year;

                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string sql = @"
                SELECT SUM(total_amount)
                FROM Invoices
                WHERE strftime('%m', invoice_date) = @month
                  AND strftime('%Y', invoice_date) = @year";

                    using (var cmd = new SQLiteCommand(sql, connection))
                    {
                        // Định dạng tháng về dạng 2 chữ số: "01", "02", ..., "12"
                        cmd.Parameters.AddWithValue("@month", selectedMonth.ToString("D2"));
                        cmd.Parameters.AddWithValue("@year", selectedYear.ToString());

                        object result = cmd.ExecuteScalar();
                        TotalRevenueThisMonth = result != DBNull.Value ? Convert.ToDouble(result) : 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tính tổng doanh thu: " + ex.Message);
            }
        }

        private void LoadRoomStatus()
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string sql = @"
                SELECT 
                    SUM(CASE WHEN LOWER(status) = 'available' THEN 1 ELSE 0 END),
                    SUM(CASE WHEN LOWER(status) = 'booked' THEN 1 ELSE 0 END),
                    SUM(CASE WHEN LOWER(status) = 'occupied' THEN 1 ELSE 0 END),
                    SUM(CASE WHEN LOWER(status) = 'dirty' THEN 1 ELSE 0 END),
                    COUNT(*)
                FROM Rooms;";

                    using (var cmd = new SQLiteCommand(sql, connection))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                RoomSummary.AvailableCount = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                                RoomSummary.BookedCount = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                                RoomSummary.OccupiedCount = reader.IsDBNull(2) ? 0 : reader.GetInt32(2);
                                RoomSummary.DirtyCount = reader.IsDBNull(3) ? 0 : reader.GetInt32(3);
                                RoomSummary.TotalRooms = reader.IsDBNull(4) ? 0 : reader.GetInt32(4);

                                OccupancyRate = RoomSummary.TotalRooms == 0
                                    ? 0
                                    : (double)RoomSummary.OccupiedCount / RoomSummary.TotalRooms * 100;

                                
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu tình trạng phòng: " + ex.Message);
            }
        }

        private void LoadSummaryStats()
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    // Đếm khách trong tháng
                    string sqlCustomerCount = @"
                SELECT COUNT(DISTINCT customer_id)
                FROM Bookings
                WHERE strftime('%Y-%m', checkin_time) = @month;";

                    using (var cmdCust = new SQLiteCommand(sqlCustomerCount, connection))
                    {
                        cmdCust.Parameters.AddWithValue("@month", SelectedDate.ToString("yyyy-MM"));
                        CustomerCountThisMonth = Convert.ToInt32(cmdCust.ExecuteScalar());
                    }

                    // Tổng số hóa đơn & trung bình hóa đơn
                    string sqlInvoiceCount = @"
                SELECT COUNT(*), AVG(total_amount)
                FROM Invoices
                WHERE strftime('%Y-%m', invoice_date) = @month;";

                    using (var cmdInv = new SQLiteCommand(sqlInvoiceCount, connection))
                    {
                        cmdInv.Parameters.AddWithValue("@month", SelectedDate.ToString("yyyy-MM"));

                        using (var reader = cmdInv.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                TotalInvoiceCount = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                                AverageInvoiceAmount = reader.IsDBNull(1) ? 0 : reader.GetDouble(1);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu tổng hợp: " + ex.Message);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));

        public StatisticsViewModel()
        {
            RevenueSeries = new SeriesCollection();
            Labels = new ObservableCollection<string>();
            YFormatter = val => val.ToString("N0") + " đ";

            LoadRevenueChart();
            LoadRoomStatus();
            LoadSummaryStats();
            LoadTotalRevenueThisMonth(); // <- thêm dòng này
        }

    }

    public class RoomStatusSummary : INotifyPropertyChanged
    {
        private int _availableCount;
        public int AvailableCount
        {
            get => _availableCount;
            set { _availableCount = value; OnPropertyChanged(nameof(AvailableCount)); }
        }

        private int _bookedCount;
        public int BookedCount
        {
            get => _bookedCount;
            set { _bookedCount = value; OnPropertyChanged(nameof(BookedCount)); }
        }

        private int _occupiedCount;
        public int OccupiedCount
        {
            get => _occupiedCount;
            set { _occupiedCount = value; OnPropertyChanged(nameof(OccupiedCount)); }
        }

        private int _dirtyCount;
        public int DirtyCount
        {
            get => _dirtyCount;
            set { _dirtyCount = value; OnPropertyChanged(nameof(DirtyCount)); }
        }

        private int _totalRooms;
        public int TotalRooms
        {
            get => _totalRooms;
            set { _totalRooms = value; OnPropertyChanged(nameof(TotalRooms)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
