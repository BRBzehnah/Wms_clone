using Microsoft.AspNetCore.Mvc;
using Wms_clone.Services;
using Wms_clone_Data.DTO.Warehouse;
using Wms_clone_Data.DTO.Zones;

namespace Wms_clone.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ZoneController : BaseController
    {
        private readonly ZoneService _zoneService;
        public ZoneController(ZoneService zoneService)
        {
            _zoneService = zoneService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            return ToIActionResult(await _zoneService.GetById(id, ct));
        }
        [HttpGet("ListByWhId/{id}")]
        public async Task<IActionResult> GetAllByWhId(int id, CancellationToken ct)
        {
            return ToIActionResult(await _zoneService.GetAllByWhId(id, ct));
        }
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ZoneToEdit zoneDto, CancellationToken ct)
        {
            return ToIActionResult(await _zoneService.Create(zoneDto, ct));
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] ZoneToEdit zoneDto, CancellationToken ct)
        {
            return ToIActionResult(await _zoneService.Put(id, zoneDto, ct));
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            return ToIActionResult(await _zoneService.Delete(id, ct));
        }
    }
}
