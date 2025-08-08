using WeatherApi.Models;
using WeatherApi.Models.Requests;
using WeatherApi.Models.Responses;
using WeatherApi.Data;
using WeatherApi.Interfaces;

namespace WeatherApi.Services
{
    public class ExamResultService : IExamResultService
    {
        private readonly AppDbContext _context;
        public ExamResultService(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<ExamResultResponse> GetAll()
        {
            return _context.ExamResults.Select(r => new ExamResultResponse
            {
                ResultId = r.ResultId,
                ExamId = r.ExamId,
                UserId = r.UserId,
                Score = r.Score,
                SubmittedAt = r.SubmittedAt
            }).ToList();
        }

        public ExamResultResponse GetById(int id)
        {
            var r = _context.ExamResults.Find(id);
            if (r == null) return null;
            return new ExamResultResponse
            {
                ResultId = r.ResultId,
                ExamId = r.ExamId,
                UserId = r.UserId,
                Score = r.Score,
                SubmittedAt = r.SubmittedAt
            };
        }

        public ExamResultResponse Create(ExamResultRequest request)
        {
            var r = new ExamResult
            {
                ExamId = request.ExamId,
                UserId = request.UserId,
                Score = request.Score,
                SubmittedAt = request.SubmittedAt ?? DateTime.Now
            };
            _context.ExamResults.Add(r);
            _context.SaveChanges();
            return new ExamResultResponse
            {
                ResultId = r.ResultId,
                ExamId = r.ExamId,
                UserId = r.UserId,
                Score = r.Score,
                SubmittedAt = r.SubmittedAt
            };
        }

        public ExamResultResponse Update(int id, ExamResultRequest request)
        {
            var r = _context.ExamResults.Find(id);
            if (r == null) return null;
            r.ExamId = request.ExamId;
            r.UserId = request.UserId;
            r.Score = request.Score;
            r.SubmittedAt = request.SubmittedAt;
            _context.SaveChanges();
            return new ExamResultResponse
            {
                ResultId = r.ResultId,
                ExamId = r.ExamId,
                UserId = r.UserId,
                Score = r.Score,
                SubmittedAt = r.SubmittedAt
            };
        }

        public bool Delete(int id)
        {
            var r = _context.ExamResults.Find(id);
            if (r == null) return false;
            _context.ExamResults.Remove(r);
            _context.SaveChanges();
            return true;
        }
    }
}