using MedicationsAPI.DTOs;

namespace MedicationsAPI.Services
{
    public interface IMedicationService
    {
        Task<IEnumerable<MedicationDto>> GetAllAsync();
        Task<MedicationDto?> GetByIdAsync(int id);
        Task<MedicationDto> CreateAsync(CreateMedicationDto dto);
        Task<bool> DeleteAsync(int id);
    }
}