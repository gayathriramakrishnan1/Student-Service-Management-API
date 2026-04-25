using HotelDetail.BusinessRepository.IBusinessRepository;
using HotelDetail.DatabaseContext;
using HotelDetail.Entity.Model;
using HotelDetail.Entity.Request;
using HotelDetail.Entity.Response;
using Microsoft.EntityFrameworkCore;

namespace HotelDetail.BusinessRepository
{
    public class UserBr : IUserBr
    {
        private readonly FoodDbContext _context;

        public UserBr(FoodDbContext context)
        {
            _context = context;
        }

     
        public async Task<CustomerFoodResponse?> GetFoodsByCustomerId(int id)
        {
            var result = await _context.Customers
                .Where(c => c.Id == id)
                .Select(c => new CustomerFoodResponse
                {
                    CustomerName = c.Name,
                    Foods = c.CustomerFoods
                        .Select(cf => cf.Food.FoodName)
                        .ToList()
                })
                .FirstOrDefaultAsync();

            return result;
        }


        public async Task<string> CreateFood(CustomerFoodRequest request)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Name == request.CustomerName);

            if (customer == null)
            {
                customer = new Customer
                {
                    Name = request.CustomerName ?? ""
                };

                await _context.Customers.AddAsync(customer);
                await _context.SaveChangesAsync();
            }

            foreach (var item in request.Foods)   
            {
                var food = await _context.Foods
                    .FirstOrDefaultAsync(f => f.FoodName == item.FoodName); 

                if (food == null)
                {
                    food = new Food
                    {
                        FoodName = item.FoodName ?? ""   // ✅ FIX
                    };

                    await _context.Foods.AddAsync(food);
                    await _context.SaveChangesAsync();
                }

                var exists = await _context.CustomerFoods
                    .AnyAsync(cf => cf.CustomerId == customer.Id && cf.FoodId == food.Id);

                if (!exists)
                {
                    await _context.CustomerFoods.AddAsync(new CustomerFood
                    {
                        CustomerId = customer.Id,
                        FoodId = food.Id
                    });
                }
            }

            await _context.SaveChangesAsync();
            return "Added Successfully";
        }


        public async Task<string> UpdateCustomerFood(int id, CustomerFoodRequest request)
        {
            var customer = await _context.Customers
                .Include(c => c.CustomerFoods)
                .ThenInclude(cf => cf.Food)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (customer == null)
                return "Customer not found";

            customer.Name = request.CustomerName ?? customer.Name;

            foreach (var item in request.Foods)
            {
                var food = await _context.Foods.FindAsync(item.Id);

                if (food != null)
                {
                    food.FoodName = item.FoodName ?? food.FoodName;
                }
            }

            await _context.SaveChangesAsync();
            return "Updated Successfully";
        }

        public async Task<string> DeleteFood(int id)
        {
            var customer = await _context.Customers
                .Include(c => c.CustomerFoods)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (customer == null)
                return "Customer not found";

          
            _context.CustomerFoods.RemoveRange(customer.CustomerFoods);

            
            _context.Customers.Remove(customer);

            await _context.SaveChangesAsync();

            return "Deleted Successfully";
        }

        public Task<string> UpdateFood(UpdateFoodRequest request)
        {
            throw new NotImplementedException();
        }
    }
}