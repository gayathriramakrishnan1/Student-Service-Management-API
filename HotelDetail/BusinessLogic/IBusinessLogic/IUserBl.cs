using HotelDetail.Entity.Request;
using HotelDetail.Entity.Response;

namespace HotelDetail.BusinessLogic.IBusinessLogic
{
    public interface IUserBl
    {
        Task<CustomerFoodResponse?> GetFoodsByCustomerId(int id);

        Task<string> CreateFood(CustomerFoodRequest request);

        Task<string> UpdateCustomerFood(int id, CustomerFoodRequest request);

        Task<string> DeleteFood(int id);
       
    }
}