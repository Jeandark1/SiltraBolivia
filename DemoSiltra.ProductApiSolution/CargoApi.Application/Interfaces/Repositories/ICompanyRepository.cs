using CargoApi.Domain.Entities;
using static CargoApi.Domain.Enums.UserEnums;

namespace CargoApi.Application.Interfaces.Repositories
{
    public interface ICompanyRepository : IRepository<DataCompany>
    {

        // obtener usuario empresa por userId
        Task<DataCompany> GetByUserIdAsync(int userId);

        // obtener empresa por nitId
        Task<DataCompany> GetByNitIdAsync(string nitId);

        // obtener empresas por estado de verificacion  (PRINCIPAL LISTA DE EMPRESAS)
        Task<IEnumerable<DataCompany>> GetByVerificationStatusAsync(VerificationStatus status);

        // obtener todas las empresas con detalles del usuario (PRINCIPAL LISTA DE EMPRESASCON DETALLES)
        Task<IEnumerable<DataCompany>> GetAllWithUserDetailsAsync();

        // obtener empresa por id con detalles del usuario
        Task<DataCompany> GetWithUserDetailsAsync(int id);
        
        // Eliminar empresa de forma lógica (soft delete)
        Task<bool> SoftDeleteCompanyAsync(int id);
    }
}