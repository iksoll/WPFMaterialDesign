using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

public class Patient : INotifyPropertyChanged
{
    private string _name = "";
    private string _lastName = "";
    private string _middleName = "";
    private DateTime _birthday = DateTime.Today;
    private string _phoneNumber = "";
    private ObservableCollection<Appointment> _appointmentStories = new();
    private int _id;

    public string Name
    {
        get => _name;
        set { if (_name != value) { _name = value; OnPropertyChanged(); } }
    }

    public string LastName
    {
        get => _lastName;
        set { if (_lastName != value) { _lastName = value; OnPropertyChanged(); } }
    }

    public string MiddleName
    {
        get => _middleName;
        set { if (_middleName != value) { _middleName = value; OnPropertyChanged(); } }
    }

    public DateTime Birthday
    {
        get => _birthday;
        set
        {
            if (_birthday != value)
            {
                _birthday = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Age));
                OnPropertyChanged(nameof(IsAdultText));
            }
        }
    }

    public string PhoneNumber
    {
        get => _phoneNumber;
        set { if (_phoneNumber != value) { _phoneNumber = value; OnPropertyChanged(); } }
    }

    public ObservableCollection<Appointment> AppointmentStories
    {
        get => _appointmentStories;
        set { _appointmentStories = value; OnPropertyChanged(); }
    }

    public int Id
    {
        get => _id;
        set { if (_id != value) { _id = value; OnPropertyChanged(); } }
    }

    public int Age
    {
        get
        {
            var today = DateTime.Today;
            var age = today.Year - Birthday.Year;
            if (today < Birthday.AddYears(age)) age--;
            return age;
        }
    }

    public string IsAdultText => Age >= 18 ? "Совершеннолетний" : "Несовершеннолетний";

    public string GetDaysSinceLastAppointment()
    {
        if (AppointmentStories.Count == 0)
            return "Первый приём в клинике";

        DateTime lastDate = DateTime.MinValue;
        foreach (var appt in AppointmentStories)
        {
            if (DateTime.TryParse(appt.Date, out var d) && d > lastDate)
                lastDate = d;
        }

        if (lastDate == DateTime.MinValue)
            return "Первый приём в клинике";

        int days = (DateTime.Today - lastDate.Date).Days;
        return days == 0 ? "Сегодня" : $"{days} дн. назад";
    }

    public Patient()
    {
        AppointmentStories = new ObservableCollection<Appointment>();
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string propertyName = "") =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    public class Appointment
    {
        [JsonPropertyName("date")]
        public string Date { get; set; } = "";

        [JsonPropertyName("doctor_id")]
        public int DoctorId { get; set; }

        [JsonPropertyName("Diagnosis")]
        public string Diagnosis { get; set; } = "";

        [JsonPropertyName("Recommendations")]
        public string Recommendations { get; set; } = "";
    }
}