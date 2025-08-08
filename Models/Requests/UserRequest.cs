namespace WeatherApi.Models.Requests
{
    public class UserRequest
    {
       public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // hoặc bạn cho phép frontend nhập
    }
}
