using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodHub.Models
{
    class Review
    {
        public int review_id { get; set; }
        public int fkfood_id { get; set; }


        public int fkcustomer_id { get; set; }
        public string message { get; set; }
        public double rate { get; set; }
        public string FoodName { get; set; }
        public decimal Price { get; set; }
        public string Images { get; set; }
        public double AvgRating { get; set; }

        public string FoodCategory { get; set; }


    }
}
