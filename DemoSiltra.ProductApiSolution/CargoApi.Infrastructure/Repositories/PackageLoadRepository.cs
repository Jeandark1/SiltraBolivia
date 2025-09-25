using CargoApi.Domain.Entities;
using CargoApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using CargoApi.Application.Interfaces.Repositories;

namespace CargoApi.Infrastructure.Repositories
{
    public class PackageLoadRepository : Repository<PackageLoad>, IPackageLoadRepository
    {
        private readonly ApplicationDbContext _context;

        public PackageLoadRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PackageLoad>> GetByClientIdAsync(int clientId)
        {
            return await _dbSet
                .Where(p => p.ClientId == clientId)
                .ToListAsync();
        }

        public async Task<IEnumerable<PackageLoad>> GetByVehicleIdAsync(int vehicleId)
        {
            return await _dbSet
                .Where(p => p.VehicleId == vehicleId)
                .ToListAsync();
        }

        public async Task<IEnumerable<PackageLoad>> GetByCargoLoadIdAsync(int cargoLoadId)
        {
            return await _dbSet
                .Where(p => p.CargoLoadId == cargoLoadId)
                .ToListAsync();
        }

        public async Task<IEnumerable<PackageLoad>> GetByStatusAsync(int status)
        {
            return await _dbSet
                .Where(p => (int)p.PackStatusProcess == status)
                .ToListAsync();
        }

        public async Task<PackageLoad> GetWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(p => p.CargoLoad)
                .Include(p => p.Client)
                .Include(p => p.Vehicle)
                .Include(p => p.Transactions)
                .Include(p => p.Invoices)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> SoftDeleteAsync(int id)
        {
            var package = await _dbSet.FindAsync(id);
            if (package == null) return false;

            package.Status = null;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> AssignVehicleAsync(int packageId, int vehicleId, int assignedById)
        {
            var package = await _dbSet.FindAsync(packageId);
            if (package == null) return false;

            package.VehicleId = vehicleId;
            package.UpdatedAt = DateTime.UtcNow;

            _context.Update(package);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateStatusAsync(int packageId, int status, string statusNotes, int updatedById)
        {
            var package = await _dbSet.FindAsync(packageId);
            if (package == null) return false;

            package.PackStatusProcess = (Domain.Enums.PackageEnums.PackStatusProcess)status;
            package.UpdatedAt = DateTime.UtcNow;

            // opcional: guardar notas de estado si tu entidad lo permite
            if (!string.IsNullOrWhiteSpace(statusNotes))
            {
                package.SpecialInstructions = statusNotes;
            }

            _context.Update(package);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> MarkAsPaidAsync(int packageId, int markedById, decimal? actualPaymentAmount, DateTime? paymentDate)
        {
            var package = await _dbSet.FindAsync(packageId);
            if (package == null) return false;

            package.IsPaid = true;
            package.UpdatedAt = DateTime.UtcNow;

            // opcional: si tienes un campo en la entidad para el monto real pagado o fecha de pago
            if (actualPaymentAmount.HasValue)
            {
                package.TotalPrice = actualPaymentAmount.Value;
            }
            if (paymentDate.HasValue)
            {
                package.DeliveryDate = paymentDate.Value; // ⚠️ o crea PaymentDate en tu entidad si lo prefieres
            }

            _context.Update(package);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}