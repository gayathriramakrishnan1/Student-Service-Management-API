using HotelDetail.BusinessLogic.IBusinessLogic;
using HotelDetail.Entity.Request;
using HotelDetail.Entity.Response;
using Microsoft.AspNetCore.Mvc;

namespace HotelDetail.Controllers
{
    [ApiController]
    [Route("api/v1/food")]
    public class FoodController(IUserBl userBl) : ControllerBase
    {
        [HttpGet("customer-food/{id}")]
        public async Task<IActionResult> GetFoodsByCustomerId(int id)
        {
            var result = await userBl.GetFoodsByCustomerId(id);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateFood([FromBody] CustomerFoodRequest request)
        {
            var result = await userBl.CreateFood(request);
            return Ok(result);
        }

        [HttpPut("customer-food/{id}")]
        public async Task<IActionResult> UpdateCustomerFood(int id, CustomerFoodRequest request)
        {
            var result = await userBl.UpdateCustomerFood(id, request); // ✅ FIXED
            return Ok(result);
        }

        [HttpDelete("customer-food/{id}")]
        public async Task<IActionResult> DeleteFood(int id)
        {
            var result = await userBl.DeleteFood(id);

            if (result == null)
                return NotFound();

            return Ok(result);
        }
    }
}