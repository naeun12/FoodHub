namespace FoodHub
{
    public partial class App : Application
    {
        public App()
        {
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MTIxOTIzOEAzMjMwMmUzNDJlMzBBOXdpRFlrQThlenBkYjFON1N2cEFOSzhSeFVNb1k0ZUtsZ0RiWG1LRXFRPQ==");

            InitializeComponent();
            MainPage = new NavigationPage(new Views.Login());
        }

        //protected override Window CreateWindow(IActivationState? activationState)
        //{
        //    return new Window(new Views.Login()) { Title = "FoodHub" };
        //}
    }
}
