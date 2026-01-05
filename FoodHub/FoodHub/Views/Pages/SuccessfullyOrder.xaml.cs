using FoodHub.Controllers;
using FoodHub.Models;
using System.Collections.ObjectModel;

namespace FoodHub.Views.Pages;

public partial class SuccessfullyOrder : ContentPage
{
    private readonly Controllers.SuccessfullyOrder _dbHelper;
    int customerid;
    public SuccessfullyOrder(int customer)
	{
        this.customerid = customer;
        InitializeComponent();
        _dbHelper = new Controllers.SuccessfullyOrder(Connector.myConnection());
        LoadOrder();
         DisplayAlert("Error", $"{customerid}", "OK");

    }
    private async void LoadOrder()
    {
        try
        {
            IsBusy = true;

            var orderList = await _dbHelper.GetOrdersAsync(customerid);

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
    private async void SubmitReview(object sender, EventArgs e)
    {
        try
        {
            var button = sender as Button;

            if (button?.CommandParameter is Models.Order order)
            {
                string? reviewMessage = order.ReviewMessage?.Trim();
                if (string.IsNullOrEmpty(reviewMessage))
                {
                    await DisplayAlert("Error", "Please enter a review message.", "OK");
                    return;
                }

                if (reviewMessage.Length > 500)
                {
                    await DisplayAlert("Error", "Review message cannot exceed 500 characters.", "OK");
                    return;
                }

                double ratingValue = order.RatingValue;
                if (ratingValue <= 0)
                {
                    await DisplayAlert("Error", "Please select a rating.", "OK");
                    return;
                }

                var reviewModel = new Models.Review
                {
                    fkfood_id = order.fkfood_id,
                    fkcustomer_id = order.fkcustomer_id,
                    message = reviewMessage,
                    rate = (int)ratingValue  +1
                };

                await _dbHelper.InsertMessageReview(reviewModel);

            
                order.RatingValue = 0;

                await DisplayAlert("Success", "Review submitted successfully!", "OK");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error submitting review: {ex.Message}");
            await DisplayAlert("Error", "An error occurred while submitting the review.", "OK");
        }
    }
    private async void homeClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new HomePage(customerid));

    }
    private async void CartClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Pages.Cart(customerid));

    }
    private async void OrderClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Pages.OrderPage(customerid));

    }
    private async void BackButton(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Pages.OrderPage(customerid));

    }
    

}