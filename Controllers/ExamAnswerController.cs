using Microsoft.AspNetCore.Mvc;
using WeatherApi.Models.Requests;
using WeatherApi.Interfaces;

namespace WeatherApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExamAnswerController : ControllerBase
    {
        private readonly IExamAnswerService _examAnswerService;
        public ExamAnswerController(IExamAnswerService examAnswerService)
        {
            _examAnswerService = examAnswerService;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_examAnswerService.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var a = _examAnswerService.GetById(id);
            if (a == null) return NotFound();
            return Ok(a);
        }

        [HttpPost]
        public IActionResult Create(ExamAnswerRequest request)
        {
            var a = _examAnswerService.Create(request);
            return CreatedAtAction(nameof(GetById), new { id = a.ExamAnswerId }, a);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, ExamAnswerRequest request)
        {
            var a = _examAnswerService.Update(id, request);
            if (a == null) return NotFound();
            return Ok(a);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var success = _examAnswerService.Delete(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}