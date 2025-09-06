using AutoMapper;
using BusinessObject.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Repositories.Categories;
using Repositories.Statuses;

namespace TratieShopAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatusesController : BaseController
    {
        private readonly IMapper _mapper;
        private readonly IStatusRepository _repository = new StatusRepository();

        public StatusesController(IMapper mapper)
        {
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Status>>> GetStatuses()
        {
            var statuses = await _repository.GetStatusesAsync();
            return Ok(statuses);
        }
    }
}
