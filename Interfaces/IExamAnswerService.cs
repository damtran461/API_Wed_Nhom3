using WeatherApi.Models.Requests;
using WeatherApi.Models.Responses;

namespace WeatherApi.Interfaces
{
    public interface IExamAnswerService
    {
        IEnumerable<ExamAnswerResponse> GetAll();
        ExamAnswerResponse GetById(int id);
        ExamAnswerResponse Create(ExamAnswerRequest request);
        ExamAnswerResponse Update(int id, ExamAnswerRequest request);
        bool Delete(int id);
    }
}