using CargoApi.Domain.Entities;
using static CargoApi.Domain.Enums.UserEnums;

namespace CargoApi.Application.Interfaces.Repositories
{
    public interface ICompanyRepository : IRepository<DataCompany>
    {
        Task<DataCompany> GetByUserIdAsync(int userId);
        Task<DataCompany> GetByNitIdAsync(string nitId);
        Task<IEnumerable<DataCompany>> GetByVerificationStatusAsync(VerificationStatus status);
        Task<IEnumerable<DataCompany>> GetAllWithUserDetailsAsync();
        Task<DataCompany> GetWithUserDetailsAsync(int id);
    }
}