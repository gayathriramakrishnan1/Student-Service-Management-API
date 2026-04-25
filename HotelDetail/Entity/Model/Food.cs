using System.Collections.Generic;

namespace HotelDetail.Entity.Model
{
    public class Food
    {
        public int Id { get; set; }

        public string FoodName { get; set; } = string.Empty;

        public List<CustomerFood> CustomerFoods { get; set; } = new();
    }
}