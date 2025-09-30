using CargoApi.Domain.Entities;
using CargoApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using static CargoApi.Domain.Enums.VehicleEnums;
using CargoApi.Application.Interfaces.Repositories;

namespace CargoApi.Infrastructure.Repositories
{
    public class VehicleRepository : Repository<Vehicle>, IVehicleRepository
    {
        private readonly ApplicationDbContext _context;

        public VehicleRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // Obtener vehiculo por Id cond detalles del conducto y usuario
        public async Task<Vehicle> GetWithDetailsAsync(int id)
        {
            return await _context.Vehicles
                .Include(v => v.Driver)
                .ThenInclude(d => d.User)
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<IEnumerable<Vehicle>> GetAllVehiclesWithDetailsAsync()
        {
            return await _context.Vehicles
                .Include(v => v.Driver)
                .ThenInclude(d => d.User)
                .ToListAsync();
        }

        // Obtener vehiculos por id del conductor
        public async Task<IEnumerable<Vehicle>> GetByDriverIdAsync(int driverId)
        {
            return await _context.Vehicles
                .Where(v => v.DriverId == driverId)
                .Include(v => v.Driver)
                .ThenInclude(d => d.User)
                .ToListAsync();
        }
        // Obtener vehiculos por estado operacional
        public async Task<IEnumerable<Vehicle>> GetByOperationalStatusAsync(OperationalStatus status)
        {
            return await _context.Vehicles
                .Where(v => v.OperationalStatus == status)
                .Include(v => v.Driver)
                .ThenInclude(d => d.User)
                .ToListAsync();
        }
        public async Task<Vehicle> GetByLicensePlateAsync(string licensePlate)
        {
            return await _context.Vehicles
                .FirstOrDefaultAsync(v => v.LicensePlate == licensePlate);
        }

        public async Task<Vehicle> GetByChassisNumberAsync(string chassisNumber)
        {
            return await _context.Vehicles
                .FirstOrDefaultAsync(v => v.ChassisNumber == chassisNumber);
        }

        public async Task<Vehicle> GetByPassengerCapacityAsync(int passengerCapacity)
        {
            return await _context.Vehicles
                .FirstOrDefaultAsync(v => v.PassengerCapacity == passengerCapacity);
        }

        public async Task<IEnumerable<Vehicle>> GetAllVehiclesByTypeAsync(VehicleType vehicleType)
        {
            return await _context.Vehicles
                .Where(v => v.VehicleType == vehicleType)
                .Include(v => v.Driver)
                .ThenInclude(d => d.User)
                .ToListAsync();
        }
        public async Task<bool> SoftDeleteAsync(int id)
        {
            var doc = await _dbSet.FindAsync(id);
            if (doc == null) return false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> LicensePlateExistsAsync(string licensePlate)
        {
            return await _dbSet.AnyAsync(v => v.LicensePlate == licensePlate);
        }

        public async Task<bool> LicensePlateExistsAsync(string licensePlate, int excludeVehicleId)
        {
            return await _dbSet.AnyAsync(v => v.LicensePlate == licensePlate && v.Id != excludeVehicleId);
        }
        public async Task<bool> ChassisNumberExistsAsync(string chassisNumber)
        {
            return await _dbSet.AnyAsync(v => v.ChassisNumber == chassisNumber);
        }

        public async Task<bool> ChassisNumberExistsAsync(string chassisNumber, int excludeVehicleId)
        {
            return await _dbSet.AnyAsync(v => v.ChassisNumber == chassisNumber && v.Id != excludeVehicleId);
        }

        //Metodos para DriverAssignment
        public async Task<bool> AssignDriverToVehicleAsync(int vehicleId, int driverId)
        {
            var vehicle = await _context.Vehicles.FindAsync(vehicleId);
            if (vehicle == null) return false;

            vehicle.DriverAssingnment = driverId;
            _context.Vehicles.Update(vehicle);
            return await _context.SaveChangesAsync() > 0;
        }
        public async Task<IEnumerable<Vehicle>> GetVehiclesByAssignedDriverAsync(int driverId)
        {
            return await _context.Vehicles
                .Where(v => v.DriverAssingnment == driverId)
                .Include(v => v.Driver)
                .ThenInclude(d => d.User)
                .ToListAsync();
        }
    }
}