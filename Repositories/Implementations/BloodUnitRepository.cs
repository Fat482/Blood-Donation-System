using DuyBranch.Data;
using DuyBranch.Helper;
using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;
using DuyBranch.Models.Enums;
using DuyBranch.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Repositories.Implementations
{
    public class BloodUnitRepository : IBloodUnitRepository
    {
        private readonly BloodDonationSystemContext _context;

        public BloodUnitRepository(BloodDonationSystemContext context)
        {
            _context = context;
        }
        public async Task AddAsync(BloodUnit unit)
        {
            _context.BloodUnits.Add(unit);
            Console.WriteLine($"[ADD UNIT] BloodType: {unit.BloodType}, DonorID: {unit.DonorId}");
            var affected = await _context.SaveChangesAsync();
            Console.WriteLine($"[SAVE] Rows affected: {affected}");
        }

        public async Task<BloodUnitDTO?> GetByIdAsync(int id)
        {
            //return _context.BloodUnits
            //            //.Include(u => u.Donor)
            //            .FirstOrDefaultAsync(u => u.BloodUnitId == id);

            return await _context.BloodUnits
                    .Where(b => b.BloodUnitId == id)
                    .Include(b => b.Donor)
                    .Select(b => new BloodUnitDTO
                    {
                        BloodUnitId = b.BloodUnitId,
                        BloodType = b.BloodType,
                        ComponentType = b.ComponentType,
                        DonationDate = b.DonationDate,
                        ExpiryDate = b.ExpiryDate,
                        Status = b.Status,
                        DonorFullName = b.Donor.FullName,
                        DonorEmail = b.Donor.Email
                    })
                    .FirstOrDefaultAsync();
        }

        public async Task<List<BloodUnitDTO>> GetByBloodTypeAsync(string bloodType, string method)
        {
            return await _context.BloodUnits
                    .Include(b => b.Donor)
                    .Where(b => b.BloodType == bloodType
                                && b.ComponentType == method
                                && b.Status == "Available")
                    .OrderBy(b => b.ExpiryDate)
                    .Select(b => new BloodUnitDTO
                    {
                        BloodUnitId = b.BloodUnitId,
                        BloodType = b.BloodType,
                        ComponentType = b.ComponentType,
                        ExpiryDate = b.ExpiryDate,
                        DonationDate = b.DonationDate,
                        Status = b.Status,
                        DonorFullName = b.Donor.FullName,
                        DonorEmail = b.Donor.Email
                    })
                    .ToListAsync();
        }


        public async Task<List<BloodInventory>> GetInventoryAsync()
        {
            return await _context.BloodInventories
            .Select(x => new BloodInventory
            {
                BloodType = x.BloodType,
                ComponentType = x.ComponentType,
                UnitsAvailable = x.UnitsAvailable,
                NearestExpiryDate = x.NearestExpiryDate
            }).ToListAsync();
        }

        public async Task<List<BloodUnit>> GetUnitsToExpireAsync(int expiryDays)
        {
            var today = DateTime.Today;
            return await _context.BloodUnits
                .Where(x => x.Status == "Available" &&
                            x.DonationDate.AddDays(expiryDays) < today)
                .ToListAsync();
        }

        public Task SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }

        public async Task<int> GetAvailableBloodUnitCountAsync(string bloodType)
        {
            var currentDate = DateTime.Now;
            return await _context.BloodUnits
                .CountAsync(bu => bu.BloodType.ToUpper() == bloodType.Trim().ToUpper()
                               && bu.Status == "Available"
                               && bu.ExpiryDate >= currentDate);
        }

        public async Task MarkBloodUnitsAsUsedAsync(string bloodType, int quantity)
        {
            var units = await _context.BloodUnits
                .Where(b => b.BloodType.ToUpper() == bloodType.ToUpper()
                         && b.Status == "Available"
                         && b.ExpiryDate >= DateTime.Now)
                .OrderBy(b => b.ExpiryDate)
                .Take(quantity)
                .ToListAsync();

            foreach (var unit in units)
            {
                unit.Status = "Used";
            }

            await _context.SaveChangesAsync();
        }


        //public async Task<List<BloodUnit>> GetCompatibleUnitsAsync(List<string> compatibleBloodTypes)
        //{
        //    return await _context.BloodUnits
        //        .Where(b => compatibleBloodTypes.Contains(b.BloodType)
        //                 && b.Status == "Available"
        //                 && b.ExpiryDate >= DateTime.Now)
        //        .OrderBy(b => b.ExpiryDate)
        //        .ToListAsync();
        //}

        public async Task<List<BloodUnit>> GetCompatibleUnitsAsync(List<string> compatibleBloodTypes, BloodComponentTypeEnum? componentType = null)
        {
            var query = _context.BloodUnits
                .Where(b => compatibleBloodTypes.Contains(b.BloodType)
                         && b.Status == "Available"
                         && b.ExpiryDate >= DateTime.Now);

            if (componentType != null)
            {
                var compTypeStr = EnumHelper.GetEnumMemberValue(componentType.Value);
                query = query.Where(b => b.ComponentType == compTypeStr);
            }

            return await query.OrderBy(b => b.ExpiryDate).ToListAsync();
        }


    }
}
