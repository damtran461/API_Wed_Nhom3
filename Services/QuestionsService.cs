using WeatherApi.Models;
using WeatherApi.Models.Requests;
using WeatherApi.Models.Responses;
using WeatherApi.Data;
using WeatherApi.Interfaces;

namespace WeatherApi.Services
{
    public class QuestionsService : IQuestionsService
    {
        private readonly AppDbContext _context;
        public QuestionsService(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<QuestionsResponse> GetAll()
        {
            return _context.Questions.Select(q => new QuestionsResponse
            {
                Id = q.Id,
                SubjectId = q.SubjectId,
                Title = q.Title,
                Content = q.Content,
                CreatedBy = q.CreatedBy,
                CreatedAt = q.CreatedAt
            }).ToList();
        }

        public QuestionsResponse GetById(int id)
        {
            var q = _context.Questions.Find(id);
            if (q == null) return null;
            return new QuestionsResponse
            {
                Id = q.Id,
                SubjectId = q.SubjectId,
                Title = q.Title,
                Content = q.Content,
                CreatedBy = q.CreatedBy,
                CreatedAt = q.CreatedAt
            };
        }

        public QuestionsResponse Create(QuestionsRequest request)
        {
            var q = new Questions
            {
                SubjectId = request.SubjectId,
                Title = request.Title,
                Content = request.Content,
                CreatedBy = request.CreatedBy,
                CreatedAt = DateTime.Now
            };
            _context.Questions.Add(q);
            _context.SaveChanges();
            return new QuestionsResponse
            {
                Id = q.Id,
                SubjectId = q.SubjectId,
                Title = q.Title,
                Content = q.Content,
                CreatedBy = q.CreatedBy,
                CreatedAt = q.CreatedAt
            };
        }

        public QuestionsResponse Update(int id, QuestionsRequest request)
        {
            var q = _context.Questions.Find(id);
            if (q == null) return null;
            q.SubjectId = request.SubjectId;
            q.Title = request.Title;
            q.Content = request.Content;
            q.CreatedBy = request.CreatedBy;
            _context.SaveChanges();
            return new QuestionsResponse
            {
                Id = q.Id,
                SubjectId = q.SubjectId,
                Title = q.Title,
                Content = q.Content,
                CreatedBy = q.CreatedBy,
                CreatedAt = q.CreatedAt
            };
        }

        public bool Delete(int id)
        {
            var q = _context.Questions.Find(id);
            if (q == null) return false;
            _context.Questions.Remove(q);
            _context.SaveChanges();
            return true;
        }
    }
}