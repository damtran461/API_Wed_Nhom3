using WeatherApi.Models.Requests;
using WeatherApi.Models.Responses;

namespace WeatherApi.Interfaces
{
    public interface IExamResultService
    {
        IEnumerable<ExamResultResponse> GetAll();
        ExamResultResponse GetById(int id);
        ExamResultResponse Create(ExamResultRequest request);
        ExamResultResponse Update(int id, ExamResultRequest request);
        bool Delete(int id);
    }
}