using WeatherApi.Models.Requests;
using WeatherApi.Models.Responses;

namespace WeatherApi.Interfaces
{
    public interface ISubjectService
    {
        IEnumerable<SubjectResponse> GetAll();
        SubjectResponse GetById(int id);
        SubjectResponse Create(SubjectRequest request);
        SubjectResponse Update(int id, SubjectRequest request);
        bool Delete(int id);
    }
}