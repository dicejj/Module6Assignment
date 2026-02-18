using Module6Assignment.Models; // Ensure this is here

namespace Module6Assignment
{
    public partial class ContactDetailsPage : ContentPage
    {
        // CHANGE "Contact" TO "AppContact" HERE
        public ContactDetailsPage(AppContact contact)
        {
            InitializeComponent();

            // This connects the data (image, name, etc.) to the XAML
            this.BindingContext = contact;
        }
    }
}