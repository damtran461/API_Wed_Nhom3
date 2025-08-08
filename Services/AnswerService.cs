using WeatherApi.Models;
using WeatherApi.Models.Requests;
using WeatherApi.Models.Responses;
using WeatherApi.Data;
using WeatherApi.Interfaces;

namespace WeatherApi.Services
{
    public class AnswerService : IAnswerService
    {
        private readonly AppDbContext _context;
        public AnswerService(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<AnswerResponse> GetAll()
        {
            return _context.Answers.Select(a => new AnswerResponse
            {
                AnswerId = a.AnswerId,
                QuestionId = a.QuestionId,
                Content = a.Content,
                IsCorrect = a.IsCorrect
            }).ToList();
        }

        public AnswerResponse GetById(int id)
        {
            var a = _context.Answers.Find(id);
            if (a == null) return null;
            return new AnswerResponse
            {
                AnswerId = a.AnswerId,
                QuestionId = a.QuestionId,
                Content = a.Content,
                IsCorrect = a.IsCorrect
            };
        }

        public AnswerResponse Create(AnswerRequest request)
        {
            var a = new Answer
            {
                QuestionId = request.QuestionId,
                Content = request.Content,
                IsCorrect = request.IsCorrect
            };
            _context.Answers.Add(a);
            _context.SaveChanges();
            return new AnswerResponse
            {
                AnswerId = a.AnswerId,
                QuestionId = a.QuestionId,
                Content = a.Content,
                IsCorrect = a.IsCorrect
            };
        }

        public AnswerResponse Update(int id, AnswerRequest request)
        {
            var a = _context.Answers.Find(id);
            if (a == null) return null;
            a.QuestionId = request.QuestionId;
            a.Content = request.Content;
            a.IsCorrect = request.IsCorrect;
            _context.SaveChanges();
            return new AnswerResponse
            {
                AnswerId = a.AnswerId,
                QuestionId = a.QuestionId,
                Content = a.Content,
                IsCorrect = a.IsCorrect
            };
        }

        public bool Delete(int id)
        {
            var a = _context.Answers.Find(id);
            if (a == null) return false;
            _context.Answers.Remove(a);
            _context.SaveChanges();
            return true;
        }
    }
}