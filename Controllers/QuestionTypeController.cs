using Microsoft.AspNetCore.Mvc;
using WeatherApi.Models.Requests;
using WeatherApi.Models.Responses;
using WeatherApi.Interfaces; // Sử dụng interface thay vì service trực tiếp

namespace WeatherApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuestionTypeController : ControllerBase
    {
        private readonly IQuestionTypeService _questionTypeService;

        public QuestionTypeController(IQuestionTypeService questionTypeService)
        {
            _questionTypeService = questionTypeService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var questionTypes = _questionTypeService.GetAll();
            return Ok(questionTypes);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var questionType = _questionTypeService.GetById(id);
            if (questionType == null)
                return NotFound();

            return Ok(questionType);
        }

        [HttpPost]
        public IActionResult Create(QuestionTypeRequest request)
        {
            var questionType = _questionTypeService.Create(request);
            return CreatedAtAction(nameof(GetById), new { id = questionType.Id }, questionType);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, QuestionTypeRequest request)
        {
            var questionType = _questionTypeService.Update(id, request);
            if (questionType == null)
                return NotFound();

            return Ok(questionType);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var success = _questionTypeService.Delete(id);
            if (!success)
                return NotFound();

            return NoContent();
        }
    }
}