using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FoodHub.Models;
using System.Threading.Tasks;
using MySqlConnector;
namespace FoodHub.Controllers
{
    
    class ProductInfo
    {
        private readonly string _connectionString;
        public ProductInfo(string connectionString)
        {
            _connectionString = connectionString;
        }
        public async Task<List<Food>> GetFoodByCategoryAsync(string category)
        {
            var foodList = new List<Food>();

            try
            {
                System.Diagnostics.Debug.WriteLine("Opening connection...");

                using (var connection = new MySqlConnection(Controllers.Connector.myConnection()))
                {
                    await connection.OpenAsync();

                    string query = "SELECT * FROM foods WHERE food_category = @FoodCategory";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        // Use the passed category parameter
                        command.Parameters.AddWithValue("@FoodCategory", category);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                System.Diagnostics.Debug.WriteLine("Data found, mapping results...");

                                var food = new Food
                                {
                                    Id = reader.GetInt32("food_id"),
                                    FoodName = reader.IsDBNull(reader.GetOrdinal("food_name")) ? string.Empty : reader.GetString("food_name"),
                                    FoodCategory = reader.IsDBNull(reader.GetOrdinal("food_category")) ? string.Empty : reader.GetString("food_category"),

                                    Images = reader.IsDBNull(reader.GetOrdinal("images")) ? string.Empty : reader.GetString("images"),
                                    Quantity = reader.IsDBNull(reader.GetOrdinal("quantity")) ? 0 : reader.GetInt32("quantity"),
                                    Price = reader.IsDBNull(reader.GetOrdinal("price")) ? 0M : reader.GetDecimal("price")
                                };

                                foodList.Add(food);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading food data: " + ex.Message);
                throw new Exception("Error loading food data from the database", ex);
            }

            return foodList;
        }
        public async Task AddToCartAsync(int foodId, int customerId, int quantity,decimal totalAmount)
        {
            const string sql = @"
        INSERT INTO cart (fk_foodId, fkcustomer_id, quantity,total_amount, IsSelected)
        VALUES (@foodId, @customerId, @quantity,@totalAmount, @isSelected);
    ";

            using (var connection = new MySqlConnection(Connector.myConnection()))
            {
                try
                {
                    await connection.OpenAsync();

                    using (var command = new MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@foodId", foodId);
                        command.Parameters.AddWithValue("@customerId", customerId);
                        command.Parameters.AddWithValue("@quantity", quantity);
                        command.Parameters.AddWithValue("@totalAmount", totalAmount);

                        command.Parameters.AddWithValue("@isSelected", true);

                        await command.ExecuteNonQueryAsync();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error adding item to cart: {ex.Message}");
                    throw;
                }
            }
        }
    }

   
    }
