using WeatherApi.Models;
using WeatherApi.Models.Requests;
using WeatherApi.Models.Responses;
using WeatherApi.Data;
using WeatherApi.Interfaces;

namespace WeatherApi.Services
{
    public class SubjectService : ISubjectService
    {
        private readonly AppDbContext _context;
        public SubjectService(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<SubjectResponse> GetAll()
        {
            return _context.Subjects.Select(s => new SubjectResponse
            {
                Id = s.Id,
                SubjectCode = s.SubjectCode,
                SubjectName = s.SubjectName
            }).ToList();
        }

        public SubjectResponse GetById(int id)
        {
            var s = _context.Subjects.Find(id);
            if (s == null) return null;
            return new SubjectResponse
            {
                Id = s.Id,
                SubjectCode = s.SubjectCode,
                SubjectName = s.SubjectName
            };
        }

        public SubjectResponse Create(SubjectRequest request)
        {
            var s = new Subject
            {
                SubjectCode = request.SubjectCode,
                SubjectName = request.SubjectName
            };
            _context.Subjects.Add(s);
            _context.SaveChanges();
            return new SubjectResponse
            {
                Id = s.Id,
                SubjectCode = s.SubjectCode,
                SubjectName = s.SubjectName
            };
        }

        public SubjectResponse Update(int id, SubjectRequest request)
        {
            var s = _context.Subjects.Find(id);
            if (s == null) return null;
            s.SubjectCode = request.SubjectCode;
            s.SubjectName = request.SubjectName;
            _context.SaveChanges();
            return new SubjectResponse
            {
                Id = s.Id,
                SubjectCode = s.SubjectCode,
                SubjectName = s.SubjectName
            };
        }

        public bool Delete(int id)
        {
            var s = _context.Subjects.Find(id);
            if (s == null) return false;
            _context.Subjects.Remove(s);
            _context.SaveChanges();
            return true;
        }
    }
}