using System.Collections.Generic;
using System.Threading.Tasks;
using PTITJS.PharmacyManagement.Application.Services.Interfaces;
using PTITJS.PharmacyManagement.Domain.Entities;
using PTITJS.PharmacyManagement.Infrastructure.UnitOfWork.Interfaces;

namespace PTITJS.PharmacyManagement.Application.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _uow;

        public UserService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<User?> GetByIdAsync(string id)
        {
            return await _uow.Users.GetByIdAsync(id);
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _uow.Users.GetAllAsync();
        }

        public async Task<User> CreateAsync(User entity)
        {
            await _uow.Users.AddAsync(entity);
            await _uow.SaveAsync();
            return entity;
        }

        public async Task UpdateAsync(User entity)
        {
            await _uow.Users.UpdateAsync(entity);
            await _uow.SaveAsync();
        }

        public async Task DeleteAsync(string id)
        {
            var existing = await _uow.Users.GetByIdAsync(id);
            if (existing == null) throw new KeyNotFoundException(nameof(id));
            await _uow.Users.DeleteAsync(existing);
            await _uow.SaveAsync();
        }
    }
}
