using System.ComponentModel;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Doctor Doctor = new Doctor();
        Doctor Doctor1=new Doctor();
        Patient Patient = new Patient();
        AuthorisationDoctor a =new AuthorisationDoctor();
        AuthorisationDoctor a1 = new AuthorisationDoctor();
        Patient Patient1 = new Patient();
        AuthorisationDoctor a2 = new AuthorisationDoctor();
        public MainWindow()
        {
            InitializeComponent();

            if (!Directory.Exists("Doctor"))
                Directory.CreateDirectory("Doctor");

            if (!Directory.Exists("Patient"))
                Directory.CreateDirectory("Patient");

            UpdateCount();


            Registration.DataContext = Doctor;
            Authorisationn.DataContext = a;
            AddPatient.DataContext = Patient;
            Search.DataContext = a1;
        }
        public void UpdateCount()
        {
            a2.ID = Directory.GetFiles("Doctor").Length.ToString();
            a2.Password = Directory.GetFiles("Patient").Length.ToString();
            Count.DataContext = a2;
        }
        public class AuthorisationDoctor:INotifyPropertyChanged
        {
            public event PropertyChangedEventHandler? PropertyChanged;
            protected void OnPropertyChanged([CallerMemberName] string? propName = null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
            }
            private string _id;
            public string ID
            {
                get => _id;
                set
                {
                    if (value != _id)
                    {
                        _id = value;
                        OnPropertyChanged();
                    }
                }
            }

            private string _password;
            public string Password
            {
                get => _password;
                set
                {
                    if (value != _id)
                    {
                        _password = value;
                        OnPropertyChanged();
                    }
                }
            }
        }
        private void Registration_Click(object sender, RoutedEventArgs e)
        {
            if (Doctor.Name == "" || Doctor.LastName == "" || Doctor.MiddleName == "" || Doctor.Name == "" || Doctor.Specialization == "" || Doctor.Password == "" || Doctor.SecondPassword == "")
            {
                MessageBox.Show("Не все поля заполнены!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                if (Doctor.Password != Doctor.SecondPassword)
                {
                    MessageBox.Show("Пароли должны совпадать!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    int count = Directory.GetFiles("Doctor").Length;
                    string fileName = $"Doctor\\D_{count.ToString("D5")}.json";
                    var options = new JsonSerializerOptions { WriteIndented = true };
                    string json = JsonSerializer.Serialize(Doctor, options);
                    File.WriteAllText(fileName, json);
                    MessageBox.Show($"Регистрация завершена Ваш логин D_{count.ToString("D5")}");
                }
            }
            UpdateCount();

        }

        private void Authorisation_Click(object sender, RoutedEventArgs e)
        {
            string fileName= $"Doctor\\D_{a.ID}.json";
            if(a.ID==""||a.Password=="")
            {
                MessageBox.Show("Не все поля заполнены!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!File.Exists(fileName))
            {
                MessageBox.Show("Не правильный логин или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var json = File.ReadAllText(fileName);
            if(JsonSerializer.Deserialize<Doctor>(json).Password != a.Password)
            {
                MessageBox.Show("Не правильный логин или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            Doctor1= JsonSerializer.Deserialize<Doctor>(json);
            Info.DataContext = Doctor1;
        }

        private void AddPatient_Click(object sender, RoutedEventArgs e)
        {
            if (Doctor1.LastName == null)
            {
                MessageBox.Show("Сначала войдите в аккаунт!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (Patient.Name == "" || Patient.LastName == "" || Patient.MiddleName == "" || Patient.Name == "" || Patient.Birthday == "" || Patient.LastAppointment == "")
            {
                MessageBox.Show("Не все поля заполнены!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }     
            
                    int count = Directory.GetFiles("Patient").Length;
                    string fileName = $"Patient\\P_{count.ToString("D7")}.json";
                    var options = new JsonSerializerOptions { WriteIndented = true };
                    Patient.LastDoctor=Doctor1.Name.ToString()+" "+Doctor1.LastName.ToString();
                    string json = JsonSerializer.Serialize(Patient, options);
                    File.WriteAllText(fileName, json);
                    MessageBox.Show($"Пациент добавлен P_{count.ToString("D7")}");
            UpdateCount();

        }

        private void SearchPatient_Click(object sender, RoutedEventArgs e)
        {
            if (Doctor1.LastName == null)
            {
                MessageBox.Show("Сначала войдите в аккаунт!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            string fileName = $"Patient\\P_{a1.ID}.json";
            if (a1.ID == "" )
            {
                MessageBox.Show("Введите идентификатор!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!File.Exists(fileName))
            {
                MessageBox.Show("Такого пользователя нет!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var json = File.ReadAllText(fileName);
           
            Patient1 = JsonSerializer.Deserialize<Patient>(json);
            Diagnoz.DataContext = Patient1;
            
            SavePatient.DataContext = Patient1;
        }

        private void SaveDiagnosis_Click(object sender, RoutedEventArgs e)
        {
            if (Doctor1.LastName == null)
            {
                MessageBox.Show("Сначала войдите в аккаунт!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            string fileName = $"Patient\\P_{a1.ID}.json";
            if (Patient1.Birthday == null)
            {
                MessageBox.Show("Выберите пациента!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(Patient1, options);
            File.WriteAllText(fileName, json);
        }

        private void SavePatient_Click(object sender, RoutedEventArgs e)
        {
            if (Doctor1.LastName == null)
            {
                MessageBox.Show("Сначала войдите в аккаунт!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            string fileName = $"Patient\\P_{a1.ID}.json";
            if (Patient1.Birthday == null)
            {
                MessageBox.Show("Выберите пациента!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(Patient1, options);
            File.WriteAllText(fileName, json);
            Patient1.LastDoctor = Doctor1.Name.ToString() + " " + Doctor1.LastName.ToString();
            Diagnoz.DataContext = null;
            Diagnoz.DataContext = Patient1;

        }
    }
}