using DuyBranch.Data;
using DuyBranch.Models.DTO;
using DuyBranch.Repositories.Interfaces;

namespace DuyBranch.Repositories.Implementations
{
    public class BloodCompatibilityRepository : IBloodCompatibilityRepository
    {
        private readonly BloodDonationSystemContext _context;
        public BloodCompatibilityRepository(BloodDonationSystemContext context)
        {
            _context = context;
        }

        public BloodCompabilityResultDTO GetCompatibleBlood(string bloodType)
        {
           var donorCompatibleBlood = _context.BloodCompatibilities
                .Where(dcb => dcb.BloodTypeDonor.ToUpper().Trim() == bloodType.ToUpper().Trim() && dcb.IsCompatible)
                .Select(dcb => new BloodCompatibilityDTO
                {
                    BloodInput = dcb.BloodTypeDonor,
                    BloodOutput = dcb.BloodTypeRecipient,
                })
                .ToList();
            var recipientCompatibleBlood =  _context.BloodCompatibilities
                .Where(rcb => rcb.BloodTypeRecipient.ToUpper().Trim() == bloodType.ToUpper().Trim() && rcb.IsCompatible)
                .Select(rcb => new BloodCompatibilityDTO
                {
                    BloodInput = rcb.BloodTypeRecipient,
                    BloodOutput = rcb.BloodTypeDonor,
                })
                .ToList();
            Console.Write($"Found {donorCompatibleBlood.Count} donors, {recipientCompatibleBlood.Count} recipients for bloodtype: {bloodType}");
            return new BloodCompabilityResultDTO
            {
                DonorsPair = donorCompatibleBlood,
                RecipientPair = recipientCompatibleBlood
            };
        }
    }
}
