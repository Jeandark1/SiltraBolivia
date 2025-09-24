using CargoApi.Domain.Entities;
using CargoApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using static CargoApi.Domain.Enums.DocumentEnums;
using CargoApi.Application.Interfaces.Repositories;

namespace CargoApi.Infrastructure.Repositories
{
    public class VehicleDocumentRepository : Repository<VehicleDocument>, IVehicleDocumentRepository
    {
        private readonly ApplicationDbContext _context;

        public VehicleDocumentRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<VehicleDocument>> GetByVehicleIdAsync(int vehicleId)
        {
            return await _dbSet.Where(vd => vd.VehicleId == vehicleId).ToListAsync();
        }

        public async Task<IEnumerable<VehicleDocument>> GetByVerificationStatusAsync(int status)
        {
            return await _dbSet.Where(vd => (int)vd.VerificationStatus == status).ToListAsync();
        }

        public async Task<VehicleDocument> GetWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(vd => vd.Vehicle)
                .Include(vd => vd.VerifiedBy)
                    .ThenInclude(v => v.Driver)
                .FirstOrDefaultAsync(vd => vd.Id == id);
        }


        public async Task<bool> SoftDeleteAsync(int id)
        {
            var doc = await _dbSet.FindAsync(id);
            if (doc == null) return false;
            doc.UserDeletion = "system";
            doc.DateDeletionAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}