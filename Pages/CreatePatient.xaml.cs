using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace НикитенкоWPF2.Pages
{
    public partial class CreatePatient : Page
    {
        private Doctor _currentDoctor;
        private ObservableCollection<Patient> _patients;
        public Patient NewPatient { get; set; } = new();

        public CreatePatient(Doctor doctor, ObservableCollection<Patient> patients)
        {
            InitializeComponent();
            _currentDoctor = doctor;
            _patients = patients;
            DataContext = this;
        }

        private void AddPatient_Click(object sender, RoutedEventArgs e)
        {
            if (Validation.GetHasError(NameBox) ||
                Validation.GetHasError(LastNameBox) ||
                Validation.GetHasError(PhoneBox))
                return;

            var random = new Random();
            int id;
            do
            {
                id = random.Next(1000000, 10000000);
            } while (File.Exists($"JSON/P_{id:D7}.json"));

            NewPatient.Id = id;
            Directory.CreateDirectory("JSON");
            string json = JsonSerializer.Serialize(NewPatient, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText($"JSON/P_{id:D7}.json", json);

            _patients.Add(new Patient
            {
                Id = NewPatient.Id,
                Name = NewPatient.Name,
                LastName = NewPatient.LastName,
                MiddleName = NewPatient.MiddleName,
                Birthday = NewPatient.Birthday,
                PhoneNumber = NewPatient.PhoneNumber,
                AppointmentStories = new()
            });

            MessageBox.Show($"Пациент добавлен! ID: {id}");
            NavigationService.GoBack();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}