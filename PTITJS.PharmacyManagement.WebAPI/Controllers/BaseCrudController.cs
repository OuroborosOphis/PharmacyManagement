using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using PTITJS.PharmacyManagement.Application.Services.Interfaces;
using PTITJS.PharmacyManagement.Application.Dtos;
using PTITJS.PharmacyManagement.Domain.Entities;

namespace PTITJS.PharmacyManagement.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public abstract class BaseCrudController<TEntity, TDto> : ControllerBase
        where TEntity : BaseEntity<Guid>
        where TDto : class
    {
        private readonly IGenericService<TEntity, TDto> _service;

        protected BaseCrudController(IGenericService<TEntity, TDto> service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _service.GetAllAsync();
            return Ok(items);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(string id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TDto dto)
        {
            var created = await _service.CreateAsync(dto);
            var id = GetIdFromDto(created); // try to get Id from DTO
            if (id != null)
                return CreatedAtAction(nameof(Get), new { id }, created);

            // return created record with the resource body (w/o Id).
            return Created(string.Empty, created); // code: 201
        }

        private static object? GetIdFromDto(TDto dto)
        {
            if (dto == null) return null;
            var type = dto.GetType();
            var prop = type.GetProperty("Id") ?? type.GetProperty("id");
            if (prop == null) return null;
            return prop.GetValue(dto);
        }

        [HttpPut("{id:string}")]
        public async Task<IActionResult> Update(string id, [FromBody] TDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
