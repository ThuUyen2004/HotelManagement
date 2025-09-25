using HotelManagement.Models;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.SQLite;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

// Version 7.4: Hide Thêm, Sửa, Xóa buttons for 'receptionist' role
namespace HotelManagement.ViewModels
{
    public class SurchargeViewModel : INotifyPropertyChanged
    {
        private readonly string connectionString = $"Data Source={System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hotel.db")};Version=3;";
        private readonly string _role;
        public string Role => _role; // Property for binding in XAML

        public ObservableCollection<SurchargeItem> SurchargeItems { get; set; } = new ObservableCollection<SurchargeItem>();

        private bool _isAddSurchargeVisible;
        public bool IsAddSurchargeVisible
        {
            get => _isAddSurchargeVisible;
            set { _isAddSurchargeVisible = value; OnPropertyChanged(); }
        }

        private bool _isEditFormVisible;
        public bool IsEditFormVisible
        {
            get => _isEditFormVisible;
            set { _isEditFormVisible = value; OnPropertyChanged(); }
        }

        public string NewSurchargeName { get; set; }
        public double NewAmount { get; set; }

        private SurchargeItem _editedSurchargeItem;
        public SurchargeItem EditedSurchargeItem
        {
            get => _editedSurchargeItem;
            set { _editedSurchargeItem = value; OnPropertyChanged(); }
        }

        public ICommand ToggleAddFormCommand { get; }
        public ICommand AddSurchargeCommand { get; }
        public ICommand DeleteSurchargeCommand { get; }
        public ICommand EditSurchargeCommand { get; }
        public ICommand SaveEditCommand { get; }
        public ICommand CancelEditCommand { get; }
        public ICommand CancelAddCommand { get; }
        public bool IsSelected { get; internal set; }
        public int Price { get; internal set; }

        public SurchargeViewModel()
        {
            LoadSurchargeItemsFromDatabase();

            ToggleAddFormCommand = new RelayCommand(_ => ToggleAddForm());
            AddSurchargeCommand = new RelayCommand(_ => AddSurcharge());
            DeleteSurchargeCommand = new RelayCommand(DeleteSurcharge);
            EditSurchargeCommand = new RelayCommand(EditSurcharge);
            SaveEditCommand = new RelayCommand(_ => SaveEdit());
            CancelEditCommand = new RelayCommand(_ => CancelEdit());
            CancelAddCommand = new RelayCommand(_ => CancelAdd());
        }

        public SurchargeViewModel(string role) : this()
        {
            _role = role;
        }

        private void LoadSurchargeItemsFromDatabase()
        {
            SurchargeItems.Clear();
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new SQLiteCommand("SELECT id, name, amount FROM SurchargeItems", conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            SurchargeItems.Add(new SurchargeItem
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Amount = reader.GetDouble(2)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu phụ thu: {ex.Message}\n{ex.StackTrace}");
            }
        }

        public void ToggleAddForm()
        {
            IsAddSurchargeVisible = !IsAddSurchargeVisible;
            IsEditFormVisible = false;
        }

        private void AddSurcharge()
        {
            if (string.IsNullOrWhiteSpace(NewSurchargeName)) return;

            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new SQLiteCommand("INSERT INTO SurchargeItems (name, amount) VALUES (@Name, @Amount)", conn);
                    cmd.Parameters.AddWithValue("@Name", NewSurchargeName);
                    cmd.Parameters.AddWithValue("@Amount", NewAmount);
                    cmd.ExecuteNonQuery();
                }

                LoadSurchargeItemsFromDatabase();

                NewSurchargeName = string.Empty;
                NewAmount = 0;
                OnPropertyChanged(nameof(NewSurchargeName));
                OnPropertyChanged(nameof(NewAmount));

                IsAddSurchargeVisible = false;
                MessageBox.Show("Thêm phụ thu thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm phụ thu: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteSurcharge(object obj)
        {
            if (obj is SurchargeItem surcharge)
            {
                var result = MessageBox.Show($"Bạn có chắc muốn xóa phụ thu '{surcharge.Name}'?", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (var conn = new SQLiteConnection(connectionString))
                        {
                            conn.Open();
                            var cmd = new SQLiteCommand("DELETE FROM SurchargeItems WHERE id = @Id", conn);
                            cmd.Parameters.AddWithValue("@Id", surcharge.Id);
                            cmd.ExecuteNonQuery();
                        }

                        LoadSurchargeItemsFromDatabase();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi xóa phụ thu: {ex.Message}");
                    }
                }
            }
        }

        private void EditSurcharge(object obj)
        {
            if (obj is SurchargeItem surcharge)
            {
                EditedSurchargeItem = new SurchargeItem
                {
                    Id = surcharge.Id,
                    Name = surcharge.Name,
                    Amount = surcharge.Amount
                };

                IsAddSurchargeVisible = false;
                IsEditFormVisible = true;

                OnPropertyChanged(nameof(IsEditFormVisible));
                OnPropertyChanged(nameof(EditedSurchargeItem));
            }
        }

        private void SaveEdit()
        {
            if (EditedSurchargeItem != null)
            {
                try
                {
                    using (var conn = new SQLiteConnection(connectionString))
                    {
                        conn.Open();
                        var cmd = new SQLiteCommand("UPDATE SurchargeItems SET name = @Name, amount = @Amount WHERE id = @Id", conn);
                        cmd.Parameters.AddWithValue("@Name", EditedSurchargeItem.Name);
                        cmd.Parameters.AddWithValue("@Amount", EditedSurchargeItem.Amount);
                        cmd.Parameters.AddWithValue("@Id", EditedSurchargeItem.Id);
                        cmd.ExecuteNonQuery();
                    }

                    LoadSurchargeItemsFromDatabase();
                    IsEditFormVisible = false;
                    EditedSurchargeItem = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi lưu chỉnh sửa: {ex.Message}");
                }
            }
        }

        private void CancelEdit()
        {
            IsEditFormVisible = false;
            EditedSurchargeItem = null;
            OnPropertyChanged(nameof(EditedSurchargeItem));
        }

        private void CancelAdd()
        {
            NewSurchargeName = string.Empty;
            NewAmount = 0;
            OnPropertyChanged(nameof(NewSurchargeName));
            OnPropertyChanged(nameof(NewAmount));
            IsAddSurchargeVisible = false;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}