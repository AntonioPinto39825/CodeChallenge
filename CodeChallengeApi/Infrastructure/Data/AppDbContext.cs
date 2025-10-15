using MedicationCodeChallenge.Models;
using Microsoft.EntityFrameworkCore;

namespace MedicationsAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Medication> Medications { get; set; }
    }
}