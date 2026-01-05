using FoodHub.Controllers;
using FoodHub.Models;
using Microsoft.Maui.Graphics;
using FoodHub.Shared.Controller;
using FoodHub.Shared.Models;

namespace FoodHub.Views.Pages;

public partial class Cart : ContentPage
{
    private readonly CartController _dbHelper;
    public  decimal TotalAmount = 0;
    decimal computedTotalAmount = 0;
    int customerId;
    public Cart(int customerId)
	{
		InitializeComponent();
        _dbHelper = new CartController(Connector.myConnection());
        this.customerId = customerId;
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
    private async void LoadCart( )
    {
        try
        {
            IsBusy = true;

            var cartList = await _dbHelper.GetCartByIdAsync(customerId);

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
            IsBusy = false;
        }
    }
    public async void DeleteCart(object sender, EventArgs e)
    {
        var button = sender as Button;
        var cart = button?.BindingContext as Models.Cart;
        if (cart == null)
        {
            await DisplayAlert("Error", "Cart not found.", "OK");
            return;
        }

        bool confirm = await DisplayAlert("Confirm", "Are you sure you want to delete this cart?", "Yes", "No");

        if (confirm)
        {
            try
            {
                int rowsAffected = await _dbHelper.DeleteCart(cart.cart_id);

                if (rowsAffected > 0)
                {
                     PopupMessage.IsVisible = true;
                    PopupMessage.BackgroundColor = Colors.Red;
                    lblpopupmessage.Text = "Deleted Food";
                }
                else
                {
                    await DisplayAlert("Error", "Failed to delete the cart.", "OK");
                }

                LoadCart();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"An error occurred: {ex.Message}", "OK");
            }
        }
    }


    private async Task InsertSelectedItemsAsync(List<Models.Cart> cartItems)
    {
        try
        {
            // Filter selected items
            var selectedItems = cartItems.Where(item => item.IsSelected).ToList();

            if (selectedItems.Count == 0)
            {
                await DisplayAlert("Error", "No items selected.", "OK");
                return;
            }

            foreach (var item in selectedItems)
            {
                await _dbHelper.InsertCartItemAsync(item);

                await _dbHelper.DeleteSelect(item);
            }

            // Notify the user of success
            
            PopupMessage.IsVisible = true;
            PopupMessage.BackgroundColor = Colors.Green;

            lblpopupmessage.Text = $"Success {selectedItems.Count} Ordered";

            LoadCart();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error inserting items: {ex.Message}");
            await DisplayAlert("Error", "An error occurred while inserting items.", "OK");
        }
    }
    private async void CheckoutButton(object sender, EventArgs e)
    {
        if (FoodListView.ItemsSource is List<Models.Cart> cartItems)
        {
            await InsertSelectedItemsAsync(cartItems);

        }
        else
        {
            await DisplayAlert("Error", "No cart items available.", "OK");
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
    
}




