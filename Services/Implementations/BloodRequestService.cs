using DocumentFormat.OpenXml.Wordprocessing;
using BloodDonationSupportSystem.Data;
using BloodDonationSupportSystem.Helper;
using BloodDonationSupportSystem.Models.DTO;
using BloodDonationSupportSystem.Models.Entities;
using BloodDonationSupportSystem.Repositories.Implementations;
using BloodDonationSupportSystem.Repositories.Interfaces;
using BloodDonationSupportSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BloodDonationSupportSystem.Services
{
    public class BloodRequestService : IBloodRequestService
    {
        private readonly IBloodRequestRepository _bloodRequestRepository;
        private readonly IRecipientRepository _recipientRepository;
        private readonly IBloodUnitRepository _bloodUnitRepository;
        private readonly IBloodCompatibilityRepository _bloodCompatibilityRepository;
        private readonly IBloodTransfusionRepository _bloodTransfusionRepository;
        private readonly IUserRepository _userRepository;

        public BloodRequestService(IBloodRequestRepository bloodRequestRepository, IRecipientRepository recipientRepository
            , IBloodUnitRepository bloodUnitRepository, IBloodCompatibilityRepository bloodCompatibilityRepository,
            IBloodTransfusionRepository bloodTransfusionRepository, IUserRepository userRepository)
        {
            _bloodRequestRepository = bloodRequestRepository;
            _recipientRepository = recipientRepository;
            _bloodUnitRepository = bloodUnitRepository;
            _bloodCompatibilityRepository = bloodCompatibilityRepository;
            _bloodTransfusionRepository = bloodTransfusionRepository;
            _userRepository = userRepository;
        }

        public async Task<BloodRequestDTO?> GetBloodRequestByIdAsync(int id)
        {
            var request = await _bloodRequestRepository.GetBloodRequestByIdAsync(id);

            if (request == null) return null;

            return new BloodRequestDTO
            {
                RequestID = request.RequestId,
                RecipientID = request.RecipientId,
                BloodType = request.BloodType,
                Quantity = request.Quantity,
                RequestDate = request.RequestDate,
                RecipientFullName = request.Recipient?.FullName ?? "",
                RecipientEmail = request.Recipient?.Email ?? "",
                Description = request.Description ?? "",
                Status = request.Status,
                EmergencyLevel = request.EmergencyLevel,
                IsAvailable = request.IsAvailable,
                RequestBy = request.RequestBy,
                BloodComponentType = request.BloodComponentType
            };
        }
        public async Task<List<BloodRequestDTO>> GetAllBloodRequestsAsync(int userId, string role)
        {
            var requests = await _bloodRequestRepository.GetAllBloodRequestsAsync();

            if (role == "Member")
            {
                requests = requests.Where(r => r.RecipientId == userId).ToList();
            }

            var result = new List<BloodRequestDTO>();

            foreach (var request in requests)
            {
                result.Add(new BloodRequestDTO
                {
                    RequestID = request.RequestId,
                    RecipientID = request.RecipientId,
                    BloodType = request.BloodType,
                    Quantity = request.Quantity,
                    RequestDate = request.RequestDate,
                    RecipientFullName = request.Recipient?.FullName ?? "",
                    RecipientEmail = request.Recipient?.Email ?? "",
                    Status = request.Status,
                    EmergencyLevel = request.EmergencyLevel,
                    Description = request.Description ?? "",
                    IsAvailable = request.IsAvailable,
                    BloodComponentType = request.BloodComponentType,
                    RequestBy = request.RequestBy
                });
            }

            return result;
        }
        public async Task<BloodRequestDTO?> CreateBloodRequestAsync(CreateBloodRequestDTO dto, int staffId)
        {
            var recipient = await _recipientRepository.GetRecipientByUserIdAsync(dto.RecipientID);
            if (recipient == null) return null;

            var componentType = dto.BloodComponentType;

            var compatibleTypes = _bloodCompatibilityRepository.GetCompatibleBlood(recipient.BloodType).CanReceiveFromList
                .Where(x =>
                   componentType == "Whole Blood" ||
                    (componentType == "RedBloodCells" && x.IsRbcCompatible) ||
                    (componentType == "Plasma" && x.IsPLasmaCompatible) ||
                    (componentType == "Platelets" && x.IsPlateletsCompatible)
                )
                .Select(x => x.MatchWithBloodType)
                .ToList();


            // Lấy các bịch máu phù hợp, chưa được giữ chỗ
            var compatibleUnits = await _bloodUnitRepository.GetCompatibleUnitsAsync(compatibleTypes, dto.BloodComponentType);
            var reservableUnits = compatibleUnits
                .Where(u => u.ReservedForRequestId == null)
                .OrderBy(u => u.ExpiryDate)
                .Take(dto.Quantity)
                .ToList();

            bool isAvailable = reservableUnits.Count >= dto.Quantity;

            var request = new BloodRequest
            {
                RecipientId = dto.RecipientID,
                BloodType = dto.BloodType,
                Quantity = dto.Quantity,
                RequestDate = DateTime.Now,
                EmergencyLevel = dto.EmergencyLevel,
                Status = "Pending",
                Description = dto.Description ?? string.Empty,
                BloodComponentType = dto.BloodComponentType,
                RequestBy = staffId
            };

            var createdRequest = await _bloodRequestRepository.CreateBloodRequestAsync(request);
            if (createdRequest == null) return null;


            createdRequest.IsAvailable = isAvailable;
            await _bloodRequestRepository.UpdateBloodRequestAsync(createdRequest.RequestId, createdRequest);

            if (isAvailable)
            {
                foreach (var unit in reservableUnits)
                {
                    unit.ReservedForRequestId = createdRequest.RequestId;
                }
                await _bloodUnitRepository.SaveChangesAsync();
            }

            return new BloodRequestDTO
            {
                RequestID = createdRequest.RequestId,
                RecipientID = createdRequest.RecipientId,
                BloodType = createdRequest.BloodType,
                BloodComponentType = createdRequest.BloodComponentType,
                Quantity = createdRequest.Quantity,
                RequestDate = createdRequest.RequestDate,
                RecipientFullName = createdRequest.Recipient?.FullName ?? "",
                RecipientEmail = createdRequest.Recipient?.Email ?? "",
                EmergencyLevel = createdRequest.EmergencyLevel,
                Status = createdRequest.Status,
                Description = createdRequest.Description,
                IsAvailable = isAvailable,
                RequestBy = createdRequest.RequestBy
            };
        }
        public async Task<bool> CancelBloodRequestAsync(int id)
        {
            var request = await _bloodRequestRepository.GetBloodRequestByIdAsync(id);
            if (request == null || request.Status == "Cancelled")
                return false;

            //await _bloodRequestRepository.CancelBloodRequestAsync(id);

            request.Status = "Cancelled";
            await _bloodRequestRepository.UpdateBloodRequestAsync(id, request);

            var reservedUnits = await _bloodUnitRepository.GetUnitsReservedForRequestAsync(id);
            foreach (var unit in reservedUnits)
            {
                unit.ReservedForRequestId = null;
            }

            await _bloodUnitRepository.SaveChangesAsync();
            return true;
        }

        public async Task<BloodRequestDTO?> UpdateBloodRequestAsync(int id, UpdateBloodRequestDTO dto)
        {
            var existingRequest = await _bloodRequestRepository.GetBloodRequestByIdAsync(id);
            if (existingRequest == null) return null;

            existingRequest.RecipientId = dto.RecipientID;
            existingRequest.BloodType = dto.BloodType;
            existingRequest.Quantity = dto.Quantity;
            existingRequest.RequestDate = dto.RequestDate;
            existingRequest.Status = string.IsNullOrWhiteSpace(dto.Status) ? "Pending" : dto.Status;
            existingRequest.EmergencyLevel = string.IsNullOrWhiteSpace(dto.EmergencyLevel) ? "Normal" : dto.EmergencyLevel;
            existingRequest.Description = dto.Description ?? string.Empty;
            existingRequest.BloodComponentType = dto.BloodComponentType.Trim();

            var recipient = await _recipientRepository.GetRecipientByUserIdAsync(dto.RecipientID);
            if (recipient == null) return null;

            
            var compatibility = _bloodCompatibilityRepository.GetCompatibleBlood(recipient.BloodType);

            var compatibleTypes = compatibility.CanReceiveFromList
                .Where(x =>
                    dto.BloodComponentType == "Whole Blood" ||
                    (dto.BloodComponentType == "RedBloodCells" && x.IsRbcCompatible) ||
                    (dto.BloodComponentType == "Plasma"&& x.IsPLasmaCompatible) ||
                    (dto.BloodComponentType == "Platelets" && x.IsPlateletsCompatible)
                )
                .Select(x => x.MatchWithBloodType)
                .ToList();

            var compatibleUnits = await _bloodUnitRepository.GetCompatibleUnitsAsync(compatibleTypes, dto.BloodComponentType);
            var reservableUnits = compatibleUnits
                    .Where(u => u.ReservedForRequestId == null)
                    .OrderBy(u => u.ExpiryDate)
                    .Take(dto.Quantity)
                    .ToList();

            existingRequest.IsAvailable = reservableUnits.Count >= dto.Quantity;

            await _bloodRequestRepository.UpdateBloodRequestAsync(id, existingRequest);
            return new BloodRequestDTO
            {
                RequestID = existingRequest.RequestId,
                RecipientID = existingRequest.RecipientId,
                BloodType = existingRequest.BloodType,
                Quantity = existingRequest.Quantity,
                RequestDate = existingRequest.RequestDate,
                Status = existingRequest.Status,
                EmergencyLevel = existingRequest.EmergencyLevel,
                Description = existingRequest.Description,
                IsAvailable = existingRequest.IsAvailable,
                BloodComponentType = existingRequest.BloodComponentType,
                RequestBy = existingRequest.RequestBy,
                RecipientFullName = recipient.User?.FullName ?? "",
                RecipientEmail = recipient.User?.Email ?? ""
            };
        }
        public async Task<(bool Success, string Message)> ApproveBloodRequestAsync(int requestId, int staffId, string status, string note)
        {
            var request = await _bloodRequestRepository.GetBloodRequestByIdAsync(requestId);
            if (request == null || request.Status != "Pending")
            {
                return (false, "Yêu cầu không hợp lệ hoặc không ở trạng thái chờ.");
            }

            var recipient = await _recipientRepository.GetRecipientByUserIdAsync(request.RecipientId);
            if (recipient == null)
            {
                return (false, "Không tìm thấy người nhận máu.");
            }

            if (status == "Rejected")
            {
                // Gỡ giữ chỗ các đơn vị máu nếu có
                var reservedUnits = await _bloodUnitRepository.GetUnitsReservedForRequestAsync(requestId);
                foreach (var unit in reservedUnits)
                {
                    unit.ReservedForRequestId = null;
                }

                request.Status = "Rejected";
                request.IsAvailable = false;
                await _bloodUnitRepository.SaveChangesAsync();
                await _bloodRequestRepository.UpdateBloodRequestAsync(request.RequestId, request);
                return (true, "Đã từ chối yêu cầu và hủy giữ máu.");
            }

            
            var bloodComponent = request.BloodComponentType?.Trim();

            var compatibility = _bloodCompatibilityRepository.GetCompatibleBlood(recipient.BloodType);
            var compatibleTypes = compatibility.CanReceiveFromList
                .Where(x =>
                    string.Equals(bloodComponent, "Whole Blood", StringComparison.OrdinalIgnoreCase) ||
                    (string.Equals(bloodComponent, "RedBloodCells", StringComparison.OrdinalIgnoreCase) && x.IsRbcCompatible) ||
                    (string.Equals(bloodComponent, "Plasma", StringComparison.OrdinalIgnoreCase) && x.IsPLasmaCompatible) ||
                    (string.Equals(bloodComponent, "Platelets", StringComparison.OrdinalIgnoreCase) && x.IsPlateletsCompatible))
                .Select(x => x.MatchWithBloodType)
                .ToList();


            var compatibleUnits = await _bloodUnitRepository.GetCompatibleUnitsAsync(compatibleTypes, bloodComponent);
            var selectedUnits = compatibleUnits
                .Where(x => x.Status != "Used")
                .Take(request.Quantity)
                .ToList();

            if (selectedUnits.Count < request.Quantity)
            {                
                request.IsAvailable = false;
                await _bloodRequestRepository.UpdateBloodRequestAsync(request.RequestId, request);
                return (false, $"Không đủ máu tương thích. Cần {request.Quantity}, chỉ có {selectedUnits.Count}.");
            }


            foreach (var unit in selectedUnits)
            {
                unit.Status = "Used";

                var transfusion = new BloodTransfusion
                {
                    BloodUnitId = unit.BloodUnitId,
                    RecipientId = request.RecipientId,
                    StaffId = staffId,
                    TransfusionDate = DateTime.Now,
                    Notes = string.IsNullOrWhiteSpace(note) ? "Yêu cầu đã được phê duyệt và thực hiện truyền máu." : note,
                    RequestId = request.RequestId
                };

                await _bloodTransfusionRepository.AddBloodTransfusionAsync(transfusion);
            }

            request.Status = "Approved";
            request.IsAvailable = true;
            await _bloodUnitRepository.SaveChangesAsync();
            await _bloodRequestRepository.UpdateBloodRequestAsync(request.RequestId, request);

            return (true, "Duyệt yêu cầu thành công và đã ghi nhận truyền máu.");
        }
        public async Task<BloodRequestDTO?> CreateEmergencyBloodRequestAsync(CreateEmergencyBloodRequestDTO dto, int staffId)
        {
            var user = new User
            {
                FullName = dto.FullName,
                Phone = dto.Phone,
                Email = string.IsNullOrWhiteSpace(dto.Email)
                    ? $"guest_{Guid.NewGuid():N}@example.com"
                    : dto.Email,
                Address = dto.Address ?? "Không rõ",
                Gender = dto.Gender.ToUpper(),
                DateOfBirth = new DateOnly(2000, 1, 1),
                Latitude = 0,
                Longitude = 0,
                Password = BCrypt.Net.BCrypt.HashPassword("123456")
            };

            if (!string.IsNullOrWhiteSpace(dto.Email))
            {
                var existingUser = await _userRepository.GetUserByEmailOrPhoneAsync(dto.Email, dto.Phone);
                if (existingUser != null)
                    throw new InvalidOperationException("Email hoặc số điện thoại đã được sử dụng.");
            }
            else
            {
                var existingPhoneUser = await _userRepository.GetUserByEmailOrPhoneAsync("", dto.Phone);
                if (existingPhoneUser != null)
                    throw new InvalidOperationException("Số điện thoại đã được sử dụng.");
            }

            await _userRepository.AddUserAsync(user);
            await _userRepository.SaveChangesAsync();

            var bloodTypeString = dto.BloodType;

            await _userRepository.AddRecipientAsync(new Recipient
            {
                UserId = user.UserId,
                BloodType = bloodTypeString,
                MedicalCondition = "Không rõ"
            });

            await _userRepository.AddUserRoleAsync(new UserRole
            {
                UserId = user.UserId,
                Role = "Recipient"
            });

            await _userRepository.SaveChangesAsync();

            var compatibility = _bloodCompatibilityRepository.GetCompatibleBlood(bloodTypeString);

            var compatibleTypes = compatibility.CanReceiveFromList
                .Where(x =>
                    dto.BloodComponentType == "Whole Blood" ||
                    (dto.BloodComponentType == "RedBloodCells" && x.IsRbcCompatible) ||
                    (dto.BloodComponentType == "Plasma" && x.IsPLasmaCompatible) ||
                    (dto.BloodComponentType == "Platelets" && x.IsPlateletsCompatible)
                )
                .Select(x => x.MatchWithBloodType)
                .ToList();

            var compatibleUnits = await _bloodUnitRepository.GetCompatibleUnitsAsync(compatibleTypes, dto.BloodComponentType);

            var reservableUnits = compatibleUnits
                .Where(u => u.ReservedForRequestId == null)
                .OrderBy(u => u.ExpiryDate)
                .Take(dto.Quantity)
                .ToList();

            bool isAvailable = reservableUnits.Count >= dto.Quantity;

            var request = new BloodRequest
            {
                RecipientId = user.UserId,
                BloodType = bloodTypeString,
                Quantity = dto.Quantity,
                RequestDate = DateTime.Now,
                EmergencyLevel = dto.EmergencyLevel.ToString(),
                Status = "Pending",
                Description = dto.Description ?? "",
                IsAvailable = isAvailable,
                BloodComponentType = dto.BloodComponentType.ToString(),
                RequestBy = staffId
            };

            var createdRequest = await _bloodRequestRepository.CreateBloodRequestAsync(request);
            if (createdRequest == null) return null;

            if (isAvailable)
            {
                foreach (var unit in reservableUnits)
                {
                    unit.ReservedForRequestId = createdRequest.RequestId;
                }

                await _bloodUnitRepository.SaveChangesAsync();
            }

            return new BloodRequestDTO
            {
                RequestID = createdRequest.RequestId,
                RecipientID = user.UserId,
                RecipientFullName = user.FullName,
                RecipientEmail = user.Email,
                BloodType = createdRequest.BloodType,
                BloodComponentType = createdRequest.BloodComponentType,
                Quantity = createdRequest.Quantity,
                RequestDate = createdRequest.RequestDate,
                EmergencyLevel = dto.EmergencyLevel,
                Status = createdRequest.Status,
                Description = createdRequest.Description,
                IsAvailable = isAvailable,
                RequestBy = createdRequest.RequestBy
            };
        }
        public async Task<List<BloodRequestDTO>> GetPendingRequestsSortedAsync()
        {
            var pendingRequests = await _bloodRequestRepository.GetPendingRequestsAsync();

            var sorted = pendingRequests
                .OrderBy(r => GetEmergencyPriority(r.EmergencyLevel)) // sắp xếp theo độ ưu tiên
                .Select(r => new BloodRequestDTO
                {
                    RequestID = r.RequestId,
                    RecipientID = r.RecipientId,
                    RecipientFullName = r.Recipient?.FullName ?? "",
                    RecipientEmail = r.Recipient?.Email ?? "",
                    BloodType = r.BloodType,
                    Quantity = r.Quantity,
                    RequestDate = r.RequestDate,
                    EmergencyLevel = r.EmergencyLevel,
                    Status = r.Status,
                    Description = r.Description,
                    IsAvailable = r.IsAvailable,
                    BloodComponentType = r.BloodComponentType,
                    RequestBy = r.RequestBy
                })
                .ToList();

            return sorted;
        }

        private int GetEmergencyPriority(string level)
        {
            return level switch
            {
                "Emergency" => 0,
                "Urgent" => 1,
                "Normal" => 2,
                _ => 3
            };
        }

    }
}