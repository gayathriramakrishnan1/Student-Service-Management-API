using HotelDetail.BusinessLogic.IBusinessLogic;
using HotelDetail.BusinessRepository.IBusinessRepository;
using HotelDetail.Entity.Request;
using HotelDetail.Entity.Response;

public class UserBl : IUserBl
{
    private readonly IUserBr _userBr;

    public UserBl(IUserBr userBr)
    {
        _userBr = userBr;
    }

    public Task<CustomerFoodResponse?> GetFoodsByCustomerId(int id)
    {
        return _userBr.GetFoodsByCustomerId(id);
    }

    public Task<string> CreateFood(CustomerFoodRequest request)
    {
        return _userBr.CreateFood(request);
    }

    public async Task<string> UpdateCustomerFood(int id, CustomerFoodRequest request)
    {
        return await _userBr.UpdateCustomerFood(id, request);
    }

    public Task<string> DeleteFood(int id)
    {
        return _userBr.DeleteFood(id);
    }

    public Task<string> UpdateFood(UpdateFoodRequest request)
    {
        throw new NotImplementedException();
    }
}