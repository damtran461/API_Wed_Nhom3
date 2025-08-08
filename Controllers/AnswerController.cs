using Microsoft.AspNetCore.Mvc;
using WeatherApi.Models.Requests;
using WeatherApi.Interfaces;

namespace WeatherApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnswerController : ControllerBase
    {
        private readonly IAnswerService _answerService;
        public AnswerController(IAnswerService answerService)
        {
            _answerService = answerService;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_answerService.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var a = _answerService.GetById(id);
            if (a == null) return NotFound();
            return Ok(a);
        }

        [HttpPost]
        public IActionResult Create(AnswerRequest request)
        {
            var a = _answerService.Create(request);
            return CreatedAtAction(nameof(GetById), new { id = a.AnswerId }, a);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, AnswerRequest request)
        {
            var a = _answerService.Update(id, request);
            if (a == null) return NotFound();
            return Ok(a);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var success = _answerService.Delete(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}