using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using PTITJS.PharmacyManagement.Application.Dtos;
using PTITJS.PharmacyManagement.Application.Services.Interfaces;
using PTITJS.PharmacyManagement.Domain.Entities;
using PTITJS.PharmacyManagement.Infrastructure.Repositories.Interfaces;

namespace PTITJS.PharmacyManagement.Application.Services
{
    public class GenericService<TEntity, TDto> : IGenericService<TEntity, TDto>
        where TEntity : BaseEntity<Guid>
        where TDto : class
    {
        private readonly IGenericRepository<TEntity> _repository;
        private readonly IMapper _mapper;

        public GenericService(IGenericRepository<TEntity> repo, IMapper mapper)
        {
            _repository = repo;
            _mapper = mapper;
        }

        public async Task<TDto?> GetByIdAsync(string id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? default : _mapper.Map<TDto>(entity);
        }

        public async Task<IEnumerable<TDto>> GetAllAsync()
        {
            var list = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<TDto>>(list);
        }

        public async Task<TDto> CreateAsync(TDto dto)
        {
            var entity = _mapper.Map<TEntity>(dto);
            await _repository.AddAsync(entity);
            return _mapper.Map<TDto>(entity);
        }

        public async Task UpdateAsync(string id, TDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) throw new KeyNotFoundException(nameof(id));
            _mapper.Map(dto, existing);
            await _repository.UpdateAsync(existing);
        }

        public async Task DeleteAsync(string id)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) throw new KeyNotFoundException(nameof(id));
            await _repository.DeleteAsync(existing);
        }
    }
}

/* main, dev (1 người in charge), từng người */