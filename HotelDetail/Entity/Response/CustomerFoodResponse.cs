using HotelDetail.Entity.Request;
using HotelDetail.Migrations;

namespace HotelDetail.Entity.Response
{
    public class CustomerFoodResponse
    {
        public string CustomerName { get; set; }

        public List<string> Foods { get; set; }
    }
}
