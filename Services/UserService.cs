using WeatherApi.Interfaces;
using WeatherApi.Models.Requests;
using WeatherApi.Models.Responses;
using WeatherApi.Models;
using WeatherApi.Data;
using System.Collections.Generic;
using System.Linq;

namespace WeatherApi.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<UserResponse> GetAll()
        {
            return _context.Users.Select(u => new UserResponse
            {
                UserId = u.UserId,
                FullName = u.FullName,
                Email = u.Email
            }).ToList();
        }

        public UserResponse GetById(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return new UserResponse();

            return new UserResponse
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email
            };
        }

        public UserResponse Create(UserRequest request)
        {
            var user = new User
            {
                FullName = request.FullName,
                Email = request.Email
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return new UserResponse
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email
            };
        }

        public UserResponse Update(int id, UserRequest request)
        {
            var user = _context.Users.Find(id);
            if (user == null) return new UserResponse();

            user.FullName = request.FullName;
            user.Email = request.Email;

            _context.SaveChanges();

            return new UserResponse
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email
            };
        }
        public bool Delete(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null)
            {
                return false;
            }

            _context.Users.Remove(user);
            _context.SaveChanges();

            return true;
        }

    }
    
}
