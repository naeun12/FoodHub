using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;
namespace FoodHub.Models
{
    class Cart
    {

        public int cart_id { get; set; }
        public int food_id { get; set; }
        public int customer_id { get; set; }
        public int quantity { get; set; }
        public decimal total_amount { get; set; }
        public string status { get; set; }

        public string food_name { get; set; }
        public string food_category { get; set; }

        public decimal price { get; set; }
        public bool IsSelected { get; set; }
      
    }
}
