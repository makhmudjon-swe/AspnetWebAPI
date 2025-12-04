using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Webapp.DTO;
using WebappWithEntity.Abstraction;
using WebappWithEntity.Models;

namespace Webapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserDbContext _userDbContext;

        public UserController(IUserDbContext userDbContext)
        {
            _userDbContext = userDbContext;
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<IActionResult> GetUsers()
        {
            IAsyncEnumerable<User> users = _userDbContext.Users.AsAsyncEnumerable<User>();

            return Ok(users);

        }

        [HttpGet]
        [Route("[action]")]
        public async Task<IActionResult> GetUserById([FromQuery]Guid id)
        {
            var user = await _userDbContext.Users.FindAsync(id);

            return Ok(user);
        }

        [HttpPost]
        [Route("[action]")]

        public async Task<IActionResult> AddUser([FromBody]UserDTO dto)
        {
            if(dto != null)
            {
                User user = new User()
                {
                    Age = dto.Age,
                    FullName = dto.FullName,
                    Login = dto.Login,
                    Password = dto.Password
                };
                
                _userDbContext.Users.Add(user);
                await _userDbContext.SaveChangesAsync();

                return Created("uri",user);

            }
            else
            {
                return BadRequest("Object cannot be null");
            }
           
        }

        [HttpPut]
        [Route("[action]")]
        public async Task<IActionResult> UpdateUser([FromQuery]Guid id,[FromBody] UserDTO dto)
        {
            if( dto != null)
            {
                User user = new User()
                {
                    Id = id,
                    Age = dto.Age,
                    FullName = dto.FullName,
                    Login = dto.Login,
                    Password = dto.Password
                };

                _userDbContext.Users.Update(user);
                await _userDbContext.SaveChangesAsync();
                return Ok(user);
            }
            else
            {
                return BadRequest("User cannot be null");
            }
        }

        [HttpDelete]
        [Route("[action]")]
        public async Task<IActionResult> DeleteUser([FromQuery] Guid id)
        {
            User? user = _userDbContext.Users.Find(id);

            if(user != null)
            {
                _userDbContext.Users.Remove(user);
                await _userDbContext.SaveChangesAsync();
                return Ok("User successfuly deleted");
            }

            return NotFound("User not found");
        }
    }

  
}
