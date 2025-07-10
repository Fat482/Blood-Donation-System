using DocumentFormat.OpenXml.Wordprocessing;
using DuyBranch.Data;
using DuyBranch.Helper;
using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;
using DuyBranch.Models.Enums;
using DuyBranch.Repositories.Implementations;
using DuyBranch.Repositories.Interfaces;
using DuyBranch.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DuyBranch.Services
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
                Description = request.Description.ToString(),
                Status = Enum.TryParse<BloodRequestStatus>(request.Status, out var statusResult) ? statusResult : BloodRequestStatus.Pending,
                EmergencyLevel = Enum.TryParse<BloodRequestEmergencyLevel>(request.EmergencyLevel, out var levelResult) ? levelResult : BloodRequestEmergencyLevel.Normal,
                IsAvailable = request.IsAvailable,
                RequestBy = request.RequestBy,
                BloodComponentType = Enum.TryParse<BloodComponentTypeEnum>(request.BloodComponentType, out var compType)? compType: BloodComponentTypeEnum.WholeBlood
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
                    Status = Enum.TryParse<BloodRequestStatus>(request.Status, out var statusResult) ? statusResult : BloodRequestStatus.Pending,
                    EmergencyLevel = Enum.TryParse<BloodRequestEmergencyLevel>(request.EmergencyLevel, out var levelResult) ? levelResult : BloodRequestEmergencyLevel.Normal,
                    Description = request.Description.ToString(),
                    IsAvailable = request.IsAvailable,
                    BloodComponentType = Enum.TryParse<BloodComponentTypeEnum>(request.BloodComponentType, out var compType) ? compType : BloodComponentTypeEnum.WholeBlood,
                    RequestBy = request.RequestBy
                });
            }

            return result;
        }

        public async Task<BloodRequestDTO?> CreateBloodRequestAsync(CreateBloodRequestDTO dto, int staffId)
        {
            var recipient = await _recipientRepository.GetRecipientByUserIdAsync(dto.RecipientID);
            if (recipient == null) return null;

            var compatibility = _bloodCompatibilityRepository.GetCompatibleBlood(recipient.BloodType);

            //var compatibleTypes = compatibility.CanReceiveFromList
            //    .Where(x => x.IsRbcCompatible || x.IsPLasmaCompatible || x.IsPlateletsCompatible)
            //    .Select(x => x.MatchWithBloodType)
            //    .ToList();

            var compatibleTypes = compatibility.CanReceiveFromList
                .Where(x =>
                    dto.BloodComponentType == BloodComponentTypeEnum.WholeBlood ||
                    (dto.BloodComponentType == BloodComponentTypeEnum.RedBloodCells && x.IsRbcCompatible) ||
                    (dto.BloodComponentType == BloodComponentTypeEnum.Plasma && x.IsPLasmaCompatible) ||
                    (dto.BloodComponentType == BloodComponentTypeEnum.Platelets && x.IsPlateletsCompatible)
                )
                .Select(x => x.MatchWithBloodType)
                .ToList();

            //var compatibleUnits = await _bloodUnitRepository.GetCompatibleUnitsAsync(compatibleTypes);
            var compatibleUnits = await _bloodUnitRepository.GetCompatibleUnitsAsync(compatibleTypes, dto.BloodComponentType);
            bool isAvailable = compatibleUnits.Count >= dto.Quantity;

            var request = new BloodRequest
            {
                RecipientId = dto.RecipientID,
                BloodType = EnumHelper.GetEnumMemberValue(dto.BloodType),
                Quantity = dto.Quantity,
                RequestDate = DateTime.Now,
                EmergencyLevel = Enum.IsDefined(typeof(BloodRequestEmergencyLevel), dto.EmergencyLevel)
            ? dto.EmergencyLevel.ToString()
            : "Normal",
                Status = BloodRequestStatus.Pending.ToString(),
                Description = dto.Description ?? string.Empty,
                BloodComponentType = EnumHelper.GetEnumMemberValue(dto.BloodComponentType), 
                RequestBy = staffId
            };

            var createdRequest = await _bloodRequestRepository.CreateBloodRequestAsync(request);
            if (createdRequest == null) return null;


            createdRequest.IsAvailable = isAvailable; // Cập nhật trạng thái có sẵn
            await _bloodRequestRepository.UpdateBloodRequestAsync(createdRequest.RequestId, createdRequest);


            return new BloodRequestDTO
            {
                RequestID = createdRequest.RequestId,
                RecipientID = createdRequest.RecipientId,
                BloodType = createdRequest.BloodType,
                BloodComponentType = Enum.TryParse<BloodComponentTypeEnum>(createdRequest.BloodComponentType, out var compType)
                    ? compType
                    : BloodComponentTypeEnum.WholeBlood,
                Quantity = createdRequest.Quantity,
                RequestDate = createdRequest.RequestDate,
                RecipientFullName = createdRequest.Recipient?.FullName ?? "",
                RecipientEmail = createdRequest.Recipient?.Email ?? "",
                EmergencyLevel = Enum.IsDefined(typeof(BloodRequestEmergencyLevel), dto.EmergencyLevel)
            ? dto.EmergencyLevel
            : BloodRequestEmergencyLevel.Normal,
                Status = BloodRequestStatus.Pending,
                Description = createdRequest.Description,
                IsAvailable = isAvailable,
                RequestBy = createdRequest.RequestBy
            };
        }

        public async Task<bool> CancelBloodRequestAsync(int id)
        {
            var request = await _bloodRequestRepository.GetBloodRequestByIdAsync(id);
            if (request == null || request.Status == BloodRequestStatus.Cancelled.ToString())
                return false;

            await _bloodRequestRepository.CancelBloodRequestAsync(id);
            return true;
        }

        public async Task<BloodRequestDTO?> UpdateBloodRequestAsync(int id, UpdateBloodRequestDTO dto)
        {
            var existingRequest = await _bloodRequestRepository.GetBloodRequestByIdAsync(id);
            if (existingRequest == null) return null;

            existingRequest.RecipientId = dto.RecipientID;
            existingRequest.BloodType = EnumHelper.GetEnumMemberValue(dto.BloodType);
            existingRequest.Quantity = dto.Quantity;
            existingRequest.RequestDate = dto.RequestDate;
            existingRequest.Status = Enum.IsDefined(typeof(BloodRequestStatus), dto.Status)
                ? dto.Status.ToString()
                : BloodRequestStatus.Pending.ToString();
            existingRequest.EmergencyLevel = Enum.IsDefined(typeof(BloodRequestEmergencyLevel), dto.EmergencyLevel)
                ? dto.EmergencyLevel.ToString()
                : BloodRequestEmergencyLevel.Normal.ToString();
            existingRequest.Description = dto.Description ?? string.Empty;
            existingRequest.BloodComponentType = EnumHelper.GetEnumMemberValue(dto.BloodComponentType);

            var recipient = await _recipientRepository.GetRecipientByUserIdAsync(dto.RecipientID);
            if (recipient == null) return null;

            var compatibility = _bloodCompatibilityRepository.GetCompatibleBlood(recipient.BloodType);

            var compatibleTypes = compatibility.CanReceiveFromList
                .Where(x =>
                    dto.BloodComponentType == BloodComponentTypeEnum.WholeBlood ||
                    (dto.BloodComponentType == BloodComponentTypeEnum.RedBloodCells && x.IsRbcCompatible) ||
                    (dto.BloodComponentType == BloodComponentTypeEnum.Plasma && x.IsPLasmaCompatible) ||
                    (dto.BloodComponentType == BloodComponentTypeEnum.Platelets && x.IsPlateletsCompatible)
                )
                .Select(x => x.MatchWithBloodType)
                .ToList();

            var compatibleUnits = await _bloodUnitRepository.GetCompatibleUnitsAsync(compatibleTypes, dto.BloodComponentType);
            existingRequest.IsAvailable = compatibleUnits.Count >= dto.Quantity;

            await _bloodRequestRepository.UpdateBloodRequestAsync(id, existingRequest);
            return new BloodRequestDTO
            {
                RequestID = existingRequest.RequestId,
                RecipientID = existingRequest.RecipientId,
                BloodType = existingRequest.BloodType,
                Quantity = existingRequest.Quantity,
                RequestDate = existingRequest.RequestDate,
                Status = Enum.TryParse<BloodRequestStatus>(existingRequest.Status, out var parsedStatus) ? parsedStatus : BloodRequestStatus.Pending,
                EmergencyLevel = Enum.TryParse<BloodRequestEmergencyLevel>(existingRequest.EmergencyLevel, out var parsedLevel) ? parsedLevel : BloodRequestEmergencyLevel.Normal,
                Description = existingRequest.Description,
                IsAvailable = existingRequest.IsAvailable,
                BloodComponentType = Enum.TryParse<BloodComponentTypeEnum>(existingRequest.BloodComponentType, out var compType) ? compType : BloodComponentTypeEnum.WholeBlood,
                RequestBy = existingRequest.RequestBy,
                RecipientFullName = recipient.User?.FullName ?? "",
                RecipientEmail = recipient.User?.Email ?? ""
            };
        }
        public async Task<bool> ApproveBloodRequestAsync(int requestId, int staffId,BloodRequestApprovalStatusEnum status, string note)
        {
            var request = await _bloodRequestRepository.GetBloodRequestByIdAsync(requestId);
            if (request == null || request.Status != BloodRequestStatus.Pending.ToString())
            {
                Console.WriteLine("Yêu cầu rỗng hoặc không ở trạng thái đang chờ xử lí");
                return false;
            }

            var recipient = await _recipientRepository.GetRecipientByUserIdAsync(request.RecipientId);
            if (recipient == null)
            {
                Console.WriteLine("Người nhận máu không tồn tại");
                return false;
            }

            var componentEnum = Enum.TryParse<BloodComponentTypeEnum>(request.BloodComponentType, out var parsedType)
                ? parsedType
                : BloodComponentTypeEnum.WholeBlood;


            var compatibility = _bloodCompatibilityRepository.GetCompatibleBlood(recipient.BloodType);
            var compatibleTypes = compatibility.CanReceiveFromList
                .Where(x =>
                    componentEnum == BloodComponentTypeEnum.WholeBlood ||
                    (componentEnum == BloodComponentTypeEnum.RedBloodCells && x.IsRbcCompatible) ||
                    (componentEnum == BloodComponentTypeEnum.Plasma && x.IsPLasmaCompatible) ||
                    (componentEnum == BloodComponentTypeEnum.Platelets && x.IsPlateletsCompatible)
                )
                .Select(x => x.MatchWithBloodType)
                .ToList();


            var compatibleUnits = await _bloodUnitRepository.GetCompatibleUnitsAsync(compatibleTypes, componentEnum);
            var selectedUnits = compatibleUnits
                .Where(x => x.Status != "Used")
                .Take(request.Quantity)
                .ToList();

            if (selectedUnits.Count < request.Quantity)
            {
                Console.WriteLine($"Không đủ máu tương thích. Cần {request.Quantity}, chỉ có {selectedUnits.Count}");
                return false;
            }


            foreach (var unit in selectedUnits)
            {
                unit.Status = "Used";

                var transfusion = new BloodTransfusion
                {
                    BloodUnitId = unit.BloodUnitId,
                    RecipientId = request.RecipientId,
                    StaffId = staffId,
                    TransfusionDate = DateOnly.FromDateTime(DateTime.Now),
                    Notes = string.IsNullOrWhiteSpace(note) ? $"Tự động chấp thuận cho yêu cầu #{request.RequestId}" : note,
                    RequestId = request.RequestId
                };

                await _bloodTransfusionRepository.AddBloodTransfusionAsync(transfusion);
            }   

            request.Status = BloodRequestStatus.Approved.ToString();
            request.IsAvailable = true;

            await _bloodRequestRepository.UpdateBloodRequestAsync(request.RequestId, request);

            return true;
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

            // Kiểm tra trùng email hoặc số điện thoại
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

            var bloodTypeString = EnumHelper.GetEnumMemberValue(dto.BloodType);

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

            // Fix: Add 'await' keyword to call GetCompatibleBlood method correctly
            var compatibility =  _bloodCompatibilityRepository.GetCompatibleBlood(bloodTypeString);

            var compatibleTypes = compatibility.CanReceiveFromList
                .Where(x =>
                    dto.BloodComponentType == BloodComponentTypeEnum.WholeBlood ||
                    (dto.BloodComponentType == BloodComponentTypeEnum.RedBloodCells && x.IsRbcCompatible) ||
                    (dto.BloodComponentType == BloodComponentTypeEnum.Plasma && x.IsPLasmaCompatible) ||
                    (dto.BloodComponentType == BloodComponentTypeEnum.Platelets && x.IsPlateletsCompatible)
                )
                .Select(x => x.MatchWithBloodType)
                .ToList();

            var compatibleUnits = await _bloodUnitRepository.GetCompatibleUnitsAsync(compatibleTypes, dto.BloodComponentType);

            bool isAvailable = compatibleUnits.Count >= dto.Quantity;

            var request = new BloodRequest
            {
                RecipientId = user.UserId,
                BloodType = bloodTypeString,
                Quantity = dto.Quantity,
                RequestDate = DateTime.Now,
                EmergencyLevel = dto.EmergencyLevel.ToString(),
                Status = BloodRequestStatus.Pending.ToString(),
                Description = dto.Description ?? "",
                IsAvailable = isAvailable,
                BloodComponentType = dto.BloodComponentType.ToString(),
                RequestBy = staffId
            };

            var createdRequest = await _bloodRequestRepository.CreateBloodRequestAsync(request);
            if (createdRequest == null) return null;

            return new BloodRequestDTO
            {
                RequestID = createdRequest.RequestId,
                RecipientID = user.UserId,
                RecipientFullName = user.FullName,
                RecipientEmail = user.Email,
                BloodType = createdRequest.BloodType,
                BloodComponentType = Enum.TryParse<BloodComponentTypeEnum>(createdRequest.BloodComponentType, out var compType) ? compType : BloodComponentTypeEnum.WholeBlood,
                Quantity = createdRequest.Quantity,
                RequestDate = createdRequest.RequestDate,
                EmergencyLevel = dto.EmergencyLevel,
                Status = BloodRequestStatus.Pending,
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
                    EmergencyLevel = Enum.TryParse<BloodRequestEmergencyLevel>(r.EmergencyLevel, out var level) ? level : BloodRequestEmergencyLevel.Normal,
                    Status = BloodRequestStatus.Pending,
                    Description = r.Description,
                    IsAvailable = r.IsAvailable,
                    BloodComponentType = Enum.TryParse<BloodComponentTypeEnum>(r.BloodComponentType, out var compType) ? compType : BloodComponentTypeEnum.WholeBlood,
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