using System.Collections.ObjectModel;
using System.Windows;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Contact> Contacts { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            Contacts = new ObservableCollection<Contact>();
            DataContext = Contacts;
        }

        private void MenuItem_AddContact(object sender, RoutedEventArgs e)
        {
            Opacity = 0.5;

            var addContactWindow = new AddContactWindow
            {
                Owner = this
            };

            if (addContactWindow.ShowDialog() == true)
            {
                Contacts.Add(addContactWindow.NewContact);
            }

            Opacity = 1;
        }

        private void MenuItem_ClearContacts(object sender, RoutedEventArgs e)
        {
            Contacts.Clear();
        }

        private void MenuItem_Exit(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void MenuItem_About(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("This is simple contact manager.",
                "Contact Manager", MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
