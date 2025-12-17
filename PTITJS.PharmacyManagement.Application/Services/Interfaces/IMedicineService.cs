using System.Collections.Generic;
using System.Threading.Tasks;
using PTITJS.PharmacyManagement.Domain.Entities;

namespace PTITJS.PharmacyManagement.Application.Services.Interfaces
{
    public interface IMedicineService
    {
        Task<Medicine?> GetByIdAsync(string id);
        Task<IEnumerable<Medicine>> GetAllAsync();
        Task<Medicine> CreateAsync(Medicine entity);
        Task UpdateAsync(Medicine entity);
        Task DeleteAsync(string id);
    }
}
