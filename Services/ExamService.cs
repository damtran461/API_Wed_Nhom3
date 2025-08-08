using WeatherApi.Models;
using WeatherApi.Models.Requests;
using WeatherApi.Models.Responses;
using WeatherApi.Data;
using WeatherApi.Interfaces;

namespace WeatherApi.Services
{
    public class ExamService : IExamService
    {
        private readonly AppDbContext _context;
        public ExamService(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<ExamResponse> GetAll()
        {
            return _context.Exams.Select(e => new ExamResponse
            {
                ExamId = e.ExamId,
                TestId = e.TestId,
                AccessCode = e.AccessCode,
                StartTime = e.StartTime,
                EndTime = e.EndTime,
                DurationMinutes = e.DurationMinutes,
                CreatedAt = e.CreatedAt,
                CreatedBy = e.CreatedBy,
                Status = e.Status,
            }).ToList();
        }

        public ExamResponse GetById(int id)
        {
            var e = _context.Exams.Find(id);
            if (e == null) return null;
            return new ExamResponse
            {
                ExamId = e.ExamId,
                TestId = e.TestId,
                AccessCode = e.AccessCode,
                StartTime = e.StartTime,
                EndTime = e.EndTime,
                DurationMinutes = e.DurationMinutes,
                CreatedAt = e.CreatedAt,
                CreatedBy = e.CreatedBy,
                Status = e.Status,
            };
        }

        public ExamResponse Create(ExamRequest request)
        {
            var e = new Exam
            {
                TestId = request.TestId,
                AccessCode = request.AccessCode,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                DurationMinutes = request.DurationMinutes,
                CreatedAt = DateTime.Now,
                CreatedBy = request.CreatedBy,
                Status = request.Status,
            };
            _context.Exams.Add(e);
            _context.SaveChanges();
            return new ExamResponse
            {
                ExamId = e.ExamId,
                TestId = e.TestId,
                AccessCode = e.AccessCode,
                StartTime = e.StartTime,
                EndTime = e.EndTime,
                DurationMinutes = e.DurationMinutes,
                CreatedAt = e.CreatedAt,
                CreatedBy = e.CreatedBy,
                Status = e.Status,
            };
        }

        public ExamResponse Update(int id, ExamRequest request)
        {
            var e = _context.Exams.Find(id);
            if (e == null) return null;
            e.TestId = request.TestId;
            e.AccessCode = request.AccessCode;
            e.StartTime = request.StartTime;
            e.EndTime = request.EndTime;
            e.DurationMinutes = request.DurationMinutes;
            e.CreatedBy = request.CreatedBy;
            e.Status = request.Status;
            _context.SaveChanges();
            return new ExamResponse
            {
                ExamId = e.ExamId,
                TestId = e.TestId,
                AccessCode = e.AccessCode,
                StartTime = e.StartTime,
                EndTime = e.EndTime,
                DurationMinutes = e.DurationMinutes,
                CreatedAt = e.CreatedAt,
                CreatedBy = e.CreatedBy,
                Status = e.Status,
            };
        }

        public bool Delete(int id)
        {
            var e = _context.Exams.Find(id);
            if (e == null) return false;
            _context.Exams.Remove(e);
            _context.SaveChanges();
            return true;
        }
    }
}