using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;
using BloodDonationSupportSystem.Repositories.Implementations;
using BloodDonationSupportSystem.Repositories.Interfaces;
using BloodDonationSupportSystem.Services.Interfaces;

namespace BloodDonationSupportSystem.Services.Implementations
{
    public class BloodInventoryService : IBloodInventoryService
    {
        private readonly IBloodUnitRepository _bloodUnitRepository;

        public BloodInventoryService(IBloodUnitRepository bloodUnitRepository)
        {
            _bloodUnitRepository = bloodUnitRepository;
        }

        public async Task AddUnitAsync(BloodUnitCreateDTO dto)
        {
            var unit = new BloodUnit
            {
                BloodType = dto.BloodType,
                DonationDate = dto.DonationDate,
                ExpiryDate = dto.ExpiryDate,
                DonorId = dto.DonorId,
                Status = "Available",
                ComponentType = dto.ComponentType
            };

            await _bloodUnitRepository.AddAsync(unit);
        }

        public async Task AutoExpireUnitsAsync()
        {
            var expiredUnits = await _bloodUnitRepository.GetUnitsToExpireAsync(34);
            foreach (var unit in expiredUnits)
            {
                unit.Status = "Expired";
            }

            await _bloodUnitRepository.SaveChangesAsync();
        }

        public async Task<BloodUnitDTO?> GetByIdAsync(int id)
        {
            return await _bloodUnitRepository.GetByIdAsync(id);
        }
        public async Task<List<BloodUnitDTO>> GetByBloodTypeAsync(string bloodType, string method)
        {
            return await _bloodUnitRepository.GetByBloodTypeAsync(bloodType, method);
        }


        public async Task<List<BloodInventory>> GetInventoryAsync()
        {
            return await _bloodUnitRepository.GetInventoryAsync();
        }

        public async Task UpdateStatusAsync(int id, string status)
        {
            var unit = await _bloodUnitRepository.FindEntityByIdAsync(id); 

            if (unit == null)
            {
                throw new KeyNotFoundException($"Đơn vị máu có ID {id} không tìm thấy.");
            }

            unit.Status = status;
            await _bloodUnitRepository.SaveChangesAsync();
        }

    }
}
