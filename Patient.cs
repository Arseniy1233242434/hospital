using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp2
{
    class Patient : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
        private string _name;
        public string Name
        {
            get => _name;
            set
            {
                if (value != _name)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _lastName;
        public string LastName
        {
            get => _lastName;
            set
            {
                if (value != _lastName)
                {
                    _lastName = value;
                    OnPropertyChanged();
                }
            }
        }
        private string _middleName;
        public string MiddleName
        {
            get => _middleName;
            set
            {
                if (value != _middleName)
                {
                    _middleName = value;
                    OnPropertyChanged();
                }
            }
        }
        private string _birthday;
        public string Birthday
        {
            get => _birthday;
            set
            {
                if (value != _birthday)
                {
                    _birthday = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _lastAppointment;
        public string LastAppointment
        {
            get => _lastAppointment;
            set
            {
                if (value != _lastAppointment)
                {
                    _lastAppointment = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _lastDoctor;
        public string LastDoctor
        {
            get => _lastDoctor;
            set
            {
                if (value != _lastDoctor)
                {
                    _lastDoctor = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _diagnosis;
        public string Diagnosis
        {
            get => _diagnosis;
            set
            {
                if (value != _diagnosis)
                {
                    _diagnosis = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _recomendations;
        public string Recomendations
        {
            get => _recomendations;
            set
            {
                if (value != _recomendations)
                {
                    _recomendations = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}
