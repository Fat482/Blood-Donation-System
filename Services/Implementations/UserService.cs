using DuyBranch.Models.DTO;
using DuyBranch.Repositories.Interfaces;
using DuyBranch.Services.Interfaces;

namespace DuyBranch.Services.Implementations
{
    public class UserService: IUserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<UserDTO>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllUsersWithDetailsAsync();
            return users.Select(u => new UserDTO
            {
                UserId = u.UserId,
                FullName = u.FullName,
                Email = u.Email,
                Phone = u.Phone,
                Address = u.Address,
                Gender = u.Gender,
                DateOfBirth = u.DateOfBirth,
                IsActive = u.IsActive
            });
        }

        public async Task<bool> ToggleUserActiveStatusAsync(int userId, bool isActive)
        {
            var user = await _userRepository.GetByIdWithDetailsAsync(userId);
            if (user == null) return false;

            user.IsActive = isActive;
            return await _userRepository.UpdateAsync(user);
        }
    }

}
