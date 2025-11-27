using Microsoft.AspNetCore.Mvc;
using PTITJS.PharmacyManagement.Domain.Entities;
using PTITJS.PharmacyManagement.Application.Dtos;

namespace PTITJS.PharmacyManagement.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicinesController : BaseCrudController<Medicine, MedicineDto>
    {
        public MedicinesController(Application.Interfaces.IGenericService<Medicine, MedicineDto> service)
            : base(service)
        {
        }
    }
}
