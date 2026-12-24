using Clinc_Api.Contexts;
using Clinc_Api.Entities;
using Clinc_Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Clinc_Api.Repositories.Classes
{
    public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
    {
        public DoctorRepository(ClinicDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default)
        {
            return await _dbSet.AsNoTracking().Include(d => d.Clinic).ToListAsync(ct);
        }

        public async Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default)
        {
            return await _dbSet.AsNoTracking().Include(d => d.Clinic).FirstOrDefaultAsync(d => d.Id == id, ct);
        }
    }
}
