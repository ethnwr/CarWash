using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;

namespace CarWashApp
{
    public partial class MainWindow : Window
    {
        private CarWashContext _context;

        public MainWindow()
        {
            try
            {
                InitializeComponent();
                _context = new CarWashContext();

                // Проверяем подключение и создаем базу если нужно
                _context.Database.CreateIfNotExists();

                LoadData();
                dpDate.SelectedDate = DateTime.Today;

                MessageBox.Show("Подключение к базе данных успешно!", "Успех",
                              MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных: {ex.Message}\n\n" +
                              "Проверьте:\n" +
                              "1. Запущен ли SQL Server Express\n" +
                              "2. Существует ли база данных CarWashes\n" +
                              "3. Правильность имени сервера",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadData()
        {
            _context.CarWashes.Load();
            _context.Services.Load();
            _context.Bookings.Include(b => b.CarWash).Include(b => b.Service).Load();

            dgCarWashes.ItemsSource = _context.CarWashes.Local;
            dgServices.ItemsSource = _context.Services.Local;
            dgBookings.ItemsSource = _context.Bookings.Local;

            cmbCarWash.ItemsSource = _context.CarWashes.Local;
            cmbService.ItemsSource = _context.Services.Local;

            if (cmbCarWash.Items.Count > 0) cmbCarWash.SelectedIndex = 0;
            if (cmbService.Items.Count > 0) cmbService.SelectedIndex = 0;
        }

        private void AddCarWash_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCarWashName.Text)) return;

            var carWash = new CarWash
            {
                Name = txtCarWashName.Text,
                Address = txtCarWashAddress.Text
            };

            _context.CarWashes.Add(carWash);
            _context.SaveChanges();
            LoadData();

            txtCarWashName.Clear();
            txtCarWashAddress.Clear();
        }

        private void DeleteCarWash_Click(object sender, RoutedEventArgs e)
        {
            if (((System.Windows.Controls.Button)sender).Tag is int id)
            {
                var carWash = _context.CarWashes.Find(id);
                if (carWash != null)
                {
                    _context.CarWashes.Remove(carWash);
                    _context.SaveChanges();
                    LoadData();
                }
            }
        }

        private void AddService_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtServiceName.Text) || !int.TryParse(txtServicePrice.Text, out int price)) return;

            var service = new Service
            {
                Name = txtServiceName.Text,
                Price = price
            };

            _context.Services.Add(service);
            _context.SaveChanges();
            LoadData();

            txtServiceName.Clear();
            txtServicePrice.Clear();
        }

        private void DeleteService_Click(object sender, RoutedEventArgs e)
        {
            if (((System.Windows.Controls.Button)sender).Tag is int id)
            {
                var service = _context.Services.Find(id);
                if (service != null)
                {
                    _context.Services.Remove(service);
                    _context.SaveChanges();
                    LoadData();
                }
            }
        }

        private void AddBooking_Click(object sender, RoutedEventArgs e)
        {
            if (cmbCarWash.SelectedItem is CarWash carWash &&
                cmbService.SelectedItem is Service service &&
                !string.IsNullOrWhiteSpace(txtClientName.Text) &&
                dpDate.SelectedDate.HasValue)
            {
                var booking = new Booking
                {
                    CarWashId = carWash.Id,
                    ServiceId = service.Id,
                    ClientName = txtClientName.Text,
                    CarNumber = txtCarNumber.Text,
                    BookingDate = dpDate.SelectedDate.Value
                };

                _context.Bookings.Add(booking);
                _context.SaveChanges();
                LoadData();

                txtClientName.Clear();
                txtCarNumber.Clear();
            }
        }

        private void DeleteBooking_Click(object sender, RoutedEventArgs e)
        {
            if (((System.Windows.Controls.Button)sender).Tag is int id)
            {
                var booking = _context.Bookings.Find(id);
                if (booking != null)
                {
                    _context.Bookings.Remove(booking);
                    _context.SaveChanges();
                    LoadData();
                }
            }
        }
    }

    public class CarWash
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public virtual System.Collections.Generic.ICollection<Booking> Bookings { get; set; }
    }

    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Price { get; set; }
        public virtual System.Collections.Generic.ICollection<Booking> Bookings { get; set; }
    }

    public class Booking
    {
        public int Id { get; set; }
        public int CarWashId { get; set; }
        public int ServiceId { get; set; }
        public string ClientName { get; set; }
        public string CarNumber { get; set; }
        public DateTime BookingDate { get; set; }

        public virtual CarWash CarWash { get; set; }
        public virtual Service Service { get; set; }
    }

    public class CarWashContext : DbContext
    {
        public CarWashContext() : base("name=CarWashConnection") { }

        public DbSet<CarWash> CarWashes { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Booking> Bookings { get; set; }
    }
}