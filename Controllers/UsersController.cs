using Microsoft.AspNetCore.Mvc;
using UserApi.Models;

namespace UserApi.Controllers
{
   [ApiController]
   [Route("api/[controller]")] 

   public class UserController : ControllerBase
    {
        private static List<User> users = new();

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(users);
        }

        [HttpGet("{id}")]

        public IActionResult Get(int id)
        {
            var user = users.FirstOrDefault(x => x.Id == id);
            return user == null ? NotFound() : Ok(user);
        }

        [HttpPost]
        public IActionResult Create(User user)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            users.Add(user);
            return Ok(user);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, User updated)
        {
            var user = users.FirstOrDefault(x => x.Id == id);
            if (user == null) return NotFound();

            user.Name = updated.Name;
            return Ok(user);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var user = users.FirstOrDefault(x => x.Id == id);
            if (user == null) return NotFound();

            users.Remove(user);
            return Ok();
        }
    }
}