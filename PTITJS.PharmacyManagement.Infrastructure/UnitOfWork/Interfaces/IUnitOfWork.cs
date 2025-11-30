using System;
using System.Threading.Tasks;
using PTITJS.PharmacyManagement.Domain.Entities;
using PTITJS.PharmacyManagement.Infrastructure.Repositories.Interfaces;

namespace PTITJS.PharmacyManagement.Infrastructure.UnitOfWork.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Medicine> Medicines { get; }
        IGenericRepository<User> Users { get; }
        Task<int> SaveAsync();
    }
}
