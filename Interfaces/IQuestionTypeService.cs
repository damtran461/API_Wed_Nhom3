using WeatherApi.Models.Requests;
using WeatherApi.Models.Responses;
using System.Collections.Generic;

namespace WeatherApi.Interfaces
{
    public interface IQuestionTypeService
    {
        IEnumerable<QuestionTypeResponse> GetAll();
        QuestionTypeResponse GetById(int id);
        QuestionTypeResponse Create(QuestionTypeRequest request);
        QuestionTypeResponse Update(int id, QuestionTypeRequest request);
        bool Delete(int id);
    }
}