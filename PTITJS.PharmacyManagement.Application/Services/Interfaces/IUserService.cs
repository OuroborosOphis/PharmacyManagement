using System.Collections.Generic;
using System.Threading.Tasks;
using PTITJS.PharmacyManagement.Domain.Entities;

namespace PTITJS.PharmacyManagement.Application.Services.Interfaces
{
    public interface IUserService
    {
        Task<User?> GetByIdAsync(string id);
        Task<IEnumerable<User>> GetAllAsync();
        Task<User> CreateAsync(User entity);
        Task UpdateAsync(User entity);
        Task DeleteAsync(string id);
    }
}
