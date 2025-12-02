using System;
using System.Threading.Tasks;
using PTITJS.PharmacyManagement.Domain.Entities;
using PTITJS.PharmacyManagement.Infrastructure.Data;
using PTITJS.PharmacyManagement.Infrastructure.Repositories.Implementations;
using PTITJS.PharmacyManagement.Infrastructure.Repositories.Interfaces;
using PTITJS.PharmacyManagement.Infrastructure.UnitOfWork.Interfaces;

namespace PTITJS.PharmacyManagement.Infrastructure.UnitOfWork.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly PharmacyContext _db;
        private bool _disposed;

        public UnitOfWork(PharmacyContext db)
        {
            _db = db;
            Medicines = new GenericRepository<Medicine>(_db);
            Users = new GenericRepository<User>(_db);
        }

        public IGenericRepository<Medicine> Medicines { get; }  
        public IGenericRepository<User> Users { get; }
        public async Task<int> SaveAsync()
        {
            return await _db.SaveChangesAsync();
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _db.Dispose();
                }

                _disposed = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
