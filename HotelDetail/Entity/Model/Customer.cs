using System.Collections.Generic;

namespace HotelDetail.Entity.Model
{
    public class Customer
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

       
        public List<CustomerFood> CustomerFoods { get; set; } = new();
    }
}