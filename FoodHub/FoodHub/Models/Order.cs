using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodHub.Models
{
    class Order 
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
        private string _reviewMessage;
        public string ReviewMessage
        {
            get => _reviewMessage;
            set
            {
                if (_reviewMessage != value)
                {
                    _reviewMessage = value;
                    OnPropertyChanged(nameof(ReviewMessage)); // Notify the UI of changes
                }
            }
        }
        private double _ratingValue;
        public double RatingValue
        {
            get => _ratingValue;
            set
            {
                if (_ratingValue != value)
                {
                    _ratingValue = value;
                    OnPropertyChanged(nameof(RatingValue));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }




    }
}
