using AutoMapper;
using BusinessObject.DTO.Role;
using BusinessObject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Repositories.Categories;
using Repositories.Roles;

namespace TratieShopAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : BaseController
    {
        private readonly IMapper _mapper;
        private readonly IRoleRepository _repository = new RoleRepository();

        public RolesController(IMapper mapper)
        {
            _mapper = mapper;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<Role>>> GetRoles()
        {
            var Roles = await _repository.GetRolesAsync();
            return Ok(Roles);
        }



        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<Role>> GetRoleById(int id)
        {
            var Role = await _repository.GetRoleByIdAsync(id);
            if (Role == null) return NotFound();
            return Ok(Role);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> PostRole(CreateRoleRequest request)
        {
            var createRole = _mapper.Map<Role>(request);
            await _repository.SaveRoleAsync(createRole);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteRole(int id)
        {
            var Role = await _repository.GetRoleByIdAsync(id);
            if (Role == null) return NotFound();
            await _repository.DeleteRoleAsync(id);
            return NoContent();
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateRole(int id, UpdateRoleRequest request)
        {
            var existingRole = await _repository.GetRoleByIdAsync(id);
            if (existingRole == null) return NotFound();

            var updateRole = _mapper.Map<Role>(request);
            await _repository.UpdateRoleAsync(updateRole);
            return NoContent();
        }
    }
}
