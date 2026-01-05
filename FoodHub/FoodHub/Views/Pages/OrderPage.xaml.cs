using FoodHub.Controllers;

namespace FoodHub.Views.Pages;

public partial class OrderPage : ContentPage
{
    private readonly Controllers.Order _dbHelper;
    int customerId;

    public OrderPage(int customerid)
	{
        this.customerId = customerid;

        InitializeComponent();
        _dbHelper = new Controllers.Order(Connector.myConnection());
        LoadOrder();

    }
    private async void LoadOrder()
    {
        try
        {
            IsBusy = true;

            var orderList = await _dbHelper.GetOrdersAsync(customerId);

            Device.BeginInvokeOnMainThread(() =>
            {
                OrderListview.ItemsSource = orderList?.Count > 0 ? orderList : null;
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading orders: {ex}");

            await Application.Current.MainPage.DisplayAlert("Error", "Failed to load orders. Please try again.", "OK");
        }
        finally
        {
            IsBusy = false;
        }
        
    }
    public async void DeleteOrder(object sender, EventArgs e)
    {
        var button = sender as Button;
        var order = button?.BindingContext as Models.Order;
        if (order == null)
        {
            await DisplayAlert("Error", "Cart not found.", "OK");
            return;
        }

        bool confirm = await DisplayAlert("Confirm", "Are you sure you want to delete this cart?", "Yes", "No");

        if (confirm)
        {
            try
            {
                int rowsAffected = await _dbHelper.DeleteOrder(order.order_id);

                if (rowsAffected > 0)
                {
                    await DisplayAlert("Success", "Cart deleted successfully!", "OK");
                }
                else
                {
                    await DisplayAlert("Error", "Failed to delete the cart.", "OK");
                }

                LoadOrder();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"An error occurred: {ex.Message}", "OK");
            }
        }
    }
    private async void homeClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new HomePage(customerId));

    }
    private async void CartClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Pages.Cart(customerId));

    }
    private async void OrderClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Pages.OrderPage(customerId));

    }
    private async void Backbutton(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Pages.Cart(customerId));

    }
    private async void OrderBack(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Pages.SuccessfullyOrder(customerId));

    }
    

}