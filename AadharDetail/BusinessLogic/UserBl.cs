using AadharDetail.BusinessLogic.IBusinessLogic;
using AadharDetail.Entity.Request;
using AadharDetail.Entity.Response;

namespace AadharDetail.BusinessLogic;

public class UserBl : IUserBl
{
    private readonly IUserBr _userBr;

    public UserBl(IUserBr userBr)
    {
        _userBr = userBr;
    }

    public Task<UserAadharResponse> GetAadharByUserId(int id)
     => _userBr.GetAadharByUserId(id);
    public Task<string> AddUserWithAadhar(UserAadharRequest request)
        => _userBr.AddUserWithAadhar(request);

    public Task<int> UpdateUserWithAadhar(int id, UserAadharRequest request)
    => _userBr.UpdateUserWithAadhar(id, request);

    public Task<string> DeleteUserWithAadhar(int id)
    => _userBr.DeleteUserWithAadhar(id);
}
