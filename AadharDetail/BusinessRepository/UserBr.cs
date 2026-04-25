using AadharDetail.DatabaseContext;
using AadharDetail.Entity.Model;
using AadharDetail.Entity.Request;
using AadharDetail.Entity.Response;
using Microsoft.EntityFrameworkCore;

namespace AadharDetail.BusinessRepository
{
    public class UserBr : IUserBr
    {
        private readonly AadharDBContext _context;

        public UserBr(AadharDBContext context)
        {
            _context = context;
        }

       
        public async Task<UserAadharResponse?> GetAadharByUserId(int id)
        {
            return await _context.User
                .Where(u => u.Id == id)
                .Select(u => new UserAadharResponse
                {
                    UserId = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Address = u.Address,

                    AadharResponse = u.Aadhar != null ? new AadharResponse
                    {
                        AadharNumber = u.Aadhar.AadharNumber,
                        Address = u.Aadhar.Address
                    } : null
                })
                .FirstOrDefaultAsync();
        }

        
        public async Task<string> AddUserWithAadhar(UserAadharRequest request)
        {
            var user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Address = request.Address 
            };

            await _context.User.AddAsync(user);
            await _context.SaveChangesAsync();

            if (request.AadharRequest != null)
            {
                var aadhar = new Aadhar
                {
                    AadharNumber = request.AadharRequest.AadharNumber,
                    Address = request.AadharRequest.Address,
                    UserId = user.Id
                };

                await _context.Aadhar.AddAsync(aadhar);
                await _context.SaveChangesAsync();
            }

            return "User and Aadhar Created Successfully!";
        }

    
        public async Task<int> UpdateUserWithAadhar(int id, UserAadharRequest request)
        {
            var user = await _context.User
                .Include(u => u.Aadhar)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return 0;

           
            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.Address = request.Address ?? user.Address;

       
            if (request.AadharRequest != null)
            {
                if (user.Aadhar != null)
                {
                    user.Aadhar.AadharNumber = request.AadharRequest.AadharNumber;
                    user.Aadhar.Address = request.AadharRequest.Address;
                }
                else
                {
                    
                    user.Aadhar = new Aadhar
                    {
                        AadharNumber = request.AadharRequest.AadharNumber,
                        Address = request.AadharRequest.Address,
                        UserId = user.Id
                    };

                    await _context.Aadhar.AddAsync(user.Aadhar);
                }
            }

            return await _context.SaveChangesAsync();
        }

       
        public async Task<string> DeleteUserWithAadhar(int id)
        {
            var user = await _context.User
                .Include(u => u.Aadhar)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return "User not found";

            if (user.Aadhar != null)
                _context.Aadhar.Remove(user.Aadhar);

            _context.User.Remove(user);

            await _context.SaveChangesAsync();

            return "Deleted Successfully";
        }
    }
}