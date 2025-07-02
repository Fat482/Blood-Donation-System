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

        public BloodRequestService(IBloodRequestRepository bloodRequestRepository, IRecipientRepository recipientRepository
            , IBloodUnitRepository bloodUnitRepository, IBloodCompatibilityRepository bloodCompatibilityRepository,
            IBloodTransfusionRepository bloodTransfusionRepository)
        {
            _bloodRequestRepository = bloodRequestRepository;
            _recipientRepository = recipientRepository;
            _bloodUnitRepository = bloodUnitRepository;
            _bloodCompatibilityRepository = bloodCompatibilityRepository;
            _bloodTransfusionRepository = bloodTransfusionRepository;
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
                    IsAvailable = request.IsAvailable
                });
            }

            return result;
        }

        public async Task<BloodRequestDTO?> CreateBloodRequestAsync(CreateBloodRequestDTO dto)
        {
            var recipient = await _recipientRepository.GetRecipientByUserIdAsync(dto.RecipientID);
            if (recipient == null) return null;

            var compatibility = _bloodCompatibilityRepository.GetCompatibleBlood(recipient.BloodType);
            var compatibleTypes = compatibility.CanReceiveFromList
                .Where(x => x.IsRbcCompatible || x.IsPLasmaCompatible || x.IsPlateletsCompatible)
                .Select(x => x.MatchWithBloodType)
                .ToList();

            var compatibleUnits = await _bloodUnitRepository.GetCompatibleUnitsAsync(compatibleTypes);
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

        public async Task<bool> UpdateBloodRequestAsync(int id, UpdateBloodRequestDTO dto)
        {
            var existingRequest = await _bloodRequestRepository.GetBloodRequestByIdAsync(id);
            if (existingRequest == null) return false;

            existingRequest.RecipientId = dto.RecipientID;
            existingRequest.BloodType = EnumHelper.GetEnumMemberValue(dto.BloodType);

            existingRequest.Quantity = dto.Quantity;
            existingRequest.RequestDate = dto.RequestDate;
            existingRequest.Status = Enum.IsDefined(typeof(BloodRequestStatus), dto.Status)
            ? dto.Status.ToString()
            : "Pending";
            existingRequest.EmergencyLevel = Enum.IsDefined(typeof(BloodRequestEmergencyLevel), dto.EmergencyLevel)
            ? dto.EmergencyLevel.ToString()
            : "Normal";
            existingRequest.Description = dto.Description ?? string.Empty;
            await _bloodRequestRepository.UpdateBloodRequestAsync(id, existingRequest);
            return true;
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

            var compatibility = _bloodCompatibilityRepository.GetCompatibleBlood(recipient.BloodType);
            var compatibleTypes = compatibility.CanReceiveFromList
            .Where(x => x.IsRbcCompatible || x.IsPLasmaCompatible || x.IsPlateletsCompatible)
            .Select(x => x.MatchWithBloodType)
            .ToList();


            var compatibleUnits = await _bloodUnitRepository.GetCompatibleUnitsAsync(compatibleTypes);
            var selectedUnits = compatibleUnits
                .Where(x => x.Status != "Used")
                .Take(request.Quantity)
                .ToList();

            if (selectedUnits.Count < request.Quantity)
            {
                Console.WriteLine($"Không đủ máu tương thích. Cần {request.Quantity}, chỉ có {selectedUnits.Count}");
                return false;
            }


            // Đánh dấu Used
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

    }
}