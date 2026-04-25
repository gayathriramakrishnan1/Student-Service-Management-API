using Microsoft.EntityFrameworkCore;
using SchoolDetail.BusinessRepository.IBusinessRepository;
using SchoolDetail.DatabaseContext;
using SchoolDetail.Entity.Model;
using SchoolDetail.Entity.Request;
using SchoolDetail.Entity.Response;

namespace SchoolDetail.BusinessRepository
{
    public class UserBr(SchoolDbContext _context) : IUserBr
    {

        public async Task<string> AddSchool(SchoolRequest request)
        {
            var existingSchool = await _context.School
                .Include(s => s.Students)
                .FirstOrDefaultAsync(s => s.SchoolName == request.SchoolName);

            if (existingSchool != null)
            {
               
                if (request.Students != null)
                {
                    foreach (var student in request.Students)
                    {
                        existingSchool.Students.Add(new Student
                        {
                            StudentName = student.StudentName ?? "",
                            Age = student.Age
                        });
                    }
                }
            }
            else
            {
                
                var newSchool = new School
                {
                    SchoolName = request.SchoolName ?? "",
                    Address = request.Address ?? "",
                    Students = request.Students?.Select(s => new Student
                    {
                        StudentName = s.StudentName ?? "",
                        Age = s.Age
                    }).ToList()
                };

                await _context.School.AddAsync(newSchool);
            }

            await _context.SaveChangesAsync();
            return "Success";
        }
        public async Task<SchoolStudentResponse?> GetStudentsBySchoolId(int id)
        {
            var data = await _context.School
                .Include(s => s.Students)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (data == null) return null;

            return new SchoolStudentResponse
            {
                SchoolId = data.Id,
                SchoolName = data.SchoolName ?? "",
                Students = data.Students?.Select(s => s.StudentName).ToList()
            };
        }

        public async Task<int> UpdateSchool(int id, SchoolRequest request)
        {
            var school = await _context.School.FindAsync(id);
            if (school == null) return 0;

            school.SchoolName = request.SchoolName ?? school.SchoolName;
            school.Address = request.Address ?? school.Address;
            return await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteSchool(int id)
        {
          
            var school = await _context.School
                .Include(s => s.Students)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (school == null) return 0;

            if (school.Students != null)
            {
                
                _context.Student.RemoveRange(school.Students);
            }

            _context.School.Remove(school);
            return await _context.SaveChangesAsync();
        }
    }
}