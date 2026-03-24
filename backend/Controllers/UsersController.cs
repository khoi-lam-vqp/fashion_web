using System;
using System.Threading.Tasks;
using FashionApp.DTOs.Auth;
using FashionApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FashionApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "admin")]
    public class UsersController : ControllerBase
    {
        private readonly IAuthService _authService;
        // In a real application, you might inject a specialized IUserService instead,
        // but since IAuthService already contains GetProfileAsync and UpdateProfileAsync, we can use it.
        // Wait, IAuthService doesn't have Delete. 
        public UsersController(IAuthService authService)
        {
            _authService = authService;
        }

        // GET: api/users
        // This is already available via AuthController.GetAllUsers(), but good to have here too
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var response = await _authService.GetAllUsersAsync();
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/users/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var response = await _authService.GetProfileAsync(id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // PUT: api/users/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateProfileDto request)
        {
            try
            {
                var response = await _authService.UpdateProfileAsync(id, request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/users/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var success = await _authService.DeleteUserAsync(id);
                if (success) return Ok(new { message = "Xoá người dùng thành công" });
                return NotFound(new { message = "Không tìm thấy người dùng" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
