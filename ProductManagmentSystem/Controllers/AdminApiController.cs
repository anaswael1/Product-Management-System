using Microsoft.AspNetCore.Mvc;
using ProductManagmentSystem.Models;

namespace ProductManagmentSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminApiController : ControllerBase
    {
        AppDbContext _context = new();
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Admins.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            Admin admin = _context.Admins.FirstOrDefault(a => a.Id == id)!;
            if (admin is null)
                return NotFound();
            return Ok(admin);
        }

        [HttpDelete("{id}")]
        [Route("api/delete/{id}")]
        public IActionResult Delete(int id)
        {
            Admin admin = _context.Admins.FirstOrDefault(a => a.Id == id)!;
            if (admin is null)
                return NotFound();

            _context.Admins.Remove(admin);
            _context.SaveChanges();
            return GetAll();
        }
    }
}