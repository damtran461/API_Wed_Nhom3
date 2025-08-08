using Microsoft.AspNetCore.Mvc;
using WeatherApi.Models.Requests;
using WeatherApi.Interfaces;

namespace WeatherApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubjectController : ControllerBase
    {
        private readonly ISubjectService _subjectService;
        public SubjectController(ISubjectService subjectService)
        {
            _subjectService = subjectService;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_subjectService.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var s = _subjectService.GetById(id);
            if (s == null) return NotFound();
            return Ok(s);
        }

        [HttpPost]
        public IActionResult Create(SubjectRequest request)
        {
            var s = _subjectService.Create(request);
            return CreatedAtAction(nameof(GetById), new { id = s.Id }, s);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, SubjectRequest request)
        {
            var s = _subjectService.Update(id, request);
            if (s == null) return NotFound();
            return Ok(s);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var success = _subjectService.Delete(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}