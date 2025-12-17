using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;
using PTITJS.PharmacyManagement.Application.Services.Interfaces;
using PTITJS.PharmacyManagement.Application.Dtos;
using PTITJS.PharmacyManagement.Domain.Entities;
using AutoMapper;
using PTITJS.PharmacyManagement.Infrastructure.Common;
using System.Security.Claims;

namespace PTITJS.PharmacyManagement.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;
        private readonly IMapper _mapper;
        private readonly CurrentUser _currentUser;

        public UsersController(IUserService service, IMapper mapper, CurrentUser currentUser)
        {
            _service = service;
            _mapper = mapper;
            _currentUser = currentUser;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _service.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<UserDto>>(users);
            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var user = await _service.GetByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(_mapper.Map<UserDto>(user));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UserDto dto)
        {
            var entity = _mapper.Map<User>(dto);
            var created = await _service.CreateAsync(entity);
            var createdDto = _mapper.Map<UserDto>(created);
            return Created($"/api/Users/{created.Id}", createdDto);
        }

        [HttpGet("me")]
        public IActionResult Me()
        {
            // Return current claims and CurrentUser as resolved by middleware
            var claims = new Dictionary<string, string?>();
            foreach (var c in User.Claims)
            {
                claims[c.Type] = c.Value;
            }

            return Ok(new {
                CurrentUser = new { Id = _currentUser.UserId, Username = _currentUser.Username },
                Claims = claims
            });
        }
    }
}
