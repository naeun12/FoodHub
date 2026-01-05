using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySqlConnector;
using FoodHub.Shared.Models;

namespace FoodHub.Shared.Controller
{
    public class CustomerDb
    {
        private readonly string _connectionstring;

        public CustomerDb(string connectionstring)
        {
            _connectionstring = connectionstring;
        }

        public async Task<List<Customer>> LoadCustomer(int pageNumber, int pageSize)
        {
            var customers = new List<Customer>();
            try
            {
                using (var connection = new MySqlConnection(_connectionstring))
                {
                    await connection.OpenAsync();

                    int offset = (pageNumber - 1) * pageSize;
                    string query = $"SELECT * FROM customer LIMIT {pageSize} OFFSET {offset}";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var customerData = new Customer
                                {
                                    Customer_id = reader.GetInt32("customer_id"),
                                    Customer_firstname = reader.IsDBNull(reader.GetOrdinal("Customer_firstname")) ? string.Empty : reader.GetString("Customer_firstname"),
                                    Customer_lastname = reader.IsDBNull(reader.GetOrdinal("Customer_lastname")) ? string.Empty : reader.GetString("Customer_lastname"),
                                    Customer_email = reader.IsDBNull(reader.GetOrdinal("Customer_email")) ? string.Empty : reader.GetString("Customer_email")
                                };

                                customers.Add(customerData);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Corrected the error message to reflect the correct context
                throw new Exception("Error loading customer data from the database", ex);
            }

            return customers;
        }
    }
}
