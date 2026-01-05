using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;
namespace FoodHub.Models
{
    class Favorite
    {
        public int favorite_id { get; set; }
        public int fkfood_id { get; set; }
        public int fkcustomer_id { get; set; }

    }
}
