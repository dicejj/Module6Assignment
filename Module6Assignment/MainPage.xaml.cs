using Module6Assignment.Models;
using System.Collections.ObjectModel;

namespace Module6Assignment
{
    public partial class MainPage : ContentPage
    {
        // Fix 1: Use nullable types (?) or initialize them to silence warnings
        public ObservableCollection<ContactGroup> Contacts { get; set; } = new();

        public MainPage()
        {
            InitializeComponent();
            LoadContacts();
            ContactsCollection.ItemsSource = Contacts;
        }

        private void LoadContacts()
        {
            // Fix 2: Use AppContact and lowercase image names
            var allContacts = new List<AppContact>
            {
                new AppContact { Name = "Alice Johnson", Email = "alice@example.com", PhoneNumber = "555-0101", Description = "Colleague", ImageName = "pic1.png" },
                new AppContact { Name = "Adam Smith", Email = "adam@example.com", PhoneNumber = "555-0102", Description = "Gym", ImageName = "pic3.png" },
                new AppContact { Name = "Arthur Dent", Email = "arthur@example.com", PhoneNumber = "555-0103", Description = "Neighbor", ImageName = "pic2.png" },

                new AppContact { Name = "Barbara Gordon", Email = "barb@example.com", PhoneNumber = "555-0104", Description = "Manager", ImageName = "pic4.png" },
                new AppContact { Name = "Ben Stone", Email = "ben@example.com", PhoneNumber = "555-0105", Description = "Electrician", ImageName = "pic3.png" },
                new AppContact { Name = "Bill Gates", Email = "bill@example.com", PhoneNumber = "555-0106", Description = "Tech", ImageName = "pic1.png" },
                
                // Add the rest of your contacts here following this pattern...
            };

            var groupedData = allContacts
                .GroupBy(c => c.Name[0].ToString())
                .Select(g => new ContactGroup(g.Key, g.ToList()))
                .ToList();

            Contacts = new ObservableCollection<ContactGroup>(groupedData);
        }

        private async void OnContactSelected(object sender, SelectionChangedEventArgs e)
        {
            // Fix 3: Cast to AppContact
            var selectedContact = e.CurrentSelection.FirstOrDefault() as AppContact;
            if (selectedContact == null) return;

            await Navigation.PushAsync(new ContactDetailsPage(selectedContact));
            ((CollectionView)sender).SelectedItem = null;
        }
    }
}