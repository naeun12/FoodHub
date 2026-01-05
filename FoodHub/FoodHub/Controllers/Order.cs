using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;

namespace FoodHub.Controllers
{
    class Order
    {
        private string _connectionString;
        public Order(string connectionString)
        {
            _connectionString = connectionString;
        }
        public async Task<List<Models.Order>> GetOrdersAsync(int customer_id)
        {
            List<Models.Order> orderlist = new List<Models.Order>();

            try
            {
                System.Diagnostics.Debug.WriteLine($"Opening connection for customer ID: {customer_id}");

                using (var connection = new MySqlConnection(Controllers.Connector.myConnection()))
                {
                    await connection.OpenAsync();

                    string query = @"
                SELECT 
                    orders.order_id,
                    orders.fkfood_id,
                    orders.fkcustomer_id,
                    orders.date_order,
                    orders.STATUS,
                    orders.total_amount,
                    foods.food_name,
                    foods.price,
                    foods.food_category
                FROM 
                    orders
                INNER JOIN 
                    foods ON orders.fkfood_id = foods.food_id
                WHERE 
                    orders.fkcustomer_id = @customer_id AND orders.STATUS = 'PENDING'
                ORDER BY 
                    orders.order_id DESC;
            ";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@customer_id", customer_id);

                        System.Diagnostics.Debug.WriteLine("Executing query...");

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (!reader.HasRows)
                            {
                                System.Diagnostics.Debug.WriteLine("No rows found for the given customer ID.");
                                return orderlist; 
                            }

                            while (await reader.ReadAsync())
                            {
                                Models.Order order = new Models.Order
                                {
                                    order_id = reader.IsDBNull(reader.GetOrdinal("order_id")) ? 0 : reader.GetInt32("order_id"),
                                    fkfood_id = reader.IsDBNull(reader.GetOrdinal("fkfood_id")) ? 0 : reader.GetInt32("fkfood_id"),
                                    fkcustomer_id = reader.IsDBNull(reader.GetOrdinal("fkcustomer_id")) ? 0 : reader.GetInt32("fkcustomer_id"),
                                    order_date = reader.IsDBNull(reader.GetOrdinal("date_order")) ? (DateTime?)null : reader.GetDateTime("date_order"),
                                    status = reader.IsDBNull(reader.GetOrdinal("STATUS")) ? string.Empty : reader.GetString("STATUS"),
                                    total_amount = reader.IsDBNull(reader.GetOrdinal("total_amount")) ? 0m : reader.GetDecimal("total_amount"),

                                    food_name = reader.IsDBNull(reader.GetOrdinal("food_name")) ? string.Empty : reader.GetString("food_name"),
                                    price = reader.IsDBNull(reader.GetOrdinal("price")) ? 0m : reader.GetDecimal("price"),
                                    food_category = reader.IsDBNull(reader.GetOrdinal("food_category")) ? string.Empty : reader.GetString("food_category")
                                };

                              
                                order.quantity = 1;

                                orderlist.Add(order);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading orders data: {ex.Message}");
                throw;
            }

            System.Diagnostics.Debug.WriteLine($"Loaded {orderlist.Count} orders for customer ID: {customer_id}");
            return orderlist;
        }
        public async Task<int> DeleteOrder(int orderId)
        {
            if (orderId <= 0)
            {
                throw new ArgumentException("Invalid cart ID.");
            }

            const string sql = "DELETE FROM orders WHERE order_id = @order_id;";

            using (var connection = new MySqlConnection(Connector.myConnection()))
            {
                try
                {
                    await connection.OpenAsync();

                    using (var command = new MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@order_id", orderId);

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
    }
    }



