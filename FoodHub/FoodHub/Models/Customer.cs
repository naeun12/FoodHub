using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;
namespace FoodHub.Models
{
    class Customer
    {
        public int Customer_id { get; set; }
        public string Customer_firstName { get; set; }
        public string Customer_lastName { get; set; }
        public string Customer_email { get; set; }
        public string password { get; set; }

       
    }
}
