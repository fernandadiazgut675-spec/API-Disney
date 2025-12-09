using API_Disney.Models;
using API_Disney.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Disney.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DisneyController : ControllerBase
    {
        private readonly DisneyService _service;

        public DisneyController(DisneyService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<DisneyCharacter>>> GetAll()
        {
            var data = await _service.GetAllAsync();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _service.GetByIdAsync(id);

            if (item == null)
                return NotFound();

            return Ok(item);
        }
        
        

    }

}
