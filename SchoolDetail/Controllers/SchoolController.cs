using Microsoft.AspNetCore.Mvc;
using SchoolDetail.BusinessLogic.IBusinessLogic;
using SchoolDetail.Entity.Request;
using System.Net;

namespace SchoolDetail.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SchoolController : ControllerBase
    {
        private readonly IUserBl _userBl;

        public SchoolController(IUserBl userBl)
        {
            _userBl = userBl; 
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentsBySchoolId(int id)
        {
            var result = await _userBl.GetStudentsBySchoolId(id);

            if (result == null)
                return NotFound("School not found");

            return Ok(result);
        }

       
        [HttpPost]
        public async Task<IActionResult> AddSchool([FromBody] SchoolRequest request)
        {
            var result = await _userBl.AddSchool(request);
            return StatusCode(201, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSchool(int id, [FromBody] SchoolRequest request)
        {
            var result = await _userBl.UpdateSchool(id, request);

            if (result == 0)
                return NotFound("School not found");

            return Ok("Updated Successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSchool(int id)
        {
            var result = await _userBl.DeleteSchool(id);

            if (result == 0)
                return NotFound("School not found");

            return Ok("Deleted Successfully");
        }
    }
}