namespace HotelDetail.Entity.Request
{
    public class CustomerFoodRequest
    {
        public string CustomerName { get; set; } = string.Empty;

       
        public List<FoodItem> Foods { get; set; } = new();
    }

    public class FoodItem
    {
        public int Id { get; set; }             
        public string FoodName { get; set; } = string.Empty;
    }
}