using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodHub.Controllers
{
    class Connector
    {

        public static string myConnection()
        {
            return "Server=localhost;Port=3306;Database=foodhub;User=root;Password=root;";
        }

        
    }
  
}
