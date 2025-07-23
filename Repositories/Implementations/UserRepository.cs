using BloodDonationSupportSystem.Data;
using BloodDonationSupportSystem.Models.Entities;
using BloodDonationSupportSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BloodDonationSupportSystem.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly BloodDonationSystemContext _context;

        public UserRepository(BloodDonationSystemContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User> CreateGoogleUserAsync(string email, string fullName)
        {
            var newUser = new User
            {
                Email = email,
                FullName = fullName,
                Password = string.Empty,
            };

            await _context.Users.AddAsync(newUser);
            await _context.SaveChangesAsync();
            return newUser;
        }

        public async Task<string?> GetRoleByUserIdAsync(int userId)
        {
            return await _context.UserRoles
                .Where(r => r.UserId == userId)
                .Select(r => r.Role)
                .FirstOrDefaultAsync();
        }

        public async Task AddDefaultRoleAsync(int userId, string role)
        {
            var userRole = new UserRole
            {
                UserId = userId,
                Role = role
            };

            await _context.UserRoles.AddAsync(userRole);
            await _context.SaveChangesAsync();
        }

        public async Task AddDonorAsync(Donor donor)
        {
            await _context.Donors.AddAsync(donor);
        }

        public async Task AddRecipientAsync(Recipient recipient)
        {
            await _context.Recipients.AddAsync(recipient);
        }

        public async Task AddStaffAsync(Staff staff)
        {
            await _context.Staffs.AddAsync(staff);
        }

        public async Task AddUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
        }

        public async Task AddUserRoleAsync(UserRole userRole)
        {
            await _context.UserRoles.AddAsync(userRole);
        }

        public async Task<Donor?> GetDonorByEmailAsync(string email)
        {
            var user = await _context.Users
                .Include(u => u.Donor)
                .FirstOrDefaultAsync(u => u.Email == email);

            return user?.Donor;
        }

        public async Task<Recipient?> GetRecipientByEmailAsync(string email)
        {
            var user = await _context.Users
                .Include(u => u.Recipient)
                .FirstOrDefaultAsync(u => u.Email == email);

            return user?.Recipient;
        }

        public async Task<Staff?> GetStaffByEmailAsync(string email)
        {
            var user = await _context.Users
                .Include(u => u.Staff)
                .FirstOrDefaultAsync(u => u.Email == email);

            return user?.Staff;
        }

        public async Task<Staff?> GetStaffByIdAsync(int userId)
        {
            return await _context.Staffs
                .FirstOrDefaultAsync(s => s.UserId == userId);
        }
        public async Task<List<Staff>> GetStaffsByIdsAsync(List<int> ids)
        {
            return await _context.Staffs
                .Where(s => ids.Contains(s.UserId))
                .ToListAsync();
        }


        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<User?> GetByIdWithDetailsAsync(int userId)
        {
            return await _context.Users.Include(u => u.UserRoles).Include(u => u.Donor).Include(u => u.Recipient).Include(u => u.Staff).FirstOrDefaultAsync(u => u.UserId == userId);
        }

        public async Task<bool> UpdateAsync(User user)
        {
            _context.Users.Update(user);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return false;
            _context.Users.Remove(user);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<List<User>> GetAllUsersWithDetailsAsync()
        {
            return await _context.Users
                        .Include(u => u.Donor)
                        .Include(u => u.Recipient)
                        .Include(u => u.UserRoles)
                        .Include(u => u.Staff)
                        .ToListAsync();
        }

        public async Task<User?> GetUserByEmailOrPhoneAsync(string email, string phone)
        {
            var user = await _context.Users
                .Include(u => u.Donor)
                .FirstOrDefaultAsync(u => u.Email == email || u.Phone == phone);

            return user;
        }


    }
}
