using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace FoodHub.Shared.Models
{
  public class Customer
    {
        public int Customer_id { get; set; }
        public string Customer_firstname { get; set; }
        public string Customer_lastname { get; set; }
        public string Customer_email { get; set; }

        public string password { get; set; }
    }
}
