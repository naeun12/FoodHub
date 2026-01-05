using FoodHub.Models;
using FoodHub.Controllers;
using FoodHub.Shared.Models;

namespace FoodHub.Views.Pages;

public partial class HomePage : ContentPage
{
    private readonly HomepageDb _dbHelper;
    int customerid;
    private int currentPage = 1;
    private const int pageSize = 10;


    public HomePage(int customerId)
	{

		InitializeComponent();
        _dbHelper = new HomepageDb(Connector.myConnection());
        LoadFoodsOnStart();
        LoadAllFoodsWithReviews();
        this.customerid = customerId;


    }
    private async void LoadAllFoodsWithReviews()
    {
        try
        {
            
            var allFoods = await _dbHelper.GetAllFoodsWithReviewsAsync();

            var uniqueFoods = allFoods
                .GroupBy(food => food.fkfood_id) 
                .Select(group =>
                {
                    var avgRate = group.Average(food => food.AvgRating);

                    return avgRate > 0 ? group.First() : null;
                })
                .Where(food => food != null) 
                .ToList();

            FoodListView.ItemsSource = uniqueFoods;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading all foods: {ex.Message}");
            await DisplayAlert("Error", "An unexpected error occurred while loading data.", "OK");
        }
    }
    private async void LoadFoodsOnStart()
    {
        try
        {
            var foods = await _dbHelper.LoadFoods(currentPage, pageSize); 

            if (foods != null && foods.Any())
            {
                Allproducts.ItemsSource = foods;

            }
            else
            {
                await DisplayAlert("No Data", "No food data found.", "OK");
            }
        }
        catch (Exception ex)
        {
            // Display error message
            await DisplayAlert("Error", $"Failed to load data: {ex.Message}", "OK");
        }
    }
    
      
    private async void ClickedRateiewFood(object sender , EventArgs e)
    {

        var button = sender as Button;
        var foodData = button?.BindingContext as Models.Review;
        if (foodData != null && !string.IsNullOrEmpty(foodData.fkfood_id.ToString()))
        {
            await Navigation.PushAsync(new ProductInfo(foodData.fkfood_id.ToString(), customerid));

        }

    }
    private async void ClickedViewFood(object sender , EventArgs e)
    {

        var button = sender as Button;
        var foodData = button?.BindingContext as Models.Food;
        if (foodData != null && !string.IsNullOrEmpty(foodData.Id.ToString()))
        {
            await Navigation.PushAsync(new ProductInfo(foodData.Id.ToString(), customerid));
            await DisplayAlert("Food ID", foodData.Id.ToString(), "OK");

        }

    }
    private async void homeClicked(object sender,EventArgs e)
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
    private async Task LoadData()
    {
        try
        {
            var foods = await _dbHelper.LoadFoods(currentPage, pageSize);

            if (foods != null && foods.Any())
            {
                Allproducts.ItemsSource = foods;
            }
            else
            {
                await DisplayAlert("No Data", "No food data found.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to load data: {ex.Message}", "OK");
        }
    }
    private async void prevButton(object sender, EventArgs e)
    {
        if (currentPage > 1)
        {
            currentPage--;
            await LoadData();
        }
    }

    private async void nextButton(object sender, EventArgs e)
    {
        currentPage++;
        await LoadData();
    }

}


