using MedicationCodeChallenge.Models;

namespace MedicationCodeChallenge.Infrastructure.Repositories
{
    public interface IMedicationRepository
    {
        Task<IEnumerable<Medication>> GetAllAsync();
        Task<Medication?> GetByIdAsync(int id);
        Task<Medication> AddAsync(Medication medication);
        Task<bool> DeleteAsync(int id);
    }
}
