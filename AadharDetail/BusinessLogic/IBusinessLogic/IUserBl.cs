using AadharDetail.Entity.Request;
using AadharDetail.Entity.Response;

namespace AadharDetail.BusinessLogic.IBusinessLogic;

public interface IUserBl
{
    Task<UserAadharResponse> GetAadharByUserId(int id);
    Task<string> AddUserWithAadhar(UserAadharRequest request);
    Task<int> UpdateUserWithAadhar(int id, UserAadharRequest request);
    Task<string> DeleteUserWithAadhar(int id);
}


