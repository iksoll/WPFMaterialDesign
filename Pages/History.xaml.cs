using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace НикитенкоWPF2.Pages
{
    public partial class History : Page
    {
        public Doctor CurrentDoctor { get; set; }
        public Patient CurrentPatient { get; set; }
        public ObservableCollection<Patient> Patients { get; set; }
        public Patient.Appointment NewAppointment { get; set; } = new();

        public string DaysInfo => CurrentPatient.GetDaysSinceLastAppointment();

        public History(Doctor doctor, Patient patient, ObservableCollection<Patient> patients)
        {
            InitializeComponent();
            CurrentDoctor = doctor;
            CurrentPatient = patient;
            Patients = patients;
            DataContext = this;
        }

        private void SaveAppointmentButton_Click(object sender, RoutedEventArgs e)
        {
            if (Validation.GetHasError(DateBox) || Validation.GetHasError(DiagnosisBox))
                return;

            NewAppointment.DoctorId = CurrentDoctor.Id;
            CurrentPatient.AppointmentStories.Add(NewAppointment);

            Directory.CreateDirectory("JSON");
            string json = JsonSerializer.Serialize(CurrentPatient, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText($"JSON/P_{CurrentPatient.Id:D7}.json", json);

            MessageBox.Show("Приём сохранён");
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void DateBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}