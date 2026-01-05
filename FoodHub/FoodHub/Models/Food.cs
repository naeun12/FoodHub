using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodHub.Models
{
    class Food
    {
        public int Id { get; set; }
        public string FoodName { get; set; }
        public string FoodDescription { get; set; }
        public string FoodCategory { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public decimal rateResult { get; set; }
        public DateTime ExpirationDate { get; set; } = DateTime.Now;
        public string Images { get; set; }
    }
}
