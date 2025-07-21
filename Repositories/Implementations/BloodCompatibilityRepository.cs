using BloodDonationSupportSystem.Data;
using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Repositories.Interfaces;

namespace BloodDonationSupportSystem.Repositories.Implementations
{
    public class BloodCompatibilityRepository : IBloodCompatibilityRepository
    {
        private readonly BloodDonationSystemContext _context;
        public BloodCompatibilityRepository(BloodDonationSystemContext context)
        {
            _context = context;
        }

        public BloodCompatibilityResultDTO GetCompatibleBlood(string bloodType)
        {
           var donorCompatibleBlood = _context.BloodCompatibilities
                .Where(dcb => dcb.BloodTypeDonor.ToUpper().Trim() == bloodType.ToUpper().Trim() && (dcb.IsCompatible || dcb.IsPlasmaCompatible || dcb.IsPlateletsCompatible))
                .Select(dcb => new BloodCompatibilityDTO
                {
                    MyBloodType = dcb.BloodTypeDonor,
                    MatchWithBloodType = dcb.BloodTypeRecipient,
                    IsRbcCompatible = dcb.IsCompatible,
                    IsPLasmaCompatible = dcb.IsPlasmaCompatible,
                    IsPlateletsCompatible = dcb.IsPlateletsCompatible
                })
                .ToList();
            var recipientCompatibleBlood =  _context.BloodCompatibilities
                .Where(rcb => rcb.BloodTypeRecipient.ToUpper().Trim() == bloodType.ToUpper().Trim() && (rcb.IsCompatible || rcb.IsPlasmaCompatible || rcb.IsPlateletsCompatible))
                .Select(rcb => new BloodCompatibilityDTO
                {
                    MyBloodType = rcb.BloodTypeRecipient,
                    MatchWithBloodType = rcb.BloodTypeDonor,
                    IsRbcCompatible = rcb.IsCompatible,
                    IsPLasmaCompatible = rcb.IsPlasmaCompatible,
                    IsPlateletsCompatible = rcb.IsPlateletsCompatible
                })
                .ToList();
            //Console.Write($"Found {donorCompatibleBlood.Count} donors, {recipientCompatibleBlood.Count} recipients for bloodtype: {bloodType}"); for debugging purposes
            return new BloodCompatibilityResultDTO
            {
                CanDonateToList = donorCompatibleBlood,
                CanReceiveFromList = recipientCompatibleBlood
            };
        }
    }
}
