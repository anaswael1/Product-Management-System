using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductManagmentSystem.Models;
using ProductManagmentSystem.Models.Repositories;

namespace ProductManagmentSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserApiController (IUserRepository _userRepository) : ControllerBase
    {
        
        public UserApiController(IUserRepository userRepository)
        {
            this._userRepository = userRepository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_userRepository.GetUsers());
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            User user = _userRepository.GetUserById(id);
            if (user is null)
                return NotFound();

            return Ok(user);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(User user, string UserName, string Password)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _userRepository.AddUser(user, UserName, Password);
            return Ok(user);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            User user = _userRepository.GetUserById(id);
            if (user is null)
                return NotFound();

            _userRepository.DeleteUser(user);
            return GetAll();
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public IActionResult Update(User user)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            User existingUser = _userRepository.GetUserById(user.Id);
            if (existingUser is null)
            {
                return NotFound();
            }

            _userRepository.UpdateUser(existingUser);
            return Ok();
        }

    }
}
