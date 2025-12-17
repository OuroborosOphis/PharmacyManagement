using System.Collections.Generic;
using System.Threading.Tasks;
using PTITJS.PharmacyManagement.Application.Services.Interfaces;
using PTITJS.PharmacyManagement.Domain.Entities;
using PTITJS.PharmacyManagement.Infrastructure.UnitOfWork.Interfaces;

namespace PTITJS.PharmacyManagement.Application.Services.Implementations
{
    public class MedicineService : IMedicineService
    {
        private readonly IUnitOfWork _uow;

        public MedicineService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<Medicine?> GetByIdAsync(string id)
        {
            return await _uow.Medicines.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Medicine>> GetAllAsync()
        {
            return await _uow.Medicines.GetAllAsync();
        }

        public async Task<Medicine> CreateAsync(Medicine entity)
        {
            await _uow.Medicines.AddAsync(entity);
            await _uow.SaveAsync();
            return entity;
        }

        public async Task UpdateAsync(Medicine entity)
        {
            await _uow.Medicines.UpdateAsync(entity);
            await _uow.SaveAsync();
        }

        public async Task DeleteAsync(string id)
        {
            var existing = await _uow.Medicines.GetByIdAsync(id);
            if (existing == null)
                throw new KeyNotFoundException(nameof(id));

            await _uow.Medicines.DeleteAsync(existing);
            await _uow.SaveAsync();
        }
    }
}
