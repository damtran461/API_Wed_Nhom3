using Microsoft.AspNetCore.Mvc;
using WeatherApi.Models.Requests;
using WeatherApi.Interfaces;

namespace WeatherApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuestionsController : ControllerBase
    {
        private readonly IQuestionsService _questionsService;
        public QuestionsController(IQuestionsService questionsService)
        {
            _questionsService = questionsService;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_questionsService.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var q = _questionsService.GetById(id);
            if (q == null) return NotFound();
            return Ok(q);
        }

        [HttpPost]
        public IActionResult Create(QuestionsRequest request)
        {
            var q = _questionsService.Create(request);
            return CreatedAtAction(nameof(GetById), new { id = q.Id }, q);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, QuestionsRequest request)
        {
            var q = _questionsService.Update(id, request);
            if (q == null) return NotFound();
            return Ok(q);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var success = _questionsService.Delete(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}