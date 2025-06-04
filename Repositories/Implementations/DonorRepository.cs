using DuyBranch.Data;
using DuyBranch.Models.Entities;
using DuyBranch.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Repositories.Implementations
{
    //public class DonorRepository : IDonorRepository
    //{
    //    private readonly BloodDonationSystemContext _context;
    //    public DonorRepository(BloodDonationSystemContext context)
    //    {
    //        _context = context;
    //    } 
    //    public async Task AddAsync(Donor donor)
    //    {
    //         await _context.Donors.AddAsync(donor);
    //    }

    //    public async Task<Donor?> GetDonorByEmailAsync(string email)
    //    {
    //        return await _context.Donors
    //            .FirstOrDefaultAsync(donor => donor.Email.Equals(email));
    //    }

    //    public async Task<Donor?> GetDonorByIdAsync(int id)
    //    {
    //        return await _context.Donors
    //            .FirstOrDefaultAsync(d => d.DonorId == id);
    //    }

    //    public async Task<bool> SaveChangesAsync()
    //    {
    //        return await _context.SaveChangesAsync() >0;
    //    }
    //}

    public class DonorRepository : IDonorRepository
    {
        private readonly BloodDonationSystemContext _context;

        public DonorRepository(BloodDonationSystemContext context)
        {
            _context = context;
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task AddUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
        }

        public async Task AddUserRoleAsync(UserRole userRole)
        {
            await _context.UserRoles.AddAsync(userRole);
        }

        public async Task AddDonorAsync(Donor donor)
        {
            await _context.Donors.AddAsync(donor);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
