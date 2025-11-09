using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace НикитенкоWPF2.Pages
{
    public partial class ChangePatient : Page
    {
        private Doctor _currentDoctor;
        private Patient _originalPatient;
        private ObservableCollection<Patient> _patients;
        public Patient EditPatient { get; set; }

        public ChangePatient(Doctor doctor, Patient patient, ObservableCollection<Patient> patients)
        {
            InitializeComponent();
            _currentDoctor = doctor;
            _originalPatient = patient;
            _patients = patients;
            EditPatient = new()
            {
                Id = patient.Id,
                Name = patient.Name,
                LastName = patient.LastName,
                MiddleName = patient.MiddleName,
                Birthday = patient.Birthday,
                PhoneNumber = patient.PhoneNumber,
                AppointmentStories = new(patient.AppointmentStories)
            };
            DataContext = this;
        }

        private void UpdatePatient_Click(object sender, RoutedEventArgs e)
        {
            if (Validation.GetHasError(NameBox) || Validation.GetHasError(LastNameBox))
                return;

            _originalPatient.Name = EditPatient.Name;
            _originalPatient.LastName = EditPatient.LastName;
            _originalPatient.MiddleName = EditPatient.MiddleName;
            _originalPatient.Birthday = EditPatient.Birthday;
            _originalPatient.PhoneNumber = EditPatient.PhoneNumber;

            string json = JsonSerializer.Serialize(_originalPatient, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText($"JSON/P_{_originalPatient.Id:D7}.json", json);

            MessageBox.Show("Данные обновлены");
            NavigationService.GoBack();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}