using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace НикитенкоWPF2.Pages
{
    public partial class Autorization : Page
    {
        public string LoginId { get; set; } = "";

        public Autorization()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void LoginDoctor_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(LoginId, out int doctorId))
            {
                MessageBox.Show("Введите ID", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string password = PasswordBox?.Password ?? "";

            string filePath = $"JSON/D_{doctorId:D5}.json";
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var doctor = JsonSerializer.Deserialize<Doctor>(json, options);

                if (doctor?.Password == password)
                {
                    MessageBox.Show($"Добро пожаловать, {doctor.Name}!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    NavigationService.Navigate(new MainPage(doctor));
                }
                else
                {
                    MessageBox.Show("Неверный пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Врач не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Registration());
        }
    }
}