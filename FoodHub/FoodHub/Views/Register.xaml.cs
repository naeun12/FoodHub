using FoodHub.Controllers;
using System.Text.RegularExpressions;
using System.Collections.ObjectModel;
using FoodHub.Models;
using Microsoft.Maui.Controls;  // For MAUI
using System.Threading.Tasks;  // For async/await methods

using System;  // For event handlers and general system functions

using FoodHub.Views;

namespace FoodHub.Views;


public partial class Register : ContentPage
{

    private readonly MariaDbService _databaseHelper;
    MariaDbService dbService = new MariaDbService(Connector.myConnection());

    public Register()
    {
        InitializeComponent();


        _databaseHelper = new MariaDbService(Connector.myConnection());

    }
    public bool IsValidEmail(string email)
    {
        string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        Regex regex = new Regex(pattern);
        return regex.IsMatch(email);

    }
    private async void OnLinkTapped(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Login());
    }
    private void selectMonth(object sender, EventArgs e)
    {
        var picker = (Picker)sender;
        var SelectMonth = picker.SelectedItem;

        DisplayAlert("Selected User Type: ", SelectMonth.ToString(), "OK");
    }


    private async void OnAddPersonClicked(object sender, EventArgs e)
    {
        var validator = new Register();

        string email = txtEmail.Text;
        string firstname = txtFirstname.Text;
        string lastname = txtLastname.Text;
        string password = txtPassword.Text;
        string errorMessage = " ";
        if (!string.IsNullOrWhiteSpace(firstname) && !string.IsNullOrWhiteSpace(lastname) && !string.IsNullOrWhiteSpace(email)
            && !string.IsNullOrWhiteSpace(password))
        {
            var customer = new Models.Customer
            {
                Customer_firstName = firstname,
                Customer_lastName = lastname,
                Customer_email = email,
                password = password
            };
            if (validator.IsValidEmail(email))
            {
                if (!await dbService.IsEmailUnique(email))
                {
                    errorFrame.BackgroundColor = Colors.Red;
                    errorFrame.IsVisible = true;
                    errormessages.IsVisible = true;
                    errormessages.Text = "This email is already registered!";
                }
                else
                {
                    errorMessage = "Sucessfully! Register";
                    await _databaseHelper.AddCustomer(customer);
                    errorFrame.IsVisible = true;
                    errorFrame.BackgroundColor = Colors.SkyBlue;
                    errormessages.IsVisible = true;
                    errormessages.Text = errorMessage;
                }

            }
            else
            {
                errorMessage = "Please Check Your Email Address!";
                errorFrame.IsVisible = true;
                errorFrame.BackgroundColor = Colors.Red;
                errormessages.IsVisible = true;
                errormessages.Text = errorMessage;


            }

        }
        else
        {
            errorFrame.BackgroundColor = Colors.Red;
            errorFrame.IsVisible = true;
            errormessages.IsVisible = true;
            errorMessage = "Please Fill The Input";
            errormessages.Text = errorMessage;

        }

    
    }
        private void OnCheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (e.Value)
        {
            txtPassword.IsPassword = false;
            txtConfirmPassword.IsPassword = false;
        }
        else
        {
            txtPassword.IsPassword = true;
            txtConfirmPassword.IsPassword = true;
        }


    }
    private void SelectDay(object sender, EventArgs e)
    {
        var picker = (Picker)sender;
        var SelectDay = picker.SelectedItem;

        DisplayAlert("Selected User Type: ", SelectDay.ToString(), "OK");
    }



}