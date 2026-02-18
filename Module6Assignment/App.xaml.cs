namespace Module6Assignment
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Set the root page to a NavigationPage wrapping MainPage
            return new Window(new NavigationPage(new MainPage()));
        }
    }
}