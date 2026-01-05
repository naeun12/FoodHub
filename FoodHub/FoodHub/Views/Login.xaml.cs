namespace FoodHub.Views;
using FoodHub.Controllers;
using FoodHub.Views;

public partial class Login : ContentPage
{
    private readonly MariaDbService _dbHelper;
    int customer_id;

    public Login()
	{
		InitializeComponent();
        _dbHelper = new MariaDbService(Connector.myConnection());


    }
    private async void OnLinkTapped(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Register()); 
    }

    [Obsolete]
    private async void OnClickLogin(object sender, EventArgs e)
    {
        string email = txtemail.Text;
        string password = txtPassword.Text;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            // Show error if fields are empty
            errormessages.Text = "Please fill in both fields!";
            errormessages.IsVisible = true;
            errorFrame.IsVisible = true;
            errorFrame.BackgroundColor = Colors.Red;
            return;
        }
        else
        {
            // Show loading UI
            loadingFrame.IsVisible = true;
          
            errormessages.IsVisible = false;
            errorFrame.IsVisible = false;

            ((Button)sender).IsEnabled = false;  // Disable the button to prevent multiple clicks

            var customers = new Models.Customer
            {
                Customer_id = customer_id,
                Customer_email = email,
                password = password
            };

            // Perform the login check
            int customerId = await _dbHelper.LoginCustomer(customers);
            if (customerId > 0)
            {
               
                loadingFrame.IsVisible = false;

                
                Device.StartTimer(TimeSpan.FromSeconds(2), () =>
                {
                    Navigation.PushAsync(new Pages.HomePage(customerId));
                    return false;  // Stops the timer
                });
            }
            else
            {
              
                loadingFrame.IsVisible = false;

               
                errorFrame.BackgroundColor = Colors.Red;
                errormessages.Text = "Invalid username or password.";
                errormessages.IsVisible = true;
                errorFrame.IsVisible = true;

                ((Button)sender).IsEnabled = true;  // Enable the button again for the next attempt
            }
        }
    }




    private void OnCheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (e.Value)
        {
            txtPassword.IsPassword = false;
        }
        else
        {
            txtPassword.IsPassword = true;
        }


    }
}
