using MedicationCodeChallenge.Infrastructure.Repositories;
using MedicationCodeChallenge.Models;
using MedicationsAPI.DTOs;
using MedicationsAPI.Services;

namespace MedicationCodeChallenge.Application.Services
{
    public class MedicationService : IMedicationService
    {
        private readonly IMedicationRepository _repository;

        public MedicationService(IMedicationRepository repository)
        {
            _repository = repository;
        }


        public async Task<MedicationDto> CreateAsync(CreateMedicationDto dto)
        {
            // Validations
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ArgumentException("Name is required");

            if (dto.Quantity <= 0)
                throw new ArgumentException("The quantity must be higher than 0");

            var medication = new Medication
            {
                Name = dto.Name,
                Quantity = dto.Quantity
            };

            var created = await _repository.AddAsync(medication);
            return MapToDto(created);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<MedicationDto>> GetAllAsync()
        {
            var medications = await _repository.GetAllAsync();
            return medications.Select(MapToDto);
        }

        public async Task<MedicationDto?> GetByIdAsync(int id)
        {
            var medication = await _repository.GetByIdAsync(id);
            return medication == null ? null : MapToDto(medication);
        }

        private MedicationDto MapToDto(Medication medication)
        {
            return new MedicationDto
            {
                Id = medication.Id,
                Name = medication.Name,
                Quantity = medication.Quantity,
                CreatedAt = medication.CreatedAt
            };
        }
    }
}
