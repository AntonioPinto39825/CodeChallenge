using MedicationCodeChallenge.Models;
using MedicationsAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace MedicationCodeChallenge.Infrastructure.Repositories
{
    public class MedicationRepository : IMedicationRepository
    {
        private readonly AppDbContext _context;

        public MedicationRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Medication> AddAsync(Medication medication)
        {
            medication.CreatedAt = DateTime.Now;
            _context.Medications.Add(medication);
            await _context.SaveChangesAsync();
            return medication;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var medication = await GetByIdAsync(id);
            if (medication == null) { return false; }

            _context.Medications.Remove(medication);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Medication>> GetAllAsync()
        {
            return await _context.Medications.ToListAsync();
        }

        public async Task<Medication?> GetByIdAsync(int id)
        {
            return await _context.Medications.FindAsync(id);
        }
    }
}
