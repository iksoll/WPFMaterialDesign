using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace НикитенкоWPF2.Pages
{
    public partial class MainPage : Page
    {
        public Doctor CurrentDoctor { get; set; }
        public ObservableCollection<Patient> Patients { get; set; } = new();
        public Patient? SelectedPatient { get; set; }

        public MainPage(Doctor doctor)
        {
            InitializeComponent();
            CurrentDoctor = doctor;
            LoadPatients();
            DataContext = this;
        }

        private void LoadPatients()
        {
            string jsonPath = "JSON";
            if (!Directory.Exists(jsonPath)) return;

            foreach (string file in Directory.GetFiles(jsonPath, "P_*.json"))
            {
                try
                {
                    string json = File.ReadAllText(file);
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var patient = JsonSerializer.Deserialize<Patient>(json, options);
                    if (patient != null)
                        Patients.Add(patient);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке пациента из {file}: {ex.Message}");
                }
            }
        }

        private void CreatePatientButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CreatePatient(CurrentDoctor, Patients));
        }

        private void StartAppointmentButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient == null)
            {
                MessageBox.Show("Выберите пациента");
                return;
            }
            NavigationService.Navigate(new History(CurrentDoctor, SelectedPatient, Patients));
        }

        private void EditPatientButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient == null)
            {
                MessageBox.Show("Выберите пациента");
                return;
            }
            NavigationService.Navigate(new ChangePatient(CurrentDoctor, SelectedPatient, Patients));
        }

        private void DeletePatientButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient == null)
            {
                MessageBox.Show("Пользователь не выбран");
                return;
            }
            bool confirm = MessageBox.Show("Вы действительно хотите удалить запись?", "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
                ) == MessageBoxResult.Yes;
            if (confirm)
            {
                Patients.Remove(SelectedPatient);
            }

        }
    }
}
