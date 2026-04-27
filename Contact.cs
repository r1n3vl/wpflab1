using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WpfApp1
{
    public class Contact : INotifyPropertyChanged
    {
        private string? _name;
        private string? _surname;
        private string? _email;
        private string? _phone;
        private Gender _gender;

        public string? Name
        {
            get => _name;
            set => SetField(ref _name, value);
        }

        public string? Surname
        {
            get => _surname;
            set => SetField(ref _surname, value);
        }

        public string? Email
        {
            get => _email;
            set => SetField(ref _email, value);
        }

        public string? Phone
        {
            get => _phone;
            set => SetField(ref _phone, value);
        }

        public Gender Gender
        {
            get => _gender;
            set => SetField(ref _gender, value);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
            {
                return;
            }

            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
