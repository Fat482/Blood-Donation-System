using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Repositories.Interfaces;
using BloodDonationSupportSystem.Services.Interfaces;

namespace BloodDonationSupportSystem.Services.Implementations
{
    public class RecipientService : IRecipientService
    {
        private readonly IRecipientRepository _recipientRepository;

        public RecipientService(IRecipientRepository recipientRepository)
        {
            _recipientRepository = recipientRepository;
        }

        public async Task<List<RecipientDTO>> GetAllRecipientsAsync()
        {
            var users = await _recipientRepository.GetAllRecipientsAsync();

            return users.Select(u => new RecipientDTO
            {
                UserId = u.UserId,
                FullName = u.FullName,
                BloodType = u.Recipient?.BloodType,
                DateOfBirth = u.DateOfBirth,
                Gender = u.Gender,
                MedicalCondition = u.Recipient?.MedicalCondition,
                Email = u.Email,
                Phone = u.Phone,
                Address = u.Address,
                //IsActive = u.IsActive
            }).ToList();
        }

        public async Task<List<RecipientDTO>> GetAllRecipientsIsActiveAsync()
        {
            var users = await _recipientRepository.GetAllRecipientsIsActiveAsync();

            return users.Select(u => new RecipientDTO
            {
                UserId = u.UserId,
                FullName = u.FullName,
                BloodType = u.Recipient?.BloodType,
                Email = u.Email,
                //IsActive = u.IsActive
            }).ToList();
        }

        public async Task<RecipientDTO?> GetRecipientByUserIdAsync(int id)
        {
            var recipient = await _recipientRepository.GetRecipientByUserIdAsync(id);

            if (recipient == null) return null;

            return new RecipientDTO
            {
                UserId = recipient.UserId,
                FullName = recipient.User?.FullName ?? "",
                BloodType = recipient.BloodType,
                DateOfBirth = recipient.User?.DateOfBirth,
                Gender = recipient.User?.Gender ?? "",
                MedicalCondition = recipient.MedicalCondition,
                Email = recipient.User?.Email ?? "",
                Phone = recipient.User?.Phone ?? "",
                Address = recipient.User?.Address ?? "",
                //IsActive = recipient.User?.IsActive ?? false
            };
        }

        public async Task<List<RecipientDTO>> GetRecipientAsyncByKeyword(string keyword)
        {
            var recipients = await _recipientRepository.GetRecipientAsyncByKeyword(keyword);

            return recipients.Select(r => new RecipientDTO
            {
                UserId = r.UserId,
                FullName = r.User.FullName,
                BloodType = r.BloodType,
                Email = r.User.Email,
                //IsActive = r.User.IsActive
            }).ToList();
        }
    }
}
