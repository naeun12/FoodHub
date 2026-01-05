using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodHub.Shared.Models
{
    public class Orders
    {
        public int order_id { get; set; }
        public int fkfood_id { get; set; }
        public int fkcustomer_id { get; set; }
        public string status { get; set; }
        public string food_name { get; set; }
        public string food_category { get; set; }
        public int quantity { get; set; }
        public DateTime? order_date { get; set; }
        public decimal total_amount { get; set; }
        public decimal price { get; set; }

        public string customer_lastname { get; set; }
        public string customer_name { get; set; }
        public string image { get; set; }
        }
      

    }

