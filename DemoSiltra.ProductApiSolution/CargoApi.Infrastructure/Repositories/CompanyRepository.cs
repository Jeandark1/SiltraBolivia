using CargoApi.Application.Interfaces.Repositories;
using CargoApi.Domain.Entities;
using CargoApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using static CargoApi.Domain.Enums.UserEnums;

namespace CargoApi.Infrastructure.Repositories
{
    public class CompanyRepository : Repository<DataCompany>, ICompanyRepository
    {
        public CompanyRepository(ApplicationDbContext context) : base(context)
        {
        }

        // Obtenemos una empresa por su ID de usuario
        public async Task<DataCompany> GetByUserIdAsync(int userId)
        {
            var company = await _context.DataCompanies
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (company == null)
                throw new KeyNotFoundException($"No se encontró un usuario tipo empresa con el ID {userId}");

            return company;
        }

        // Obtenemos una empresa por su NIT
        public async Task<DataCompany> GetByNitIdAsync(string nitId)
        {

            var company = await _context.DataCompanies
                .FirstOrDefaultAsync(c => c.NitId == nitId);

            if (company == null)
                throw new KeyNotFoundException($"No se encontró una compañia con el NIT {nitId}");

            return company;
        }

        // Obtenemos las empresas por el estado de verificacion
        public async Task<IEnumerable<DataCompany>> GetByVerificationStatusAsync(VerificationStatus status)
        {
            return await _context.DataCompanies
                .Where(c => c.VerificationStatus == status)
                .ToListAsync();
        }

        // Obtenemos todas las empresas con detalles del usuario
        public async Task<IEnumerable<DataCompany>> GetAllWithUserDetailsAsync()
        {
            return await _context.DataCompanies
                .Include(c => c.User)
                .ToListAsync();
        }

        // Obtenemos una empresa con detalles del usuario
        public async Task<DataCompany> GetWithUserDetailsAsync(int id)
        {

            var company = await _context.DataCompanies
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (company == null)
                throw new KeyNotFoundException($"No se encontró una compañia con el id usuario {id}");

            return company;
        }

        public async Task<bool> SoftDeleteCompanyAsync(int id)
        {
            var company = await GetByIdAsync(id);
            if (company == null) return false;

            await UpdateAsync(company);
            return true;
        }

    }
}