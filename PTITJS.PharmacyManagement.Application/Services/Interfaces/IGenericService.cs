using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PTITJS.PharmacyManagement.Application.Dtos;
using PTITJS.PharmacyManagement.Domain.Entities;

namespace PTITJS.PharmacyManagement.Application.Services.Interfaces
{
    public interface IGenericService<TEntity, TDto>
        where TEntity : BaseEntity<Guid>
        where TDto : class
    {
        Task<TDto?> GetByIdAsync(string id);
        Task<IEnumerable<TDto>> GetAllAsync();
        Task<TDto> CreateAsync(TDto dto);
        Task UpdateAsync(string id, TDto dto);
        Task DeleteAsync(string id);
    }
}
