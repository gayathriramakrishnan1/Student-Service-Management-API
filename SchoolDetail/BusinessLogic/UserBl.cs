using SchoolDetail.BusinessLogic.IBusinessLogic;
using SchoolDetail.BusinessRepository.IBusinessRepository;
using SchoolDetail.Entity.Request;
using SchoolDetail.Entity.Response;

namespace SchoolDetail.BusinessLogic
{
    public class UserBl : IUserBl
    {
        private readonly IUserBr _userBr;

        public UserBl(IUserBr userBr)
        {
            _userBr = userBr;
        }

        public async Task<string> AddSchool(SchoolRequest request)
        {
            return await _userBr.AddSchool(request);
        }

        public Task<SchoolStudentResponse> GetStudentsBySchoolId(int id)
            => _userBr.GetStudentsBySchoolId(id);

        public Task<int> UpdateSchool(int id, SchoolRequest request)
            => _userBr.UpdateSchool(id, request);

        public Task<int> DeleteSchool(int id)
            => _userBr.DeleteSchool(id);
    }
}