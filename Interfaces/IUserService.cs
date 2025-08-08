namespace WeatherApi.Interfaces
{
    using WeatherApi.Models.Requests;
    using WeatherApi.Models.Responses;

    public interface IUserService
    {
        IEnumerable<UserResponse> GetAll();
        UserResponse GetById(int id);
        UserResponse Create(UserRequest request);
        UserResponse Update(int id, UserRequest request);
        bool Delete(int id);
    }
}
