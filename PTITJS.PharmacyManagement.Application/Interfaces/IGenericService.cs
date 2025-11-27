using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PTITJS.PharmacyManagement.Application.Dtos;
using PTITJS.PharmacyManagement.Domain.Entities;

namespace PTITJS.PharmacyManagement.Application.Interfaces
{
    public interface IGenericService<TEntity, TDto>
        where TEntity : BaseEntity
        where TDto : BaseDto
    {
        Task<TDto?> GetByIdAsync(int id);
        Task<IEnumerable<TDto>> GetAllAsync();
        Task<TDto> CreateAsync(TDto dto);
        Task UpdateAsync(int id, TDto dto);
        Task DeleteAsync(int id);
    }
}
