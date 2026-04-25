namespace HotelDetail.Entity.Model
{
    public class CustomerFood
    {
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        public int FoodId { get; set; }
        public Food Food { get; set; } = null!;
    }
}