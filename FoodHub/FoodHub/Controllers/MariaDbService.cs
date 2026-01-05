using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

using FoodHub.Models;
using FoodHub.Shared.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MySqlConnector;
using MySqlX.XDevAPI.Common;

namespace FoodHub.Controllers
{

    class MariaDbService
    {
        private readonly string _connectionString;
        public MariaDbService(string connectionString)
        {
            _connectionString = connectionString;
        }
        public async Task AddCustomer(Models.Customer customer)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                try
                {
                    await connection.OpenAsync();

                    var query = "INSERT INTO Customer (Customer_firstname, Customer_lastname, Customer_email, Customer_password) " +
                                "VALUES (@Customer_firstname, @Customer_lastname, @Customer_email,@Customer_password)";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Customer_firstname", customer.Customer_firstName);
                        command.Parameters.AddWithValue("@Customer_lastname", customer.Customer_lastName);
                        command.Parameters.AddWithValue("@Customer_email", customer.Customer_email);
                        command.Parameters.AddWithValue("@Customer_password", customer.password);


                        await command.ExecuteNonQueryAsync();
                    }
                }
                catch (Exception ex)
                {
                    await MainThread.InvokeOnMainThreadAsync(async () =>
                    {
                        await Application.Current.MainPage.DisplayAlert("Error", ex.Message, "OK");
                    });
                }

            }
        }
        public async Task<bool> IsEmailUnique(string email)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var query = "select count(*) from Customer where Customer_email = @Customer_email";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Customer_email", email);
                    var result = (long)await command.ExecuteScalarAsync();
                    return result == 0;
                }

            }
        }
        public async Task<int> LoginCustomer(Models.Customer customer)
        {
            using (var connection = new MySqlConnection(Connector.myConnection()))
            {
                try
                {
                    await connection.OpenAsync();

                    string query = @"
                SELECT customer_id 
                FROM customer
                WHERE Customer_email = @email AND Customer_password = @password;
            ";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@email", customer.Customer_email);
                        command.Parameters.AddWithValue("@password", customer.password);

                        var result = await command.ExecuteScalarAsync();

                        // If a valid Customer_id is found, return it; otherwise, return -1 (indicating failure)
                        return result != null ? Convert.ToInt32(result) : -1;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error logging in: {ex.Message}");
                    throw; // Re-throw the exception to propagate it to the caller
                }
            }
        }

    }
}
