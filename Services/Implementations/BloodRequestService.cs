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
        private readonly IBloodRequestRepository _repository;
        private readonly IRecipientRepository _recipientRepository;
        private readonly IBloodUnitRepository _bloodUnitRepository;

        public BloodRequestService(IBloodRequestRepository repository, IRecipientRepository recipientRepository
            , IBloodUnitRepository bloodUnitRepository)
        {
            _repository = repository;
            _recipientRepository = recipientRepository;
            _bloodUnitRepository = bloodUnitRepository;
        }

        public async Task<BloodRequestDTO?> GetBloodRequestByIdAsync(int id)
        {
            var request = await _repository.GetBloodRequestByIdAsync(id);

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
                IsAvailable = request.isAvailable
            };
        }

        public async Task<List<BloodRequestDTO>> GetAllBloodRequestsAsync()
        {
            var requests = await _repository.GetAllBloodRequestsAsync();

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
                    IsAvailable = request.isAvailable
                });
            }

            return result;
        }

        public async Task<BloodRequestDTO?> CreateBloodRequestAsync(CreateBloodRequestDTO dto)
        {
            var recipient = await _recipientRepository.GetRecipientByUserIdAsync(dto.RecipientID);
            if (recipient == null) return null;

            var request = new BloodRequest
            {
                RecipientId = dto.RecipientID,
                BloodType = dto.BloodType,
                Quantity = dto.Quantity,
                RequestDate = DateTime.Now,
                EmergencyLevel = Enum.IsDefined(typeof(BloodRequestEmergencyLevel), dto.EmergencyLevel)
            ? dto.EmergencyLevel.ToString()
            : "Normal",
                Status = BloodRequestStatus.Pending.ToString(),
                Description = dto.Description ?? string.Empty
            };

            var createdRequest = await _repository.CreateBloodRequestAsync(request);
            if (createdRequest == null) return null;

            var availableCount = await _bloodUnitRepository.GetAvailableBloodUnitCountAsync(dto.BloodType);
            bool isAvailable = await _bloodUnitRepository.GetAvailableBloodUnitCountAsync(dto.BloodType) >= dto.Quantity;

            createdRequest.isAvailable = isAvailable; // Cập nhật trạng thái có sẵn
            await _repository.UpdateBloodRequestAsync(createdRequest.RequestId, createdRequest);

            if (isAvailable)
            {
                await _bloodUnitRepository.MarkBloodUnitsAsUsedAsync(dto.BloodType, dto.Quantity);
            }

            return new BloodRequestDTO
            {
                RequestID = createdRequest.RequestId,
                RecipientID = createdRequest.RecipientId,
                BloodType = createdRequest.BloodType,
                Quantity = createdRequest.Quantity,
                RequestDate = createdRequest.RequestDate,
                RecipientFullName = createdRequest.Recipient?.FullName?? "", 
                RecipientEmail = createdRequest.Recipient?.Email ?? "",
                EmergencyLevel = Enum.IsDefined(typeof(BloodRequestEmergencyLevel), dto.EmergencyLevel)
            ? dto.EmergencyLevel
            : BloodRequestEmergencyLevel.Normal,
            ////    Status = Enum.IsDefined(typeof(BloodRequestStatus), dto.Status)
            ////? dto.Status
            //: BloodRequestStatus.Pending,
                Status = BloodRequestStatus.Pending,
                Description = createdRequest.Description,
                IsAvailable = isAvailable,
            };
        }



        public async Task DeleteBloodRequestAsync(int id)
        {
            await _repository.DeleteBloodRequestAsync(id);
        }

        public async Task<bool> UpdateBloodRequestAsync(int id, UpdateBloodRequestDTO dto)
        {
            var existingRequest = await _repository.GetBloodRequestByIdAsync(id);
            if (existingRequest == null) return false;

            existingRequest.RecipientId = dto.RecipientID;
            existingRequest.BloodType = dto.BloodType;

            existingRequest.Quantity = dto.Quantity;
            existingRequest.RequestDate = dto.RequestDate;
            existingRequest.Status = Enum.IsDefined(typeof(BloodRequestStatus), dto.Status)
            ? dto.Status.ToString()
            : "Pending";
            existingRequest.EmergencyLevel = Enum.IsDefined(typeof(BloodRequestEmergencyLevel), dto.EmergencyLevel)
            ? dto.EmergencyLevel.ToString()
            : "Normal";
            existingRequest.Description = dto.Description ?? string.Empty;
            await _repository.UpdateBloodRequestAsync(id, existingRequest);
            return true;
        }    
    }
}