using WeatherApi.Models;
using WeatherApi.Models.Requests;
using WeatherApi.Models.Responses;
using WeatherApi.Data;
using System.Collections.Generic;
using System.Linq;
using WeatherApi.Interfaces;
namespace WeatherApi.Services
{
    public class QuestionTypeService : IQuestionTypeService
    {
        private readonly AppDbContext _context;

        public QuestionTypeService(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<QuestionTypeResponse> GetAll()
{
    return _context.QuestionTypes.Select(q => new QuestionTypeResponse
    {
        Id = q.Id,
        Code = q.Code,
        Name = q.Name,
        IsActived = q.IsActived ?? false,
        Description = q.Description
    }).ToList();
}

       
public QuestionTypeResponse GetById(int id)
{
    var q = _context.QuestionTypes.Find(id);
    if (q == null) return null;

    return new QuestionTypeResponse
    {
        Id = q.Id,
        Code = q.Code,
        Name = q.Name,
        IsActived = q.IsActived ?? false,
        Description = q.Description
    };
}

public QuestionTypeResponse Create(QuestionTypeRequest request)
{
 var q = new QuestionType
{
    Code = request.Code,
    Name = request.Name,
    IsActived = request.IsActived,
    Description = request.Description,
    CreatedDate = DateTime.Now,
    IsDeleted = false // ✅ Gán mặc định để tránh lỗi
};



    _context.QuestionTypes.Add(q);
    _context.SaveChanges();

    return new QuestionTypeResponse
    {
        Id = q.Id,
        Code = q.Code,
        Name = q.Name,
        IsActived = q.IsActived ?? false,
        Description = q.Description
    };
}

public QuestionTypeResponse Update(int id, QuestionTypeRequest request)
{
    var q = _context.QuestionTypes.Find(id);
    if (q == null) return null;

    q.Code = request.Code;
    q.Name = request.Name;
    q.IsActived = request.IsActived; // Không dùng ?? false ở đây
    q.Description = request.Description;

    _context.SaveChanges();

    return new QuestionTypeResponse
    {
        Id = q.Id,
        Code = q.Code,
        Name = q.Name,
        IsActived = q.IsActived ?? false,
        Description = q.Description
    };
}

        public bool Delete(int id)
        {
            var q = _context.QuestionTypes.Find(id);
            if (q == null) return false;

            _context.QuestionTypes.Remove(q);
            _context.SaveChanges();

            return true;
        }
    }
}