using FoodHub.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;

namespace FoodHub.Shared.Controller
{
    
  public class OrderManagement
    {
        public readonly string _connectionstring;
        public OrderManagement(string connectionstring)
        {
            _connectionstring = connectionstring;
        }
        public async Task<List<Models.Orders>> LoadOrder(int pageNumber, int pageSize)
        {
            var orders = new List<Models.Orders>();

            try
            {
                using (var connection = new MySqlConnection(_connectionstring))
                {
                    await connection.OpenAsync();

                    int offset = (pageNumber - 1) * pageSize;

                   
                    string query = @"
                SELECT 
                    orders.order_id,
                    orders.fkcustomer_id,
                    orders.fkfood_id,
                    orders.quantity,
                    orders.total_amount,
                    orders.date_order,
                    orders.status,
                    customer.Customer_firstname,
                    foods.food_name,
                    foods.price AS food_price,
                    foods.images AS food_image
                FROM orders
                INNER JOIN customer 
                    ON orders.fkcustomer_id = customer.customer_id
                INNER JOIN foods 
                    ON orders.fkfood_id = foods.food_id
                    ORDER BY orders.order_id DESC
                LIMIT @PageSize OFFSET @Offset;";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        // Add parameters to prevent SQL injection
                        command.Parameters.AddWithValue("@PageSize", pageSize);
                        command.Parameters.AddWithValue("@Offset", offset);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var order = new Models.Orders
                                {
                                    order_id = reader.IsDBNull(reader.GetOrdinal("order_id")) ? 0 : reader.GetInt32("order_id"),
                                    fkcustomer_id = reader.IsDBNull(reader.GetOrdinal("fkcustomer_id")) ? 0 : reader.GetInt32("fkcustomer_id"),
                                    fkfood_id = reader.IsDBNull(reader.GetOrdinal("fkfood_id")) ? 0 : reader.GetInt32("fkfood_id"),
                                    quantity = reader.IsDBNull(reader.GetOrdinal("quantity")) ? 0 : reader.GetInt32("quantity"),
                                    total_amount = reader.IsDBNull(reader.GetOrdinal("total_amount")) ? 0 : reader.GetDecimal("total_amount"),
                                   
                                    status = reader.IsDBNull(reader.GetOrdinal("status")) ? "Unknown" : reader.GetString("status"),
                                    order_date = reader.IsDBNull(reader.GetOrdinal("date_order")) ? DateTime.MinValue : reader.GetDateTime("date_order"),
                                    customer_name = reader.IsDBNull(reader.GetOrdinal("Customer_firstname")) ? "Unknown" : reader.GetString("Customer_firstname"),
                                    food_name = reader.IsDBNull(reader.GetOrdinal("food_name")) ? "Unknown" : reader.GetString("food_name"),
                                    price = reader.IsDBNull(reader.GetOrdinal("food_price")) ? 0 : reader.GetDecimal("food_price"),
                                    image = reader.IsDBNull(reader.GetOrdinal("food_image")) ? "default_image.jpg" : reader.GetString("food_image")
                                };
                                orders.Add(order);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading orders: {ex.Message}");
                throw;
            }

            return orders;
        }
        public async Task<bool> DeleteOrder(int orderId)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionstring))
                {
                    await connection.OpenAsync();
                    var command = new MySqlCommand("DELETE FROM orders WHERE order_id = @Id", connection);
                    command.Parameters.AddWithValue("@Id", orderId);

                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    return rowsAffected > 0; // Return true if at least one row was deleted
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting order: {ex.Message}");
                return false; // Return false if an exception occurs
            }
        }
        public async Task<bool> UpdateOrder(int id, Models.Orders updateOrder)
        {
            // Validate input parameters
            if (id <= 0)
            {
                throw new ArgumentException("Invalid order ID. ID must be greater than zero.");
            }

            if (string.IsNullOrEmpty(updateOrder?.status))
            {
                throw new ArgumentException("Status cannot be null or empty.");
            }

            try
            {
                using (var connection = new MySqlConnection(_connectionstring))
                {
                    await connection.OpenAsync();

                    var query = "UPDATE orders SET status = @status WHERE order_id = @id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@status", updateOrder.status);
                        command.Parameters.AddWithValue("@id", id);

                        int rowsAffected = await command.ExecuteNonQueryAsync();

                        // Log the update operation
                        Console.WriteLine($"Updated order {id} with status: {updateOrder.status}");

                        // Return true if at least one row was updated
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the error for debugging purposes
                Console.WriteLine($"Error updating order {id}: {ex.Message}");

                // Optionally rethrow the exception or handle it as needed
                throw;
            }
        }

    }
}
