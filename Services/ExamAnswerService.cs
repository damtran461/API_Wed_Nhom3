using WeatherApi.Models;
using WeatherApi.Models.Requests;
using WeatherApi.Models.Responses;
using WeatherApi.Data;
using WeatherApi.Interfaces;

namespace WeatherApi.Services
{
    public class ExamAnswerService : IExamAnswerService
    {
        private readonly AppDbContext _context;
        public ExamAnswerService(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<ExamAnswerResponse> GetAll()
        {
            return _context.ExamAnswers.Select(a => new ExamAnswerResponse
            {
                ExamAnswerId = a.ExamAnswerId,
                ResultId = a.ResultId,
                QuestionId = a.QuestionId,
                AnswerId = a.AnswerId
            }).ToList();
        }

        public ExamAnswerResponse GetById(int id)
        {
            var a = _context.ExamAnswers.Find(id);
            if (a == null) return null;
            return new ExamAnswerResponse
            {
                ExamAnswerId = a.ExamAnswerId,
                ResultId = a.ResultId,
                QuestionId = a.QuestionId,
                AnswerId = a.AnswerId
            };
        }

        public ExamAnswerResponse Create(ExamAnswerRequest request)
        {
            var a = new ExamAnswer
            {
                ResultId = request.ResultId,
                QuestionId = request.QuestionId,
                AnswerId = request.AnswerId
            };
            _context.ExamAnswers.Add(a);
            _context.SaveChanges();
            return new ExamAnswerResponse
            {
                ExamAnswerId = a.ExamAnswerId,
                ResultId = a.ResultId,
                QuestionId = a.QuestionId,
                AnswerId = a.AnswerId
            };
        }

        public ExamAnswerResponse Update(int id, ExamAnswerRequest request)
        {
            var a = _context.ExamAnswers.Find(id);
            if (a == null) return null;
            a.ResultId = request.ResultId;
            a.QuestionId = request.QuestionId;
            a.AnswerId = request.AnswerId;
            _context.SaveChanges();
            return new ExamAnswerResponse
            {
                ExamAnswerId = a.ExamAnswerId,
                ResultId = a.ResultId,
                QuestionId = a.QuestionId,
                AnswerId = a.AnswerId
            };
        }

        public bool Delete(int id)
        {
            var a = _context.ExamAnswers.Find(id);
            if (a == null) return false;
            _context.ExamAnswers.Remove(a);
            _context.SaveChanges();
            return true;
        }
    }
}