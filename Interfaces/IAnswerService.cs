using WeatherApi.Models.Requests;
using WeatherApi.Models.Responses;

namespace WeatherApi.Interfaces
{
    public interface IAnswerService
    {
        IEnumerable<AnswerResponse> GetAll();
        AnswerResponse GetById(int id);
        AnswerResponse Create(AnswerRequest request);
        AnswerResponse Update(int id, AnswerRequest request);
        bool Delete(int id);
    }
}