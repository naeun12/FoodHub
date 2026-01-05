using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;

namespace FoodHub.Shared.Controller
{
    public class salesController
    {
        public readonly string _connectionstring;
        public salesController(string connectionstring)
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
                   
                    orders.total_amount,
                    orders.date_order,
                    orders.status,
                    foods.food_id
               
              
                FROM orders
              
                INNER JOIN foods 
                    ON orders.fkfood_id = foods.food_id
                WHERE orders.status = 'SUCCESS'
                    ORDER BY orders.order_id DESC
                LIMIT @PageSize OFFSET @Offset;";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PageSize", pageSize);
                        command.Parameters.AddWithValue("@Offset", offset);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var order = new Models.Orders
                                {
                                    order_id = reader.IsDBNull(reader.GetOrdinal("order_id")) ? 0 : reader.GetInt32("order_id"),
                                    
                                    total_amount = reader.IsDBNull(reader.GetOrdinal("total_amount")) ? 0 : reader.GetDecimal("total_amount"),

                                    status = reader.IsDBNull(reader.GetOrdinal("status")) ? "Unknown" : reader.GetString("status"),
                                    order_date = reader.IsDBNull(reader.GetOrdinal("date_order")) ? DateTime.MinValue : reader.GetDateTime("date_order"),
                                   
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
    }
}
