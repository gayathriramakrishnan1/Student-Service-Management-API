using SchoolDetail.Entity.Request;
using SchoolDetail.Entity.Response;

namespace SchoolDetail.BusinessLogic.IBusinessLogic
{
    public interface IUserBl
    {
        Task<string> AddSchool(SchoolRequest request);

        Task<SchoolStudentResponse> GetStudentsBySchoolId(int id);

        Task<int> UpdateSchool(int id, SchoolRequest request);

        Task<int> DeleteSchool(int id);
    }
}