using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Json;

using MySqlConnector;
using FoodHub.Shared.Models;

using Microsoft.AspNetCore.Components.Forms;
using System.Net.Http;
using System.Text.Json;

namespace FoodHub.Shared.Controller
{
    public class MariaDbService
    {

        private readonly string _connectionString;


        public MariaDbService(string connectionString )
        {
            _connectionString = connectionString;

        }
        //public async Task<List<Food>> GetFoodsAsync()
        //{
        //    try
        //    {
        //        // Configure the API request
        //        var request = new HttpRequestMessage
        //        {
        //            Method = HttpMethod.Get,
        //            RequestUri = new Uri("https://talkowithfood-foodtalko-access-v1.p.rapidapi.com/test"),
        //            Headers =
        //            {
        //                { "x-rapidapi-key", "076ab02ab3mshfc39c79e31ec05fp115b34jsn95f96ca854e8" },
        //                { "x-rapidapi-host", "talkowithfood-foodtalko-access-v1.p.rapidapi.com" },
        //            },
        //        };

        //        // Send the request and get the response
        //        using (var response = await _httpClient.SendAsync(request))
        //        {
        //            response.EnsureSuccessStatusCode(); // Ensure the response is successful
        //            var responseBody = await response.Content.ReadAsStringAsync();

        //            var foodList = JsonSerializer.Deserialize<List<Food>>(responseBody, new JsonSerializerOptions
        //            {
        //                PropertyNameCaseInsensitive = true
        //            });

        //            return foodList;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error fetching food data: {ex.Message}");
        //        return new List<Food>(); 
        //    }
        //}
        public async Task AddFood(Food food)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                var query = "INSERT INTO foods (food_name, food_description, food_category, quantity, expiration_date, images,price) " +
                            "VALUES (@food_name, @food_description, @food_category, @quantity, @expiration_date, @images,@price)";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@food_name", food.FoodName);
                    command.Parameters.AddWithValue("@food_description", food.FoodDescription);
                    command.Parameters.AddWithValue("@food_category", food.FoodCategory);
                    command.Parameters.AddWithValue("@quantity", food.Quantity);
                    command.Parameters.AddWithValue("@price", food.Price);

                    command.Parameters.AddWithValue("@expiration_date", food.ExpirationDate);
                    command.Parameters.AddWithValue("@images", food.Images);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }
        public async Task<List<Food>> LoadFoods(int pageNumber, int pageSize)
        {
            var foods = new List<Food>();
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    int offset = (pageNumber - 1) * pageSize;
                    string query = $"SELECT * FROM foods LIMIT {pageSize} OFFSET {offset}";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var food = new Food
                                {
                                    Id = reader.GetInt32("food_id"),
                                    FoodName = reader.IsDBNull(reader.GetOrdinal("food_name")) ? string.Empty : reader.GetString("food_name"),
                                    FoodDescription = reader.IsDBNull(reader.GetOrdinal("food_description")) ? string.Empty : reader.GetString("food_description"),
                                    FoodCategory = reader.IsDBNull(reader.GetOrdinal("food_category")) ? string.Empty : reader.GetString("food_category"),
                                    Quantity = reader.IsDBNull(reader.GetOrdinal("quantity")) ? 0 : reader.GetInt32("quantity"),
                                    ExpirationDate = reader.GetDateTime("expiration_date"),
                                    Images = reader.IsDBNull(reader.GetOrdinal("images")) ? string.Empty : reader.GetString("images"),
                                    Price = reader.IsDBNull(reader.GetOrdinal("price")) ? 0M : reader.GetDecimal("price")
                                };

                                foods.Add(food);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error loading food data from the database", ex);
            }

            return foods;
        }
        public async Task UpdateFood(int id, Food updateFood)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                // Update query to modify an existing food item by its id
                var query = "UPDATE foods SET food_name = @food_name, food_description = @food_description, food_category = @food_category, " +
                            "quantity = @quantity, expiration_date = @expiration_date, images = @images, price = @price " +
                            "WHERE food_id = @id";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@food_name", updateFood.FoodName);
                    command.Parameters.AddWithValue("@food_description", updateFood.FoodDescription);
                    command.Parameters.AddWithValue("@food_category", updateFood.FoodCategory);
                    command.Parameters.AddWithValue("@quantity", updateFood.Quantity);
                    command.Parameters.AddWithValue("@price", updateFood.Price);
                    command.Parameters.AddWithValue("@expiration_date", updateFood.ExpirationDate);
                    command.Parameters.AddWithValue("@images", updateFood.Images);
                    command.Parameters.AddWithValue("@id", id);  // Set the id parameter for updating the correct record

                    await command.ExecuteNonQueryAsync();
                }
            }
        }


        public async Task DeleteFood(int id)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = new MySqlCommand("DELETE FROM foods WHERE food_id = @Id", connection);
                command.Parameters.AddWithValue("@Id", id);
                await command.ExecuteNonQueryAsync();
            }
        }
      

    }

}
