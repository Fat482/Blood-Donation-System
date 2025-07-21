using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;
using BloodDonationSupportSystem.Repositories.Interfaces;
using BloodDonationSupportSystem.Services.Interfaces;

namespace BloodDonationSupportSystem.Services.Implementations
{
    public class BloodTransfusionService : IBloodTransfusionService
    {
        private readonly IBloodTransfusionRepository _bloodTransfusionRepository;

        public BloodTransfusionService(IBloodTransfusionRepository bloodTransfusionRepository)
        {
            _bloodTransfusionRepository = bloodTransfusionRepository;
        }
        public async Task<List<BloodTransfusionDTO>> GetAllBloodTransfusionsAsync()
        {
            var transfusions = await _bloodTransfusionRepository.GetAllAsync();
            var result = new List<BloodTransfusionDTO>();
            
            foreach (var transfusion in transfusions)
            {
               result.Add(new BloodTransfusionDTO
                {
                   TransfusionId = transfusion.TransfusionId,
                   RecipientId = transfusion.RecipientId,
                   RecipientFullName = transfusion.Recipient?.FullName ?? string.Empty,
                   BloodUnitId = transfusion.BloodUnitId,
                   BloodType = transfusion.BloodUnit?.BloodType.ToString() ?? string.Empty,
                   TransfusionDate = transfusion.TransfusionDate,
                   StaffId = transfusion.StaffId,
                   StaffFullName = transfusion.Staff?.FullName ?? string.Empty,
                   Notes = transfusion.Notes
               });
            }
            return result;
        }

        public async Task<BloodTransfusionDTO?> GetBloodTransfusionByIdAsync(int id)
        {
            var request = await _bloodTransfusionRepository.GetByIdAsync(id);

            if (request == null) return null;

            return new BloodTransfusionDTO
            {
                TransfusionId = request.TransfusionId,
                RecipientId = request.RecipientId,
                RecipientFullName = request.Recipient?.FullName ?? string.Empty,
                BloodUnitId = request.BloodUnitId,
                BloodType = request.BloodUnit?.BloodType.ToString() ?? string.Empty,
                TransfusionDate = request.TransfusionDate,
                StaffId = request.StaffId,
                StaffFullName = request.Staff?.FullName ?? string.Empty,
                Notes = request.Notes
            };


        }
    }
}
