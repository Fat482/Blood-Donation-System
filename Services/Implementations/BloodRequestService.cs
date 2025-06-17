using DuyBranch.Data;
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

        public BloodRequestService(IBloodRequestRepository repository, IRecipientRepository recipientRepository)
        {
            _repository = repository;
            _recipientRepository = recipientRepository;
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
                //Status = request.Status,
                RecipientFullName = request.Recipient?.FullName ?? "",
                RecipientEmail = request.Recipient?.Email ?? "",
                Status = Enum.TryParse<BloodRequestStatus>(request.Status, out var statusResult) ? statusResult : BloodRequestStatus.Pending,
                EmergencyLevel = Enum.TryParse<BloodRequestEmergencyLevel>(request.EmergencyLevel, out var levelResult) ? levelResult : BloodRequestEmergencyLevel.Normal

            };
        }

        public async Task<List<BloodRequestDTO>> GetAllBloodRequestsAsync()
        {
            var requests = await _repository.GetAllBloodRequestsAsync();

            return requests
                .Select(request => new BloodRequestDTO
                {
                    RequestID = request.RequestId,
                    RecipientID = request.RecipientId,
                    BloodType = request.BloodType,
                    Quantity = request.Quantity,
                    RequestDate = request.RequestDate,
                    //Status = request.Status,
                    RecipientFullName = request.Recipient?.FullName ?? "",
                    RecipientEmail = request.Recipient?.Email ?? "",
                    Status = Enum.TryParse<BloodRequestStatus>(request.Status, out var statusResult) ? statusResult : BloodRequestStatus.Pending,
                    EmergencyLevel = Enum.TryParse<BloodRequestEmergencyLevel>(request.EmergencyLevel, out var levelResult) ? levelResult : BloodRequestEmergencyLevel.Normal

                }).ToList();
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
                Status = Enum.IsDefined(typeof(BloodRequestStatus), dto.Status)
            ? dto.Status.ToString()
            : "Pending"
            };

            var createdRequest = await _repository.CreateBloodRequestAsync(request);

            if (createdRequest == null) return null;

            return new BloodRequestDTO
            {
                RequestID = createdRequest.RequestId,
                RecipientID = createdRequest.RecipientId,
                BloodType = createdRequest.BloodType,
                Quantity = createdRequest.Quantity,
                RequestDate = createdRequest.RequestDate,
                //RecipientFullName = createdRequest.Recipient?.FullName ?? "",
                RecipientFullName = createdRequest.Recipient?.FullName?? "", 
                RecipientEmail = createdRequest.Recipient?.Email ?? "",
                EmergencyLevel = Enum.IsDefined(typeof(BloodRequestEmergencyLevel), dto.EmergencyLevel)
            ? dto.EmergencyLevel
            : BloodRequestEmergencyLevel.Normal,
                Status = Enum.IsDefined(typeof(BloodRequestStatus), dto.Status)
            ? dto.Status
            : BloodRequestStatus.Pending
            };
        }

        public async Task<BloodRequestDTO?> CreateBloodRequestForMemberAsync(int recipientId, CreateBloodRequestForMemberDTO dto)
        {
            var recipient = await _recipientRepository.GetRecipientByUserIdAsync(recipientId);
            if (recipient == null) return null;

            var request = await _repository.CreateBloodRequestForMember(recipientId, dto.Quantity);

            return new BloodRequestDTO
            {
                RequestID = request.RequestId,
                RecipientID = request.RecipientId,
                BloodType = request.BloodType,
                Quantity = request.Quantity,
                RequestDate = request.RequestDate,
                RecipientFullName = recipient.User.FullName,
                RecipientEmail = request.Recipient?.Email ?? "",
                EmergencyLevel= BloodRequestEmergencyLevel.Normal,
                Status = BloodRequestStatus.Pending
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
            await _repository.UpdateBloodRequestAsync(id, existingRequest);
            return true;
        }
    }
}