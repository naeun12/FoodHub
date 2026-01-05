using FoodHub.Controllers;
using FoodHub.Models;
using FoodHub.Shared.Controller;
using FoodHub.Shared.Models;

namespace FoodHub.Views.Pages;

public partial class ProductInfo : ContentPage
{
    string Foodid;
    int quantity = 0;
    int quantityValue = 0;
    decimal totalPrice;
    decimal price = 0;
    int customerid;
    public string _connectionString;
    public string category = "Fast Food";
    private readonly Controllers.ProductInfo _dbHelper;
    public ProductInfo(string Foodid, int customerid)
    {
        InitializeComponent();
        this.Foodid = Foodid;
        this.customerid = customerid;
        _dbHelper = new Controllers.ProductInfo(Connector.myConnection());

        ReadFoodInfo(quantityValue,totalPrice, category);
        ReadFoodByCategory(category);
    }
    

    private async void ReadFoodInfo(int quantityValue,decimal price,string category)
    {
        int id;
        if (int.TryParse(Foodid, out id))
        {
            try
            {
                var homepageDb = new Controllers.HomepageDb(_connectionString);
                Models.Food foodData = await homepageDb.GetFoodByIdAsync(id);

                if (foodData != null)
                {
                    lblFoodName.Text = foodData.FoodName;
                    lblPrice.Text = foodData.Price.ToString();
                   lblDescription.Text = foodData.FoodDescription;
                    imageFood.Source = foodData.Images;
                    this.quantityValue = foodData.Quantity;
                    this.category = foodData.FoodCategory;
                    lblQuantity.Text = quantity.ToString();
                    this.price = foodData.Price;
                }
                else
                {
                    await DisplayAlert("Error", "No food found with the given ID.", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Error: {ex.Message}", "OK");
            }
        }
        else
        {
            await DisplayAlert("Invalid Input", "Invalid Food ID entered.", "OK");
        }
    }
    private async void ReadFoodByCategory(string category)
    {



        try
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                await DisplayAlert("Invalid Input", "Please provide a valid category.", "OK");
                return;
            }
            var foods = await _dbHelper.GetFoodByCategoryAsync(category);
            
            if (foods != null && foods.Any()) // Ensure the list is not empty
            {
                // Bind the data to the CollectionView
                CategoryView.ItemsSource = foods;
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
        
        
    

    public async void addQuantities(object sender, EventArgs e)
    {
        if (quantity < quantityValue) 
        {
            quantity++;
            totalPrice = quantity * price;
            lblQuantity.Text = quantity.ToString();
            lbltotalPrice.Text = totalPrice.ToString();
        }
        else
        {
            await DisplayAlert(" ", $"Quantity cannot exceed {quantityValue}.", "OK");
        }
    }

    public async void MinusQuantities(object sender, EventArgs e)
    {
        if (quantity > 0) 
        {
            quantity--;
            totalPrice = quantity * price;
            lblQuantity.Text = quantity.ToString();
            lbltotalPrice.Text = totalPrice.ToString();

        }
        else
        {
            await DisplayAlert(" ", "Quantity cannot be less than zero.", "OK");
        }
    }
    private async void SimilarCategoryFoods(object sender, EventArgs e)
    {

        var button = sender as Button;
        var foodData = button?.BindingContext as Models.Food;
        if (foodData != null && !string.IsNullOrEmpty(foodData.Id.ToString()))
        {
            await Navigation.PushAsync(new ProductInfo(foodData.Id.ToString(), customerid));

        }

    }
    public async void AddCartButton(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(Foodid) || !int.TryParse(Foodid, out int id))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Invalid food ID.", "OK");
                return;
            }

            if (customerid <= 0)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Invalid customer ID.", "OK");
                return;
            }

            if (quantity <= 0)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Quantity must be greater than zero.", "OK");
                return;
            }

            if (totalPrice <= 0)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Total price must be greater than zero.", "OK");
                return;
            }

            // Add the item to the cart
            await _dbHelper.AddToCartAsync(id, customerid, quantity, totalPrice);

            // Notify the user
            await Application.Current.MainPage.DisplayAlert("Success", "Item added to cart.", "OK");

            
        }
        catch (Exception ex)
        {
            // Log the error and notify the user
            Console.WriteLine($"Error adding item to cart: {ex.Message}");
            await Application.Current.MainPage.DisplayAlert("Error", "Failed to add item to cart. Please try again.", "OK");
        }
    }
    public async void ReviewButton(object sender,EventArgs e)
    {
        await Navigation.PushAsync(new Review());

    }


}
