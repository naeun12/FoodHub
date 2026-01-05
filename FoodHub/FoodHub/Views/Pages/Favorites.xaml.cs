using FoodHub.Controllers;

namespace FoodHub.Views.Pages;

public partial class Favorites : ContentView
{
    private readonly CartController _dbHelper;
    public decimal TotalAmount = 0;
    decimal computedTotalAmount = 0;
    public Favorites()
	{
		InitializeComponent();
        _dbHelper = new CartController(Connector.myConnection());
        LoadCart();
    }
    private void foodChecked(object sender, CheckedChangedEventArgs e)
    {
        var checkBox = (CheckBox)sender;

        if (checkBox.BindingContext is Models.Cart foodItem)
        {
            if (e.Value)
            {
                if (!foodItem.IsSelected)
                {
                    TotalAmount += foodItem.total_amount;
                    foodItem.IsSelected = true;
                }
            }
            else
            {
                if (foodItem.IsSelected)
                {
                    TotalAmount -= foodItem.total_amount;
                    foodItem.IsSelected = false;
                }
            }


            Device.BeginInvokeOnMainThread(() =>
            {
                lblComputedTotal.Text = TotalAmount.ToString("N0") + "$";
            });
        }
        else
        {
            Console.WriteLine("BindingContext is null or invalid.");
        }
    }
    private async void LoadCart()
    {
        try
        {

            var cartList = await _dbHelper.GetCartByIdAsync(3);

            if (cartList != null && cartList.Count > 0)
            {
                decimal totalAmount = 0;

                foreach (var cartItem in cartList)
                {
                    cartItem.IsSelected = false;
                }

                this.TotalAmount = totalAmount;
                FoodListView.ItemsSource = cartList;


            }
            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    FoodListView.ItemsSource = null;
                    lblComputedTotal.Text = "0$";
                });

                this.TotalAmount = 0;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading cart: {ex.Message}");
        }
        finally
        {
        }
    }
    public async void DeleteCart(object sender, EventArgs e)
    {
        var button = sender as Button;
        var cart = button?.BindingContext as Models.Cart;
        if (cart == null)
        {
            var pages = Application.Current.MainPage;
            await pages.DisplayAlert("Error", "Cart not found.", "OK");
            return;
        }

                var page = Application.Current.MainPage;
                bool confirm = await page.DisplayAlert(
                    "Confirm",
                    "Are you sure you want to delete this cart?",
                    "Yes",
                    "No"
                );
        if (confirm)
        {
            try
            {
                int rowsAffected = await _dbHelper.DeleteCart(cart.cart_id);

                if (rowsAffected > 0)
                {
                    var pages = Application.Current.MainPage;
                    await pages.DisplayAlert("Error", "Cart not found.", "OK");
                }
                else
                {
                    var pages = Application.Current.MainPage;
                    await pages.DisplayAlert("Error", "Cart not found.", "OK");
                }

                LoadCart();
            }
            catch (Exception ex)
            {
                var pages = Application.Current.MainPage;
                await pages.DisplayAlert("Error", "Cart not found.", "OK");
            }
        }
    }

 
}