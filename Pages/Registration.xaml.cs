using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace НикитенкоWPF2.Pages
{
    /// <summary>
    /// Логика взаимодействия для Registration.xaml
    /// </summary>
    public partial class Registration : Page
    {
        public Doctor NewDoctor { get; set; } = new Doctor();
        public string RegisterPassword { get; set; } = "";
        public string RegisterConfirmPassword { get; set; } = "";

        public Registration()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string password = PasswordBox.Password; 
            string confirm = ConfirmBox.Password;  

            var random = new Random();
            int id;
            do
            {
                id = random.Next(10000, 100000);
            } while (File.Exists($"JSON/D_{id:D5}.json"));

            NewDoctor.Id = id;
            NewDoctor.Password = password;

            string json = JsonSerializer.Serialize(NewDoctor, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText($"JSON/D_{id:D5}.json", json);

            MessageBox.Show($"Врач зарегистрирован! ID: {id}");
            NewDoctor = new Doctor();
        }

        private void AutorizationButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Autorization());
        }
    }
}
