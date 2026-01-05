using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FoodHub.Views.Pages;
using MySqlConnector;

namespace FoodHub.Controllers
{
    class CartController
    {
        private readonly string _connectionstring;
        public CartController(string _connectionString)
        {
            _connectionstring = _connectionString;
        }
        public async Task<List<Models.Cart>> GetCartByIdAsync(int customer_id)
        {
            List<Models.Cart> cartList = new List<Models.Cart>();

            try
            {
                System.Diagnostics.Debug.WriteLine("Opening connection...");

                using (var connection = new MySqlConnection(Controllers.Connector.myConnection()))
                {
                    await connection.OpenAsync();

                    string query = @"
                        SELECT 
                            cart.*, 
                            foods.food_name, 
                            foods.price, 
                            foods.food_category
                        FROM 
                            cart
                        LEFT JOIN 
                            foods 
                        ON 
                            cart.fk_foodId = foods.food_id
                        WHERE 
                            cart.fkcustomer_id = @customer_id
                        ORDER BY 
                            cart.cart_id DESC;
                        ";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@customer_id", customer_id);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                Models.Cart cart = new Models.Cart
                                {
                                    cart_id = reader.GetInt32(reader.GetOrdinal("cart_id")),
                                    food_id = reader.IsDBNull(reader.GetOrdinal("fk_foodId")) ? 0 : reader.GetInt32(reader.GetOrdinal("fk_foodId")),
                                    customer_id = reader.IsDBNull(reader.GetOrdinal("fkcustomer_id")) ? 0 : reader.GetInt32(reader.GetOrdinal("fkcustomer_id")),
                                    quantity = reader.IsDBNull(reader.GetOrdinal("quantity")) ? 0 : reader.GetInt32(reader.GetOrdinal("quantity")),
                                    total_amount = reader.IsDBNull(reader.GetOrdinal("total_amount")) ? 0 : reader.GetDecimal(reader.GetOrdinal("total_amount")),
                                    food_category = reader.IsDBNull(reader.GetOrdinal("food_category")) ? string.Empty : reader.GetString(reader.GetOrdinal("food_category")),
                                    food_name = reader.IsDBNull(reader.GetOrdinal("food_name")) ? string.Empty : reader.GetString(reader.GetOrdinal("food_name")),
                                    price = reader.IsDBNull(reader.GetOrdinal("price")) ? 0m : reader.GetDecimal(reader.GetOrdinal("price"))
                                };

                                cartList.Add(cart);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading cart data: {ex.Message}");
                throw;
            }

            return cartList;
        }
        public async Task<int> DeleteCart(int cartId)
        {
            if (cartId <= 0)
            {
                throw new ArgumentException("Invalid cart ID.");
            }

            const string sql = "DELETE FROM cart WHERE cart_id = @cart_id;";

            using (var connection = new MySqlConnection(Connector.myConnection()))
            {
                try
                {
                    await connection.OpenAsync();

                    using (var command = new MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@cart_id", cartId);

                        int rowsAffected = await command.ExecuteNonQueryAsync();
                        return rowsAffected;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deleting cart: {ex.Message}");
                    throw;
                }
            }
        }
        public async Task<int> DeleteSelect(Models.Cart cartItem)
        {
            // Validate input
            if (cartItem == null || cartItem.cart_id <= 0)
            {
                Console.WriteLine("Invalid cart item or cart ID.");
                throw new ArgumentException("Invalid cart item or cart ID.");
            }

            Console.WriteLine($"Attempting to delete cart item with ID: {cartItem.cart_id}, IsSelected: {cartItem.IsSelected}");

            const string sql = "DELETE FROM cart WHERE cart_id = @cart_id AND IsSelected = @IsSelected;";

            using (var connection = new MySqlConnection(Connector.myConnection()))
            {
                try
                {
                    await connection.OpenAsync();

                    using (var command = new MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@cart_id", cartItem.cart_id);
                        command.Parameters.AddWithValue("@IsSelected", cartItem.IsSelected);

                        int rowsAffected = await command.ExecuteNonQueryAsync();

                        if (rowsAffected == 0)
                        {
                            Console.WriteLine($"No rows deleted for cart_id: {cartItem.cart_id} and IsSelected: {cartItem.IsSelected}");
                        }
                        else
                        {
                            Console.WriteLine($"Deleted cart item with ID: {cartItem.cart_id}, Rows affected: {rowsAffected}");
                        }

                        return rowsAffected;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deleting cart: {ex.Message}");
                    throw;
                }
            }
        }
        public async Task InsertCartItemAsync(Models.Cart cartItem)
        {

            using (var connection = new MySqlConnection(Connector.myConnection()))
            {
                await connection.OpenAsync();

                string query = @"
           INSERT INTO orders ( fkfood_id, fkcustomer_id, total_amount, IsSelected)
                VALUES ( @fkfood_id, @fkcustomer_id, @total_amount, @IsSelected);
        ";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@fkcustomer_id", cartItem.customer_id);
                    command.Parameters.AddWithValue("@fkfood_id", cartItem.food_id);
                    command.Parameters.AddWithValue("@total_amount", cartItem.total_amount);
                    command.Parameters.AddWithValue("@IsSelected", cartItem.IsSelected);

                    await command.ExecuteNonQueryAsync();
                }
            }
          

        }
    }

    }

