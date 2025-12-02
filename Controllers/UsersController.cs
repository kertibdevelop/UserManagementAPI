using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _repo;

        public UsersController(IUserRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            if(await Security.apiKeyIsValidAsync(Request.Headers["x-api-key"]) == false){
                return Unauthorized("Invalid API Key.");
            }
            var users = await _repo.GetAllAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            if(await Security.apiKeyIsValidAsync(Request.Headers["x-api-key"]) == false){
                return Unauthorized("Invalid API Key.");
            }

            if (await _repo.IsIdValidAsync(id)==false) return BadRequest("Id does not exist.");

            var user = await _repo.GetByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] User user)
        {
            if(await Security.apiKeyIsValidAsync(Request.Headers["x-api-key"]) == false){
                return Unauthorized("Invalid API Key.");
            }

            if(String.IsNullOrEmpty(user.FirstName) || String.IsNullOrEmpty(user.LastName) || String.IsNullOrEmpty(user.Email)){
                return BadRequest("FirstName, LastName and Email are required.");
            }
            if(await _repo.IsEmailUniqueAsync(user.Email) == false){
                return BadRequest("Email must be unique.");
            }
            if(await _repo.IsEmailValidAsync(user.Email) == false){
                return BadRequest("Email format is invalid.");
            }
            
            var created = await _repo.CreateAsync(user);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] User user)
        {
            if(await Security.apiKeyIsValidAsync(Request.Headers["x-api-key"]) == false){
                return Unauthorized("Invalid API Key.");
            }

            if (await _repo.IsIdValidAsync(id)==false) return BadRequest("Id does not exist.");
            Console.WriteLine("Updating user:"+user.ToString());
            var updated = await _repo.UpdateAsync(id,user);
            if (!updated) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            if(await Security.apiKeyIsValidAsync(Request.Headers["x-api-key"]) == false){
                return Unauthorized("Invalid API Key.");
            }
            
            if (await _repo.IsIdValidAsync(id)==false) return BadRequest("Id does not exist.");

            var deleted = await _repo.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
