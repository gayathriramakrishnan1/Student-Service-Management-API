using AadharDetail.BusinessLogic.IBusinessLogic;
using AadharDetail.Entity.Request;
using AadharDetail.Entity.Response;
using Microsoft.AspNetCore.Mvc;

namespace AadharDetail.Controllers
{
    [ApiController]
    [Route("api/v1/user")]
    public class UserController(IUserBl userBl) : ControllerBase
    {
       
        [HttpGet("aadhar/{id}")]
        public async Task<IActionResult> GetAadharByUserId(int id)
        {
            UserAadharResponse result = await userBl.GetAadharByUserId(id);

            if (result == null)
                return NotFound(" not found");

            return Ok(result);
        }
        [HttpPost("aadhar")]
        public async Task<IActionResult> AddUserWithAadhar([FromBody] UserAadharRequest request)
        {
            string result = await userBl.AddUserWithAadhar(request);
            return Ok(result);
        }
        [HttpPut("aadhar/{id}")]
        public async Task<IActionResult> UpdateUserWithAadhar(int id, [FromBody] UserAadharRequest request)
        { int result = await userBl.UpdateUserWithAadhar(id, request);

                if (result==null)
                    return NotFound(" not found");

                return Ok("Updated Successfully");
          
        }
        [HttpDelete("aadhar/{id}")]
        public async Task<IActionResult> DeleteUserWithAadhar(int id)
        {
           
                string result = await userBl.DeleteUserWithAadhar(id);
                return Ok(result);
            
           
        }
    }
}
