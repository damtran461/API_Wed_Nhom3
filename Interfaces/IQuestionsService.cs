using WeatherApi.Models.Requests;
using WeatherApi.Models.Responses;

namespace WeatherApi.Interfaces
{
    public interface IQuestionsService
    {
        IEnumerable<QuestionsResponse> GetAll();
        QuestionsResponse GetById(int id);
        QuestionsResponse Create(QuestionsRequest request);
        QuestionsResponse Update(int id, QuestionsRequest request);
        bool Delete(int id);
    }
}