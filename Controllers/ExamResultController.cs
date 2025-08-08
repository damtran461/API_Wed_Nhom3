using Microsoft.AspNetCore.Mvc;
using WeatherApi.Models.Requests;
using WeatherApi.Interfaces;

namespace WeatherApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExamResultController : ControllerBase
    {
        private readonly IExamResultService _examResultService;
        public ExamResultController(IExamResultService examResultService)
        {
            _examResultService = examResultService;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_examResultService.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var r = _examResultService.GetById(id);
            if (r == null) return NotFound();
            return Ok(r);
        }

        [HttpPost]
        public IActionResult Create(ExamResultRequest request)
        {
            var r = _examResultService.Create(request);
            return CreatedAtAction(nameof(GetById), new { id = r.ResultId }, r);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, ExamResultRequest request)
        {
            var r = _examResultService.Update(id, request);
            if (r == null) return NotFound();
            return Ok(r);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var success = _examResultService.Delete(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}