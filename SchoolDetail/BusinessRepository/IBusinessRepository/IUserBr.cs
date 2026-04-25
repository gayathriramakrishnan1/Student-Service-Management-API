using SchoolDetail.Entity.Request;
using SchoolDetail.Entity.Response;

namespace SchoolDetail.BusinessRepository.IBusinessRepository
{
    public interface IUserBr
    {
        Task<string> AddSchool(SchoolRequest request);
        Task<SchoolStudentResponse?> GetStudentsBySchoolId(int id); // Note the '?'
        Task<int> UpdateSchool(int id, SchoolRequest request);
        Task<int> DeleteSchool(int id);
    }
}