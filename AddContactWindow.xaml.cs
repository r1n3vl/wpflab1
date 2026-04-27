using System;
using System.Windows;

namespace WpfApp1
{
    public partial class AddContactWindow : Window
    {
        public Contact NewContact { get; private set; }

        public AddContactWindow()
        {
            InitializeComponent();

            NewContact = new Contact();
            DataContext = NewContact;

            GenderComboBox.ItemsSource = Enum.GetValues(typeof(Gender));
            GenderComboBox.SelectedItem = Gender.Male;
        }

        private void AddContact(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        private void Cancel(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
