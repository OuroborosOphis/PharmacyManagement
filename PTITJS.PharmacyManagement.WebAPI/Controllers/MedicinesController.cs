using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using PTITJS.PharmacyManagement.Application.Dtos;
using PTITJS.PharmacyManagement.Domain.Entities;
using AutoMapper;
using System.Collections.Generic;
using PTITJS.PharmacyManagement.Application.Services.Interfaces;

namespace PTITJS.PharmacyManagement.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicinesController : ControllerBase
    {
        private readonly IMedicineService _service;
        private readonly IMapper _mapper;

        public MedicinesController(IMedicineService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _service.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<MedicineDto>>(items);
            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<MedicineDto>(item));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MedicineDto dto)
        {
            var entity = _mapper.Map<Medicine>(dto);
            var created = await _service.CreateAsync(entity);
            var createdDto = _mapper.Map<MedicineDto>(created);
            return Created($"/api/Medicines/{created.Id}", createdDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] MedicineDto dto)
        {
            var existing = await _service.GetByIdAsync(id);
            if (existing == null) return NotFound();

            _mapper.Map(dto, existing);
            await _service.UpdateAsync(existing);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
