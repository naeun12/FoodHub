using FoodHub.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;
namespace FoodHub.Controllers
{
    class HomepageDb
    {
        private string _connectionString;

        public HomepageDb(string connectionString)
        {
            _connectionString = connectionString;

        }

        public async Task<List<Models.Review>> GetAllFoodsWithReviewsAsync()
        {
            var foods = new List<Models.Review>();

            try
            {
                using (var connection = new MySqlConnection(Connector.myConnection()))
                {
                    await connection.OpenAsync();

                    string query = @"
                SELECT 
                    foods.food_id,
                    foods.food_name,
                    foods.food_category,
                    foods.price,
                    foods.images,
                    AVG(review.rate) AS avg_rating,
                    review.review_id,
                    review.messages,
                    review.rate
                FROM foods
                LEFT JOIN review
                ON foods.food_id = review.fkfood_id
                ORDER BY avg_rating DESC;";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                

                                var food = new Models.Review
                                {
                                    fkfood_id = reader.GetInt32("food_id"),
                                    FoodName = reader.GetString("food_name"),
                                    FoodCategory = reader.GetString("food_category"),
                                    Price = reader.GetDecimal("price"),
                                    Images = reader.GetString("images"),
                                    AvgRating = reader.IsDBNull(reader.GetOrdinal("avg_rating")) ? 0 : reader.GetDouble("avg_rating"),
                                    review_id = reader.IsDBNull(reader.GetOrdinal("review_id")) ? 0 : reader.GetInt32("review_id"),
                                    rate =  reader.IsDBNull(reader.GetOrdinal("rate")) ? 0 : reader.GetDouble("rate"),

                                };

                                foods.Add(food);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching all foods with reviews: {ex.Message}");
                throw;
            }

            return foods;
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
                    string query = $"SELECT * FROM foods ORDER BY food_id DESC LIMIT {pageSize} OFFSET {offset}";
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
                                    FoodCategory = reader.IsDBNull(reader.GetOrdinal("food_category")) ? string.Empty : reader.GetString("food_category"),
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



        public async Task<Food> GetFoodByIdAsync(int foodId)
        {
            Food foodData = null;

            try
            {
                // Log to check if the connection is opening
                System.Diagnostics.Debug.WriteLine("Opening connection...");

                using (var connection = new MySqlConnection(Controllers.Connector.myConnection()))
                {
                    await connection.OpenAsync();


                    string query = "SELECT * FROM foods WHERE food_id = @FoodId";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FoodId", foodId);


                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                System.Diagnostics.Debug.WriteLine("Data found, mapping results...");

                                foodData = new Food
                                {
                                    Id = reader.GetInt32("food_id"),
                                    FoodName = reader.IsDBNull(reader.GetOrdinal("food_name")) ? string.Empty : reader.GetString("food_name"),
                                    FoodCategory = reader.IsDBNull(reader.GetOrdinal("food_category")) ? string.Empty : reader.GetString("food_category"),
                                    Images = reader.IsDBNull(reader.GetOrdinal("images")) ? string.Empty : reader.GetString("images"),
                                    Quantity = reader.GetInt32("quantity"),
                                    FoodDescription =  reader.IsDBNull(reader.GetOrdinal("food_description")) ? string.Empty : reader.GetString("food_description"),

                                    Price = reader.IsDBNull(reader.GetOrdinal("price")) ? 0M : reader.GetDecimal("price")
                                };
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine("No data found for ID: " + foodId);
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

            return foodData;
        }
        //cart 
     
    }
    }
