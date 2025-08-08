using Microsoft.AspNetCore.Mvc;
using WeatherApi.Models.Requests;
using WeatherApi.Interfaces;

namespace WeatherApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExamController : ControllerBase
    {
        private readonly IExamService _examService;
        public ExamController(IExamService examService)
        {
            _examService = examService;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_examService.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var e = _examService.GetById(id);
            if (e == null) return NotFound();
            return Ok(e);
        }

        [HttpPost]
        public IActionResult Create(ExamRequest request)
        {
            var e = _examService.Create(request);
            return CreatedAtAction(nameof(GetById), new { id = e.ExamId }, e);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, ExamRequest request)
        {
            var e = _examService.Update(id, request);
            if (e == null) return NotFound();
            return Ok(e);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var success = _examService.Delete(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}