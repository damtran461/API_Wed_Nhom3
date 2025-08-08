using WeatherApi.Models.Requests;
using WeatherApi.Models.Responses;

namespace WeatherApi.Interfaces
{
    public interface IExamService
    {
        IEnumerable<ExamResponse> GetAll();
        ExamResponse GetById(int id);
        ExamResponse Create(ExamRequest request);
        ExamResponse Update(int id, ExamRequest request);
        bool Delete(int id);
    }
}